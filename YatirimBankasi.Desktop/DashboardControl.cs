using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class DashboardControl : UserControl
    {
        private readonly IMusteriRepository _musteriRepo;
        private Label lblTitle;
        private Panel panelIslemler;

        public DashboardControl(IMusteriRepository musteriRepo = null)
        {
            InitializeComponent();
            _musteriRepo = musteriRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            this.BackColor = Color.White;

            // Baþlýk
            lblTitle = new Label();
            lblTitle.Text = "?? ANASayfa - Hesap Özeti";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblTitle.Location = new Point(250, 20);
            lblTitle.Size = new Size(400, 40);
            lblTitle.AutoSize = false;
            this.Controls.Add(lblTitle);

            // Özet Panelleri
            LoadDashboardPanels();
        }

        private void LoadDashboardPanels()
        {
            try
            {
                int panelX = 250;  // Menü geniþliðinden sonra baþla (220 + 30 margin)
                int panelY = 80;
                int panelWidth = 250;
                int panelSpacing = 30;

                // Panel 1: Toplam Bakiye
                CreateDashboardPanel("TOPLAM BAKÝYE", "? 125.500,00", Color.FromArgb(0, 102, 204), panelX, panelY);

                // Panel 2: AKTÝF HESAPLAR
                CreateDashboardPanel("AKTÝF HESAPLAR", "3", Color.FromArgb(46, 139, 87), 
                    panelX + panelWidth + panelSpacing, panelY);

                // Panel 3: KREDÝ KARTLARI
                CreateDashboardPanel("KREDÝ KARTLARI", "2", Color.FromArgb(220, 100, 50), 
                    panelX + (panelWidth + panelSpacing) * 2, panelY);

                // Panel 4: SON ÝÞLEMLER
                panelIslemler = new Panel();
                panelIslemler.BackColor = Color.FromArgb(250, 250, 250);
                panelIslemler.BorderStyle = BorderStyle.FixedSingle;
                panelIslemler.Location = new Point(panelX, 230);
                panelIslemler.Size = new Size(this.Width - panelX - 20, 300);
                panelIslemler.AutoScroll = true;
                this.Controls.Add(panelIslemler);

                var lblIslemler = new Label();
                lblIslemler.Text = "Son 5 Ýþlem";
                lblIslemler.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblIslemler.Location = new Point(15, 10);
                lblIslemler.Size = new Size(200, 25);
                panelIslemler.Controls.Add(lblIslemler);

                // Örnek iþlemler
                var islemler = new[] {
                    "20 Ara 2024 - Para Transferi - 5.000,00 TL",
                    "18 Ara 2024 - Kredi Kartý Ödeme - 2.500,00 TL",
                    "15 Ara 2024 - Faiz Geliri - 1.250,00 TL",
                    "10 Ara 2024 - ATM Çekimi - 500,00 TL",
                    "05 Ara 2024 - Sigorta Primi - 750,00 TL"
                };

                int islemY = 45;
                foreach (var islem in islemler)
                {
                    var lblIslem = new Label();
                    lblIslem.Text = islem;
                    lblIslem.Font = new Font("Segoe UI", 9);
                    lblIslem.Location = new Point(15, islemY);
                    lblIslem.Size = new Size(panelIslemler.Width - 50, 30);
                    lblIslem.AutoSize = false;
                    lblIslem.TextAlign = ContentAlignment.TopLeft;
                    panelIslemler.Controls.Add(lblIslem);
                    islemY += 45;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet yüklenirken hata: " + ex.Message);
            }
        }

        private void CreateDashboardPanel(string title, string value, Color color, int x, int y)
        {
            var panel = new Panel();
            panel.BackColor = color;
            panel.Location = new Point(x, y);
            panel.Size = new Size(250, 120);
            panel.BorderStyle = BorderStyle.None;
            this.Controls.Add(panel);

            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 10);
            lblTitle.Size = new Size(220, 30);
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.TopLeft;
            panel.Controls.Add(lblTitle);

            var lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblValue.ForeColor = Color.White;
            lblValue.Location = new Point(15, 50);
            lblValue.Size = new Size(220, 60);
            lblValue.AutoSize = false;
            lblValue.TextAlign = ContentAlignment.TopLeft;
            panel.Controls.Add(lblValue);
        }
    }
}
