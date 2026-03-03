using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class Form1 : Form
    {
        private readonly IMusteriRepository _musteriRepo;
        private Panel panelMenu;
        private Panel panelContent;
        private Label lblKullanici;

        public Form1(IMusteriRepository musteriRepo = null)
        {
            InitializeComponent();
            _musteriRepo = musteriRepo;
            ConfigureModernUI();
        }

        private void ConfigureModernUI()
        {
            // Form Ayarlarý
            this.Text = $"Yatýrým Bankasý - {Session.AdSoyad}";
            this.ClientSize = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormClosing += (s, e) =>
            {
                if (MessageBox.Show("Uygulamayý kapatmak istediðinize emin misiniz?",
                    "Çýkýþ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            };

            // --- ÜSTTE HEADER PANEL ---
            var panelHeader = new Panel();
            panelHeader.BackColor = Color.FromArgb(0, 102, 204);
            panelHeader.Height = 70;
            panelHeader.Dock = DockStyle.Top;
            this.Controls.Add(panelHeader);

            // Logo/Baþlýk
            var lblBaslik = new Label();
            lblBaslik.Text = "?? YATIRIM BANKASI";
            lblBaslik.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Size = new Size(300, 40);
            panelHeader.Controls.Add(lblBaslik);

            // Kullanýcý Bilgisi
            lblKullanici = new Label();
            lblKullanici.Text = $"{Session.AdSoyad}";
            lblKullanici.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblKullanici.ForeColor = Color.White;
            lblKullanici.Location = new Point(panelHeader.Width - 240, 15);
            lblKullanici.Size = new Size(150, 40);
            lblKullanici.TextAlign = ContentAlignment.MiddleRight;
            lblKullanici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelHeader.Controls.Add(lblKullanici);

            // Çýkýþ Butonu
            var btnCikis = new Button();
            btnCikis.Text = "ÇIKIÞ";
            btnCikis.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCikis.Location = new Point(panelHeader.Width - 110, 20);
            btnCikis.Size = new Size(90, 30);
            btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCikis.BackColor = Color.FromArgb(220, 50, 50);
            btnCikis.ForeColor = Color.White;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.Click += (s, e) =>
            {
                if (MessageBox.Show("Oturumunuzu kapatmak istediðinize emin misiniz?",
                    "Çýkýþ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Session.MusteriId = 0;
                    Session.AdSoyad = "";
                    var loginForm = Program.ServiceProvider.GetRequiredService<LoginForm>();
                    loginForm.Show();
                    this.Hide();
                }
            };
            panelHeader.Controls.Add(btnCikis);

            // --- SOL MENU PANEL ---
            panelMenu = new Panel();
            panelMenu.BackColor = Color.FromArgb(30, 30, 30);
            panelMenu.Width = 220;
            panelMenu.Dock = DockStyle.Left;
            this.Controls.Add(panelMenu);

            // Menu Baþlýðý
            var lblMenuBaslik = new Label();
            lblMenuBaslik.Text = "MENU";
            lblMenuBaslik.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMenuBaslik.ForeColor = Color.White;
            lblMenuBaslik.Location = new Point(15, 15);
            lblMenuBaslik.Size = new Size(190, 30);
            panelMenu.Controls.Add(lblMenuBaslik);

            int menuY = 60;

            // Menu Butonlarý (Kart Hareketleri Eklendi)
            CreateMenuButton(" Dashboard", 0, ref menuY);
            CreateMenuButton(" Hesaplarým", 1, ref menuY);
            CreateMenuButton(" Vadeli Hesaplar", 2, ref menuY);
            CreateMenuButton(" Kredi Kartlarý", 3, ref menuY);
            CreateMenuButton(" Kart Hareketleri", 4, ref menuY); // YENÝ EKLENEN BUTON
            CreateMenuButton(" Para Gönder", 5, ref menuY);
            CreateMenuButton(" Hesap Hareketleri", 6, ref menuY);
            CreateMenuButton(" Yatýrýmlar", 7, ref menuY);
            CreateMenuButton(" Vadeli Hesap Aç", 8, ref menuY);

            // --- SAÐ ÝÇERÝK PANEL ---
            panelContent = new Panel();
            panelContent.BackColor = Color.White;
            panelContent.Dock = DockStyle.Fill;
            this.Controls.Add(panelContent);

            // Varsayýlan olarak Dashboard yükle
            LoadControl<DashboardControl>();
        }

        private void CreateMenuButton(string text, int index, ref int yPosition)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.Location = new Point(10, yPosition);
            btn.Size = new Size(200, 45);
            btn.BackColor = Color.FromArgb(40, 40, 40);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 102, 204);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.AutoEllipsis = true;

            btn.Click += (s, e) =>
            {
                switch (index)
                {
                    case 0: LoadControl<DashboardControl>(); break;
                    case 1: LoadControl<VadesizHesaplarControl>(); break;
                    case 2: LoadControl<VadeliHesaplarimControl>(); break;
                    case 3: LoadControl<KrediKartlariControl>(); break;
                    case 4: LoadControl<KrediKartiHareketleriControl>(); break; // YENÝ KONTROL
                    case 5: LoadControl<ParaTransferiControl>(); break;
                    case 6: LoadControl<HesapHareketleriControl>(); break;
                    case 7: LoadControl<BorsamControl>(); break;
                    case 8: LoadControl<VadeliHesapControl>(); break;
                }
            };

            panelMenu.Controls.Add(btn);
            yPosition += 50;
        }

        private void LoadControl<T>() where T : UserControl
        {
            try
            {
                panelContent.Controls.Clear();
                var control = Program.ServiceProvider.GetRequiredService<T>();
                control.Dock = DockStyle.Fill;
                panelContent.Controls.Add(control);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sayfa yüklenirken hata: " + ex.Message);
            }
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}