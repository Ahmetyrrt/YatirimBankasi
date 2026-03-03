using System;
using System.Drawing;
using System.Windows.Forms;
using YatirimBankasi.Desktop;
using YatirimBankasi.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace YatirimBankasi.Desktop
{
    public partial class LoginForm : Form
    {
        private readonly IMusteriRepository _musteriRepo;
        private TextBox txtTckn;  // ✅ FIELD olarak ekle
        private TextBox txtSifre; // ✅ FIELD olarak ekle

        public LoginForm(IMusteriRepository musteriRepo)
        {
            InitializeComponent();
            _musteriRepo = musteriRepo;
            ConfigureFormStyle();
        }

        private void ConfigureFormStyle()
        {
            // Form özellikleri
            this.Text = "Yatırım Bankası - Giriş";
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.BackColor = Color.White;
            this.Icon = null;

            // Sol Panel (Logo & Bilgi)
            var panelLeft = new Panel();
            panelLeft.BackColor = Color.FromArgb(0, 102, 204);
            panelLeft.Size = new Size(400, 600);
            panelLeft.Location = new Point(0, 0);
            this.Controls.Add(panelLeft);

            // Logo
            var lblLogo = new Label();
            lblLogo.Text = "TÜRKİYE\nYATIRIM\nBANKASI";
            lblLogo.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Location = new Point(50, 80);
            lblLogo.Size = new Size(300, 150);
            panelLeft.Controls.Add(lblLogo);

            // Alt yazı
            var lblAltBaslik = new Label();
            lblAltBaslik.Text = "Dijital Bankacılık\nHizmeti";
            lblAltBaslik.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            lblAltBaslik.ForeColor = Color.FromArgb(200, 230, 255);
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblAltBaslik.Location = new Point(50, 250);
            lblAltBaslik.Size = new Size(300, 100);
            panelLeft.Controls.Add(lblAltBaslik);

            // Dekoratif çizgi
            var panelLine = new Panel();
            panelLine.BackColor = Color.FromArgb(100, 180, 255);
            panelLine.Size = new Size(2, 300);
            panelLine.Location = new Point(398, 150);
            this.Controls.Add(panelLine);

            // Sağ Panel (Form Alanları)
            var panelRight = new Panel();
            panelRight.BackColor = Color.White;
            panelRight.Size = new Size(500, 600);
            panelRight.Location = new Point(400, 0);
            this.Controls.Add(panelRight);

            // Hoşgeldiniz Yazısı
            var lblHosgeldin = new Label();
            lblHosgeldin.Text = "Hoşgeldiniz";
            lblHosgeldin.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHosgeldin.ForeColor = Color.FromArgb(40, 40, 40);
            lblHosgeldin.Location = new Point(30, 40);
            lblHosgeldin.Size = new Size(440, 40);
            panelRight.Controls.Add(lblHosgeldin);

            // Açıklama
            var lblAciklama = new Label();
            lblAciklama.Text = "Hesabınıza giriş yapın";
            lblAciklama.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblAciklama.ForeColor = Color.FromArgb(120, 120, 120);
            lblAciklama.Location = new Point(30, 85);
            lblAciklama.Size = new Size(440, 25);
            panelRight.Controls.Add(lblAciklama);

            // TCKN Label
            var lblTckn = new Label();
            lblTckn.Text = "T.C. Kimlik Numarası";
            lblTckn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTckn.ForeColor = Color.FromArgb(60, 60, 60);
            lblTckn.Location = new Point(30, 140);
            lblTckn.Size = new Size(440, 20);
            panelRight.Controls.Add(lblTckn);

            // TCKN TextBox
            this.txtTckn = new TextBox();  // ✅ this.txtTckn kullan
            this.txtTckn.Font = new Font("Segoe UI", 11);
            this.txtTckn.Location = new Point(30, 165);
            this.txtTckn.Size = new Size(440, 40);
            this.txtTckn.Padding = new Padding(10, 10, 10, 10);
            this.txtTckn.Name = "txtTckn";
            this.txtTckn.MaxLength = 11;
            this.Controls.Add(this.txtTckn);
            panelRight.Controls.Add(this.txtTckn);

            // Şifre Label
            var lblSifre = new Label();
            lblSifre.Text = "Şifre";
            lblSifre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(60, 60, 60);
            lblSifre.Location = new Point(30, 225);
            lblSifre.Size = new Size(440, 20);
            panelRight.Controls.Add(lblSifre);

            // Şifre TextBox
            this.txtSifre = new TextBox();  // ✅ this.txtSifre kullan
            this.txtSifre.Font = new Font("Segoe UI", 11);
            this.txtSifre.Location = new Point(30, 250);
            this.txtSifre.Size = new Size(440, 40);
            this.txtSifre.Padding = new Padding(10, 10, 10, 10);
            this.txtSifre.PasswordChar = '•';
            this.txtSifre.Name = "txtSifre";
            this.Controls.Add(this.txtSifre);
            panelRight.Controls.Add(this.txtSifre);

            // Giriş Butonu
            var btnGiris = new Button();
            btnGiris.Text = "GİRİŞ YAP";
            btnGiris.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGiris.Location = new Point(30, 320);
            btnGiris.Size = new Size(440, 45);
            btnGiris.BackColor = Color.FromArgb(0, 102, 204);
            btnGiris.ForeColor = Color.White;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 82, 164);
            btnGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 112, 234);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Name = "btnGiris";
            panelRight.Controls.Add(btnGiris);

            // Hatırla Beni Checkbox
            var chkHatirla = new CheckBox();
            chkHatirla.Text = "Beni Hatırla";
            chkHatirla.Font = new Font("Segoe UI", 9);
            chkHatirla.Location = new Point(30, 375);
            chkHatirla.Size = new Size(150, 25);
            chkHatirla.ForeColor = Color.FromArgb(100, 100, 100);
            panelRight.Controls.Add(chkHatirla);

            // Şifremi Unuttum Link
            var lnkUnuttum = new LinkLabel();
            lnkUnuttum.Text = "Şifremi Unuttum?";
            lnkUnuttum.Font = new Font("Segoe UI", 9);
            lnkUnuttum.Location = new Point(320, 375);
            lnkUnuttum.Size = new Size(150, 25);
            lnkUnuttum.LinkColor = Color.FromArgb(0, 102, 204);
            panelRight.Controls.Add(lnkUnuttum);

            // Çıkış Butonu
            var btnCikis = new Button();
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCikis.Location = new Point(30, 510);
            btnCikis.Size = new Size(440, 40);
            btnCikis.BackColor = Color.FromArgb(240, 240, 240);
            btnCikis.ForeColor = Color.FromArgb(80, 80, 80);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnCikis.FlatAppearance.BorderSize = 1;
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.Name = "btnCikis";
            btnCikis.Click += (s, e) => Application.Exit();
            panelRight.Controls.Add(btnCikis);

            // Event bağlama
            btnGiris.Click += BtnGiris_Click;
            txtSifre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    BtnGiris_Click(null, null);
                    e.Handled = true;
                }
            };
        }

        private async void BtnGiris_Click(object sender, EventArgs e)
        {
            // ✅ Field'ları direkt kullan (Controls'tan çekme!)
            var btnGiris = sender as Button;

            string tckn = this.txtTckn?.Text.Trim() ?? "";
            string sifre = this.txtSifre?.Text.Trim() ?? "";

            if (string.IsNullOrEmpty(tckn) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tckn.Length != 11)
            {
                MessageBox.Show("TCKN 11 haneli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (btnGiris != null)
                {
                    btnGiris.Enabled = false;
                    btnGiris.Text = "KONTROL EDİLİYOR...";
                }

                var musteri = await _musteriRepo.LoginAsync(tckn, sifre);

                if (musteri != null)
                {
                    Session.MusteriId = musteri.Id;
                    Session.AdSoyad = musteri.Ad + " " + musteri.Soyad;

                    var form1 = Program.ServiceProvider.GetRequiredService<Form1>();
                    form1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("TCKN veya Şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.txtSifre.Clear();  // ✅ this.txtSifre
                    this.txtTckn.Focus();   // ✅ this.txtTckn
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (btnGiris != null)
                {
                    btnGiris.Enabled = true;
                    btnGiris.Text = "GİRİŞ YAP";
                }
            }
        }
    }
}