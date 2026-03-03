using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;



using System.Threading.Tasks;
using System.Windows.Forms;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class ParaTransferiControl : UserControl
    {
        private readonly IHesapRepository _hesapRepo;
        private ComboBox cmbGonderen;
        private TextBox txtAliciIban;
        private NumericUpDown numTutar;
        private Button btnTransferYap;

        public ParaTransferiControl(IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _hesapRepo = hesapRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            // Label - Gönderen Hesap
            var lblGonderen = new Label();
            lblGonderen.Text = "Gönderen Hesap:";
            lblGonderen.Location = new Point(250, 120);
            lblGonderen.Size = new Size(100, 20);
            this.Controls.Add(lblGonderen);

            // ComboBox - Gönderen Hesap
            cmbGonderen = new ComboBox();
            cmbGonderen.FormattingEnabled = true;
            cmbGonderen.Location = new Point(360, 120);
            cmbGonderen.Size = new Size(250, 28);
            cmbGonderen.TabIndex = 0;
            this.Controls.Add(cmbGonderen);

            // Label - Alıcı Hesap/IBAN
            var lblAliciIban = new Label();
            lblAliciIban.Text = "Alıcı Hesap/IBAN:";
            lblAliciIban.Location = new Point(250, 170);
            lblAliciIban.Size = new Size(100, 20);
            this.Controls.Add(lblAliciIban);

            // TextBox - Alıcı Hesap/IBAN
            txtAliciIban = new TextBox();
            txtAliciIban.Location = new Point(360, 170);
            txtAliciIban.Size = new Size(250, 27);
            txtAliciIban.TabIndex = 1;
            this.Controls.Add(txtAliciIban);

            // Label - Tutar
            var lblTutar = new Label();
            lblTutar.Text = "Tutar (₺):";
            lblTutar.Location = new Point(250, 220);
            lblTutar.Size = new Size(100, 20);
            this.Controls.Add(lblTutar);

            // NumericUpDown - Tutar
            numTutar = new NumericUpDown();
            numTutar.DecimalPlaces = 2;
            numTutar.Location = new Point(360, 220);
            numTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numTutar.Size = new Size(150, 27);
            numTutar.TabIndex = 2;
            this.Controls.Add(numTutar);

            // Button - Transfer Yap
            btnTransferYap = new Button();
            btnTransferYap.Text = "Transfer Yap";
            btnTransferYap.Location = new Point(360, 270);
            btnTransferYap.Size = new Size(100, 30);
            btnTransferYap.BackColor = Color.FromArgb(0, 102, 204);
            btnTransferYap.ForeColor = Color.White;
            btnTransferYap.FlatStyle = FlatStyle.Flat;
            btnTransferYap.Cursor = Cursors.Hand;
            btnTransferYap.Click += btnTransferYap_Click;
            this.Controls.Add(btnTransferYap);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _ = HesaplariDoldur();
        }

        private async Task HesaplariDoldur()
        {
            try
            {
                // Session.MusteriId kısmının çalıştığından emin ol
                int musteriId = Session.MusteriId;

                var hesaplar = await _hesapRepo.GetByMusteriIdAsync(musteriId);

                // Sadece gönderen kutusunu dolduruyoruz
                cmbGonderen.DataSource = new BindingSource(hesaplar, null);
                cmbGonderen.DisplayMember = "HesapNo";
                cmbGonderen.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplar yüklenirken hata: " + ex.Message);
            }
        }

        private async void btnTransferYap_Click(object sender, EventArgs e)
        {
            // 1. Basit Kontroller
            if (cmbGonderen.SelectedValue == null)
            {
                MessageBox.Show("Lütfen gönderen hesabı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAliciIban.Text))
            {
                MessageBox.Show("Lütfen alıcı IBAN/Hesap No giriniz.");
                return;
            }

            decimal tutar = numTutar.Value;
            if (tutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir tutar giriniz.");
                return;
            }

            // 2. Bakiye Kontrolü
            var gonderenHesap = (Hesap)cmbGonderen.SelectedItem;
            if (gonderenHesap.Bakiye < tutar)
            {
                MessageBox.Show($"Yetersiz bakiye! Mevcut: {gonderenHesap.Bakiye:N2} ₺");
                return;
            }

            try
            {
                btnTransferYap.Enabled = false; // Çift tıklamayı engelle

                // 3. Alıcıyı Bulma (IBAN/HesapNo ile)
                string girilenIban = txtAliciIban.Text.Trim();
                var aliciHesap = await _hesapRepo.GetByIbanAsync(girilenIban);

                if (aliciHesap == null)
                {
                    MessageBox.Show("Girilen numaraya ait bir hesap bulunamadı!");
                    btnTransferYap.Enabled = true;
                    return;
                }

                // Kendine göndermeyi engelle
                if (gonderenHesap.Id == aliciHesap.Id)
                {
                    MessageBox.Show("Gönderen ve Alıcı hesap aynı olamaz.");
                    btnTransferYap.Enabled = true;
                    return;
                }

                // 4. Onay ve İşlem
                var onay = MessageBox.Show(
                     $"{tutar:N2} ₺ tutarı, {aliciHesap.MusteriId} nolu müşteriye (Hesap: {girilenIban}) göndermek istiyor musunuz?",
                     "Transfer Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    // ESKİ HATALI HALİ:
                    // await _hesapRepo.TransferYapAsync(gonderenHesap.Id, aliciHesap.Id, tutar);

                    // --- YENİ DOĞRU HALİ (Sonuna açıklama ekledik) ---
                    await _hesapRepo.TransferYapAsync(gonderenHesap.Id, aliciHesap.Id, tutar, "Para Transferi");

                    MessageBox.Show("Transfer başarıyla gerçekleşti.");

                    // Temizlik
                    txtAliciIban.Clear();
                    numTutar.Value = 0;
                    await HesaplariDoldur(); // Bakiyeleri güncelle
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata oluştu: " + ex.Message);
            }
            finally
            {
                btnTransferYap.Enabled = true;
            }
        }
    }
}