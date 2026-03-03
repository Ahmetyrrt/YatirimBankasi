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
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class VadesizHesaplarControl : UserControl
    {
        private readonly IHesapRepository _hesapRepo;
        private DataGridView gridVadesizHesaplar;

        public VadesizHesaplarControl(IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _hesapRepo = hesapRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            // BackColor - Arka plan rengi
            this.BackColor = Color.White;

            // DataGridView - Vadesiz Hesaplar
            gridVadesizHesaplar = new DataGridView();
            gridVadesizHesaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVadesizHesaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridVadesizHesaplar.Location = new Point(240, 90);
            gridVadesizHesaplar.Name = "gridVadesizHesaplar";
            gridVadesizHesaplar.RowHeadersWidth = 51;
            gridVadesizHesaplar.Size = new Size(this.ClientSize.Width - 260, this.ClientSize.Height - 110);
            gridVadesizHesaplar.TabIndex = 0;
            gridVadesizHesaplar.BackgroundColor = Color.White;
            gridVadesizHesaplar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.Controls.Add(gridVadesizHesaplar);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await ListeyiGetir();
        }

        private async System.Threading.Tasks.Task ListeyiGetir()
        {
            try
            {
                // Debug: Session kontrolü
                int musteriId = Session.MusteriId;
                if (musteriId == 0)
                {
                    MessageBox.Show("Oturum açılmamış! MusteriId: 0");
                    return;
                }

                // 1. Kolonları Otomatik Oluştur (Veritabanındaki her sütun gelsin)
                gridVadesizHesaplar.AutoGenerateColumns = true;

                // 2. Giriş yapan müşterinin (Session.MusteriId) TÜM hesaplarını çek
                var tumHesaplar = await _hesapRepo.GetByMusteriIdAsync(musteriId);

                // Debug: Veri kontrolü
                if (tumHesaplar == null || !tumHesaplar.Any())
                {
                    MessageBox.Show($"Hesap bulunamadı! MusteriId: {musteriId}");
                    gridVadesizHesaplar.DataSource = null;
                    return;
                }

                MessageBox.Show($"Toplam {tumHesaplar.Count()} hesap bulundu.");

                // 3. FİLTRE YOK! Hepsini gösteriyoruz.
                gridVadesizHesaplar.DataSource = tumHesaplar.ToList();

                // 4. Sadece kafa karıştıran teknik ID'leri gizle
                if (gridVadesizHesaplar.Columns["Id"] != null)
                    gridVadesizHesaplar.Columns["Id"].Visible = false;

                if (gridVadesizHesaplar.Columns["MusteriId"] != null)
                    gridVadesizHesaplar.Columns["MusteriId"].Visible = false;

                // 5. Görsellik: Bakiye sütununu para formatına çevir
                if (gridVadesizHesaplar.Columns["Bakiye"] != null)
                {
                    gridVadesizHesaplar.Columns["Bakiye"].DefaultCellStyle.Format = "N2";
                    gridVadesizHesaplar.Columns["Bakiye"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Listeleme hatası: {ex.Message}\n\nStack: {ex.StackTrace}");
            }
        }
    }
}