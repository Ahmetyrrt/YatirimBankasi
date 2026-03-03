using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class HesapHareketleriControl : UserControl
    {
        private readonly IHesapRepository _hesapRepo;

        private ComboBox cmbHesaplar;
        private DataGridView gridHareketler;

        // Constructor Injection: Repository'i içeri alıyoruz
        public HesapHareketleriControl(IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _hesapRepo = hesapRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            // BackColor - Arka plan rengi
            this.BackColor = Color.White;

            // Label - Hesap Seçimi
            var lblHesap = new Label();
            lblHesap.Text = "Hesap Seçin:";
            lblHesap.Location = new Point(240, 90);
            lblHesap.Size = new Size(100, 20);
            lblHesap.ForeColor = Color.Black;
            lblHesap.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblHesap);

            // ComboBox - Hesaplar
            cmbHesaplar = new ComboBox();
            cmbHesaplar.FormattingEnabled = true;
            cmbHesaplar.Location = new Point(350, 90);
            cmbHesaplar.Name = "cmbHesaplar";
            cmbHesaplar.Size = new Size(300, 28);
            cmbHesaplar.TabIndex = 0;
            cmbHesaplar.BackColor = Color.White;
            cmbHesaplar.ForeColor = Color.Black;
            this.Controls.Add(cmbHesaplar);

            // DataGridView - Hareketler
            gridHareketler = new DataGridView();
            gridHareketler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHareketler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHareketler.Location = new Point(240, 140);
            gridHareketler.Name = "gridHareketler";
            gridHareketler.RowHeadersWidth = 51;
            gridHareketler.Size = new Size(this.ClientSize.Width - 260, this.ClientSize.Height - 160);
            gridHareketler.TabIndex = 1;
            gridHareketler.BackgroundColor = Color.White;
            gridHareketler.CellFormatting += gridHareketler_CellFormatting;
            gridHareketler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.Controls.Add(gridHareketler);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            gridHareketler.CellFormatting += gridHareketler_CellFormatting;

            try
            {
                // Debug: Session kontrolü
                int musteriId = Session.MusteriId;
                if (musteriId == 0)
                {
                    MessageBox.Show("Oturum açılmamış! MusteriId: 0");
                    return;
                }

                // 1. Kullanıcının hesaplarını ComboBox'a doldur
                var hesaplar = await _hesapRepo.GetByMusteriIdAsync(musteriId);

                if (hesaplar == null || !hesaplar.Any())
                {
                    MessageBox.Show($"Hesap bulunamadı! MusteriId: {musteriId}");
                    return;
                }

                MessageBox.Show($"Toplam {hesaplar.Count()} hesap bulundu.");

                cmbHesaplar.DataSource = new BindingSource(hesaplar.ToList(), null);
                cmbHesaplar.DisplayMember = "Iban";
                cmbHesaplar.ValueMember = "Id";

                cmbHesaplar.SelectedIndexChanged += CmbHesaplar_SelectedIndexChanged;

                if (cmbHesaplar.Items.Count > 0)
                {
                    cmbHesaplar.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veriler yüklenirken hata oluştu:\n{ex.Message}\n\nStack: {ex.StackTrace}");
            }
        }

        private async void CmbHesaplar_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen hesabın ID'sini alıp hareketleri getiriyoruz
            if (cmbHesaplar.SelectedValue is int hesapId)
            {
                await HareketleriYukle(hesapId);
            }
        }

        private async System.Threading.Tasks.Task HareketleriYukle(int hesapId)
        {
            try
            {
                var hareketler = await _hesapRepo.GetHareketlerByHesapIdAsync(hesapId);

                if (hareketler == null || !hareketler.Any())
                {
                    MessageBox.Show($"Bu hesap için hareket bulunamadı! HesapId: {hesapId}");
                    gridHareketler.DataSource = null;
                    return;
                }

                gridHareketler.DataSource = hareketler.ToList();

                // --- TABLO AYARLARI ---
                if (gridHareketler.Columns["Id"] != null) 
                    gridHareketler.Columns["Id"].Visible = false;
                if (gridHareketler.Columns["HesapId"] != null) 
                    gridHareketler.Columns["HesapId"].Visible = false;

                if (gridHareketler.Columns["Tarih"] != null)
                    gridHareketler.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                if (gridHareketler.Columns["Tutar"] != null)
                    gridHareketler.Columns["Tutar"].DefaultCellStyle.Format = "C2";

                if (gridHareketler.Columns["Aciklama"] != null)
                    gridHareketler.Columns["Aciklama"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hareketler yüklenirken hata:\n{ex.Message}\n\nStack: {ex.StackTrace}");
            }
        }

        // --- RENKLENDİRME MOTORU ---
        private void gridHareketler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Sadece 'Tutar' sütunuyla ilgileniyoruz
            if (gridHareketler.Columns[e.ColumnIndex].Name == "Tutar" && e.Value != null)
            {
                decimal tutar = (decimal)e.Value;

                if (tutar < 0)
                {
                    e.CellStyle.ForeColor = Color.Red;       // Para Çıktı -> Kırmızı
                    e.CellStyle.SelectionForeColor = Color.Red;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Green;     // Para Girdi -> Yeşil
                    e.CellStyle.SelectionForeColor = Color.Green;
                }

                // Kalın yazı tipi (Opsiyonel)
                e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
            }
        }
    }
}
