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
    public partial class VadeliHesapControl : UserControl
    {
        private readonly IHesapRepository _hesapRepo;
        private const decimal FAIS_ORANI = 45; // %45 Faiz veriyoruz

        public VadeliHesapControl(IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _hesapRepo = hesapRepo;
        }

        private void CreateUI()
        {
            // Label - Vadesiz Hesap
            var lblHesap = new Label();
            lblHesap.Text = "Vadesiz Hesap:";
            lblHesap.Location = new Point(120, 70);
            lblHesap.Size = new Size(100, 20);
            this.Controls.Add(lblHesap);

            // ComboBox - Vadesiz Hesaplar
            cmbVadesizHesaplar = new ComboBox();
            cmbVadesizHesaplar.FormattingEnabled = true;
            cmbVadesizHesaplar.Location = new Point(230, 70);
            cmbVadesizHesaplar.Size = new Size(200, 28);
            this.Controls.Add(cmbVadesizHesaplar);

            // Label - Tutar
            var lblTutar = new Label();
            lblTutar.Text = "Tutar:";
            lblTutar.Location = new Point(20, 120);
            lblTutar.Size = new Size(100, 20);
            this.Controls.Add(lblTutar);

            // NumericUpDown - Tutar
            numTutar = new NumericUpDown();
            numTutar.DecimalPlaces = 2;
            numTutar.Location = new Point(230, 120);
            numTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numTutar.Size = new Size(150, 27);
            numTutar.ValueChanged += Hesapla;
            this.Controls.Add(numTutar);

            // Label - Vade Süresi
            var lblVadeSuresi = new Label();
            lblVadeSuresi.Text = "Vade Süresi (gün):";
            lblVadeSuresi.Location = new Point(200, 170);
            lblVadeSuresi.Size = new Size(100, 20);
            this.Controls.Add(lblVadeSuresi);

            // ComboBox - Vade Süresi
            cmbVadeSuresi = new ComboBox();
            cmbVadeSuresi.Items.AddRange(new object[] { "30", "60", "90", "180", "365" });
            cmbVadeSuresi.Location = new Point(130, 170);
            cmbVadeSuresi.Size = new Size(150, 28);
            cmbVadeSuresi.SelectedIndexChanged += Hesapla;
            this.Controls.Add(cmbVadeSuresi);

            // Label - Kazanç Sonucu
            var lblKazanc = new Label();
            lblKazanc.Text = "Tahmini Kazanç:";
            lblKazanc.Location = new Point(20, 220);
            lblKazanc.Size = new Size(100, 20);
            this.Controls.Add(lblKazanc);

            lblKazancSonuc = new Label();
            lblKazancSonuc.Text = "0,00 TL";
            lblKazancSonuc.Location = new Point(130, 220);
            lblKazancSonuc.Size = new Size(200, 20);
            lblKazancSonuc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblKazancSonuc.ForeColor = Color.FromArgb(0, 102, 204);
            this.Controls.Add(lblKazancSonuc);

            // Button - Hesap Aç
            btnHesapAc = new Button();
            btnHesapAc.Text = "Hesap Aç";
            btnHesapAc.Location = new Point(130, 270);
            btnHesapAc.Size = new Size(100, 30);
            btnHesapAc.BackColor = Color.FromArgb(0, 102, 204);
            btnHesapAc.ForeColor = Color.White;
            btnHesapAc.FlatStyle = FlatStyle.Flat;
            btnHesapAc.Click += btnHesapAc_Click;
            this.Controls.Add(btnHesapAc);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            // Event handler'ları bağla
            numTutar.ValueChanged += Hesapla;
            cmbVadeSuresi.SelectedIndexChanged += Hesapla;
            btnHesapAc.Click += btnHesapAc_Click;
            
            _ = HesaplariDoldur();

            // Varsayılan olarak 30 günü seçsin
            if (cmbVadeSuresi.Items.Count > 0) 
                cmbVadeSuresi.SelectedIndex = 0;
        }

        private async Task HesaplariDoldur()
        {
            // Sadece Vadesiz (Kullanılabilir) hesapları getir
            var hesaplar = await _hesapRepo.GetByMusteriIdAsync(Session.MusteriId);

          
            cmbVadesizHesaplar.DataSource = new BindingSource(hesaplar, null);
            cmbVadesizHesaplar.DisplayMember = "HesapNo"; // Veya Iban
            cmbVadesizHesaplar.ValueMember = "Id";
        }

        // Tutar veya Gün değişince kazancı otomatik hesaplama
        private void Hesapla(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbVadeSuresi.Text)) return;

            decimal anaPara = numTutar.Value;
            int gun = Convert.ToInt32(cmbVadeSuresi.Text);

            // Basit Faiz Formülü: (Para * Oran * Gün) / 36500
            decimal kazanc = (anaPara * FAIS_ORANI * gun) / 36500;

            lblKazancSonuc.Text = $"{kazanc:N2} TL (Faiz Oranı: %{FAIS_ORANI})";
        }

        // NumericUpDown ve ComboBox'ın "ValueChanged" olaylarına bu Hesapla metodunu bağla!
 

        private async void btnHesapAc_Click(object sender, EventArgs e)
        {
            if (cmbVadesizHesaplar.SelectedValue == null) return;

            decimal tutar = numTutar.Value;
            if (tutar <= 0)
            {
                MessageBox.Show("Lütfen bir tutar girin.");
                return;
            }

            var secilenHesap = (Hesap)cmbVadesizHesaplar.SelectedItem;
            if (secilenHesap.Bakiye < tutar)
            {
                MessageBox.Show("Yetersiz bakiye!");
                return;
            }

            int gun = Convert.ToInt32(cmbVadeSuresi.Text);

            try
            {
                var onay = MessageBox.Show(
                    $"{gun} gün vadeli hesap açılacak.\nParanız bu süre boyunca kilitlenecek.\nOnaylıyor musunuz?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    await _hesapRepo.VadeliHesapAcAsync(secilenHesap.Id, tutar, gun, FAIS_ORANI);
                    MessageBox.Show("Tebrikler! Vadeli hesabınız açıldı.");

                    // Ekranı sıfırla
                    await HesaplariDoldur();
                    numTutar.Value = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
