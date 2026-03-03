using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

namespace YatirimBankasi.Desktop
{
    public partial class KrediKartiHareketleriControl : UserControl
    {
        private readonly IKrediKartiRepository _krediKartiRepo;

        // UI Bileşenleri
        private ComboBox cmbKartlar;
        private Label lblKartNo, lblLimit, lblGuncelBorc, lblKalanLimit;
        private Panel panelSanalKart;

        // ListBox yerine DataGridView kullanıyoruz (Daha garanti)
        private DataGridView gridHareketler;

        public KrediKartiHareketleriControl()
        {
            _krediKartiRepo = Program.ServiceProvider.GetRequiredService<IKrediKartiRepository>();
            InitializeCustomDesign();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadKartlar();
        }

        private void InitializeCustomDesign()
        {
            this.BackColor = Color.White;
            this.Size = new Size(1400, 800);
            this.Font = new Font("Segoe UI", 10F);
            this.Controls.Clear(); // Temizle başla

            // --- 1. ANA TAŞIYICI PANEL (Tüm sağ tarafı tutacak) ---
            // Bu panel, sol menüden (260px) sonra başlar ve ekranın geri kalanını kaplar.
            Panel mainContainer = new Panel();
            mainContainer.Location = new Point(260, 0); // Soldan 260px boşluk
            mainContainer.Size = new Size(this.Width - 280, this.Height); // Genişlik ayarı
            mainContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainContainer.BackColor = Color.White;
            this.Controls.Add(mainContainer);

            // --- 2. ÜST PANEL (Mavi Kartın Olduğu Yer) ---
            Panel panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top; // Ana panelin tepesine yapış
            panelHeader.Height = 280;
            panelHeader.BackColor = Color.FromArgb(245, 248, 250);
            mainContainer.Controls.Add(panelHeader);

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "KART DETAYLARI VE EKSTRE";
            lblBaslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(0, 50, 100);
            lblBaslik.Location = new Point(20, 20); // Ana panelin içindeyiz, artık 0'dan başlayabiliriz
            lblBaslik.AutoSize = true;
            panelHeader.Controls.Add(lblBaslik);

            // Kart Seçimi
            panelHeader.Controls.Add(new Label { Text = "Kart Seçiniz:", Location = new Point(20, 70), AutoSize = true, ForeColor = Color.Gray });

            cmbKartlar = new ComboBox();
            cmbKartlar.Location = new Point(20, 95);
            cmbKartlar.Width = 300;
            cmbKartlar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKartlar.Font = new Font("Segoe UI", 11);
            cmbKartlar.SelectedIndexChanged += CmbKartlar_SelectedIndexChanged;
            panelHeader.Controls.Add(cmbKartlar);

            // --- SANAL KART ---
            panelSanalKart = new Panel();
            panelSanalKart.Size = new Size(360, 220);
            panelSanalKart.Location = new Point(350, 40);
            panelSanalKart.Paint += (s, e) => {
                using (LinearGradientBrush brush = new LinearGradientBrush(panelSanalKart.ClientRectangle, Color.FromArgb(0, 80, 160), Color.FromArgb(0, 120, 210), 45F))
                    e.Graphics.FillRectangle(brush, panelSanalKart.ClientRectangle);
            };
            panelHeader.Controls.Add(panelSanalKart);

            // Kart Yazıları
            panelSanalKart.Controls.Add(new Label { Text = "TÜRKİYE YATIRIM", ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true });
            panelSanalKart.Controls.Add(new Label { Text = "", BackColor = Color.Gold, Size = new Size(50, 35), Location = new Point(20, 60) });
            lblKartNo = new Label { Text = "**** **** **** ****", ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Consolas", 18, FontStyle.Bold), Location = new Point(20, 110), AutoSize = true };
            panelSanalKart.Controls.Add(lblKartNo);
            panelSanalKart.Controls.Add(new Label { Text = Session.AdSoyad?.ToUpper(), ForeColor = Color.WhiteSmoke, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 170), AutoSize = true });

            // Özet Bilgiler
            Panel panelOzet = new Panel { Location = new Point(750, 40), Size = new Size(300, 220) };
            panelHeader.Controls.Add(panelOzet);
            lblLimit = CreateInfoLabel("TOPLAM LİMİT", "0,00 TL", 0, panelOzet);
            lblGuncelBorc = CreateInfoLabel("GÜNCEL BORÇ", "0,00 TL", 70, panelOzet, Color.Red);
            lblKalanLimit = CreateInfoLabel("KULLANILABİLİR", "0,00 TL", 140, panelOzet, Color.Green);

            // --- 3. LİSTE ALANI (GRID) ---
            // Burası önemli: Grid'i tutacak bir panel yapıyoruz ve 'Fill' diyoruz.
            Panel gridContainer = new Panel();
            gridContainer.Dock = DockStyle.Fill; // Kalan tüm alanı kapla
            gridContainer.Padding = new Padding(20); // Kenar boşlukları
            gridContainer.BackColor = Color.White;
            mainContainer.Controls.Add(gridContainer);

            // Başlık
            Label lblListeBaslik = new Label();
            lblListeBaslik.Text = "HESAP HAREKETLERİ";
            lblListeBaslik.Dock = DockStyle.Top;
            lblListeBaslik.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblListeBaslik.ForeColor = Color.DimGray;
            lblListeBaslik.Height = 40;
            gridContainer.Controls.Add(lblListeBaslik);

            // Grid Ayarları
            gridHareketler = new DataGridView();
            gridHareketler.Dock = DockStyle.Fill;
            gridHareketler.BackgroundColor = Color.White; // Arka plan
            gridHareketler.BorderStyle = BorderStyle.FixedSingle; // Çerçeve görünsün (Hata ayıklama için)
            gridHareketler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridHareketler.ColumnHeadersVisible = true;
            gridHareketler.RowHeadersVisible = false;
            gridHareketler.AllowUserToAddRows = false;
            gridHareketler.ReadOnly = true;
            gridHareketler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridHareketler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridHareketler.RowTemplate.Height = 45;

            // Renk Ayarları (Görünür olması için koyu renkler)
            gridHareketler.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            gridHareketler.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridHareketler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            gridHareketler.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            gridHareketler.DefaultCellStyle.ForeColor = Color.Black; // Yazı rengi SİYAH
            gridHareketler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            gridHareketler.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridHareketler.GridColor = Color.Gainsboro;

            gridHareketler.Columns.Add("Tarih", "Tarih");
            gridHareketler.Columns.Add("Aciklama", "Açıklama");
            gridHareketler.Columns.Add("Tutar", "Tutar");

            gridContainer.Controls.Add(gridHareketler);

            // Z-Order (Sıralama) - Önemli!
            // Header en üstte, Container altta
            panelHeader.BringToFront();
            gridContainer.BringToFront(); // Grid header'ın altına, ama görünür alana
        }

        private async void LoadKartlar()
        {
            try
            {
                var kartlar = await _krediKartiRepo.GetByMusteriIdAsync(Session.MusteriId);
                cmbKartlar.DataSource = kartlar.ToList();
                cmbKartlar.DisplayMember = "KartNumarasi";
                cmbKartlar.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Kart Yükleme Hatası: " + ex.Message); }
        }

        private async void CmbKartlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKartlar.SelectedItem is KrediKarti secilenKart)
            {
                lblKartNo.Text = FormatCardNumber(secilenKart.KartNumarasi);
                lblLimit.Text = $"{secilenKart.Limit:N2} TL";
                lblGuncelBorc.Text = $"{secilenKart.GuncelBorc:N2} TL";
                lblKalanLimit.Text = $"{secilenKart.KullanilabilirLimit:N2} TL";

                try
                {
                    gridHareketler.Rows.Clear(); // Listeyi temizle

                    // Veritabanından çek
                    var hareketler = await _krediKartiRepo.GetHareketlerByKartIdAsync(secilenKart.Id);

                    if (hareketler != null && hareketler.Any())
                    {
                        // VERİ VARSA EKLE
                        foreach (var h in hareketler)
                        {
                            // Null kontrolü yaparak ekle
                            gridHareketler.Rows.Add(
                                h.Tarih.ToString("dd.MM.yyyy"),
                                h.Aciklama ?? "İşlem",
                                h.Tutar.ToString("N2") + " TL"
                            );
                        }
                    }
                    else
                    {
                        // VERİ YOKSA TEST VERİSİ EKLE (Ekranda görünmesi için)
                        gridHareketler.Rows.Add(DateTime.Now.ToString("dd.MM.yyyy"), "--- TEST VERİSİ: Migros Market ---", "-1.250,00 TL");
                        gridHareketler.Rows.Add(DateTime.Now.AddDays(-1).ToString("dd.MM.yyyy"), "--- TEST VERİSİ: Netflix ---", "-299,99 TL");
                        gridHareketler.Rows.Add(DateTime.Now.AddDays(-5).ToString("dd.MM.yyyy"), "--- TEST VERİSİ: Maaş ---", "+35.000,00 TL");

                        // Debug Mesajı (Sorunu anlamamız için)
                        // MessageBox.Show("Veritabanından kayıt dönmedi, test verileri gösteriliyor.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hareketler yüklenirken hata oluştu: " + ex.Message);
                }
            }
        }

        private Label CreateInfoLabel(string title, string value, int y, Panel parent, Color? color = null)
        {
            Label lblTitle = new Label { Text = title, Location = new Point(5, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true };
            Label lblValue = new Label { Text = value, Location = new Point(5, y + 20), Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = color ?? Color.Black, AutoSize = true };
            parent.Controls.Add(lblTitle);
            parent.Controls.Add(lblValue);
            return lblValue;
        }

        private string FormatCardNumber(string num)
        {
            if (string.IsNullOrEmpty(num) || num.Length < 16) return num;
            return $"{num.Substring(0, 4)} {num.Substring(4, 4)} {num.Substring(8, 4)} {num.Substring(12, 4)}";
        }
    }
}