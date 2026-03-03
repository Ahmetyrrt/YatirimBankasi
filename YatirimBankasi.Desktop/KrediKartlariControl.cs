using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class KrediKartlariControl : UserControl
    {
        private readonly IKrediKartiRepository _krediRepo;
        private readonly IHesapRepository _hesapRepo;

        // UI Bileşenleri
        private DataGridView gridKartlar;
        private Panel panelSanalKart;
        private Label lblKartNo, lblKartSahibi;
        private ComboBox cmbHesaplar;
        private NumericUpDown numOdeme;
        private Button btnBorcOde;
        private Label lblSeciliKartBorc, lblSeciliKartLimit, lblSeciliKartKalan;

        public KrediKartlariControl() // Parametresiz ctor (DI için)
        {
            // Program.cs üzerinden servisleri alıyoruz
            _krediRepo = Program.ServiceProvider.GetRequiredService<IKrediKartiRepository>();
            _hesapRepo = Program.ServiceProvider.GetRequiredService<IHesapRepository>();

            InitializeCustomDesign();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await HesaplariDoldur(); // Önce hesapları doldur (Combo dolsun)
            await KartlariYukle();   // Sonra kartları listele
        }

        private void InitializeCustomDesign()
        {
            this.BackColor = Color.White;
            this.Size = new Size(1400, 800);
            this.Font = new Font("Segoe UI", 10F);
            this.Controls.Clear();

            // --- ANA TAŞIYICI (Menüden kurtarmak için 260px boşluk) ---
            Panel mainContainer = new Panel();
            mainContainer.Location = new Point(260, 0);
            mainContainer.Size = new Size(this.Width - 280, this.Height);
            mainContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(mainContainer);

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "KARTLARIM VE BORÇ ÖDEME";
            lblBaslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(0, 50, 100);
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.AutoSize = true;
            mainContainer.Controls.Add(lblBaslik);

            // --- SOL TARAFTAKİ PANEL (KART LİSTESİ) ---
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(20, 70);
            leftPanel.Size = new Size(600, 600);
            leftPanel.BorderStyle = BorderStyle.FixedSingle;
            mainContainer.Controls.Add(leftPanel);

            // Liste Başlığı
            Label lblListeBaslik = new Label { Text = "Kart Listesi", Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 12, FontStyle.Bold), BackColor = Color.WhiteSmoke, Padding = new Padding(10, 0, 0, 0) };
            leftPanel.Controls.Add(lblListeBaslik);

            // Grid Ayarları (Senin beğendiğin stil)
            gridKartlar = new DataGridView();
            gridKartlar.Dock = DockStyle.Fill;
            gridKartlar.BackgroundColor = Color.White;
            gridKartlar.BorderStyle = BorderStyle.None;
            gridKartlar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridKartlar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            gridKartlar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridKartlar.ColumnHeadersHeight = 40;
            gridKartlar.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            gridKartlar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 255);
            gridKartlar.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridKartlar.RowTemplate.Height = 45;
            gridKartlar.AllowUserToAddRows = false;
            gridKartlar.ReadOnly = true;
            gridKartlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridKartlar.RowHeadersVisible = false;
            gridKartlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Sütunlar
            gridKartlar.Columns.Add("KartNo", "Kart Numarası");
            gridKartlar.Columns.Add("Limit", "Limit");
            gridKartlar.Columns.Add("Borc", "Güncel Borç");

            // Seçim değişince sağ tarafı güncelle
            gridKartlar.SelectionChanged += GridKartlar_SelectionChanged;

            leftPanel.Controls.Add(gridKartlar);

            // --- SAĞ TARAFTAKİ PANEL (DETAY VE ÖDEME) ---
            Panel rightPanel = new Panel();
            rightPanel.Location = new Point(640, 70);
            rightPanel.Size = new Size(400, 600);
            mainContainer.Controls.Add(rightPanel);

            // 1. SANAL KART GÖRÜNÜMÜ
            panelSanalKart = new Panel();
            panelSanalKart.Size = new Size(360, 220);
            panelSanalKart.Location = new Point(10, 0);
            panelSanalKart.Paint += (s, e) => {
                using (LinearGradientBrush brush = new LinearGradientBrush(panelSanalKart.ClientRectangle, Color.FromArgb(0, 80, 160), Color.FromArgb(0, 120, 210), 45F))
                    e.Graphics.FillRectangle(brush, panelSanalKart.ClientRectangle);
            };
            rightPanel.Controls.Add(panelSanalKart);

            // Kart üzerindeki yazılar
            panelSanalKart.Controls.Add(new Label { Text = "TÜRKİYE YATIRIM", ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true });
            panelSanalKart.Controls.Add(new Label { Text = "", BackColor = Color.Gold, Size = new Size(50, 35), Location = new Point(20, 60) }); // Çip

            lblKartNo = new Label { Text = "**** **** **** ****", ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Consolas", 18, FontStyle.Bold), Location = new Point(20, 110), AutoSize = true };
            panelSanalKart.Controls.Add(lblKartNo);

            lblKartSahibi = new Label { Text = Session.AdSoyad?.ToUpper(), ForeColor = Color.WhiteSmoke, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(20, 170), AutoSize = true };
            panelSanalKart.Controls.Add(lblKartSahibi);

            // 2. ÖZET BİLGİLER (Kartın Altında)
            GroupBox grpOzet = new GroupBox { Text = "Kart Özeti", Location = new Point(10, 230), Size = new Size(360, 100), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            rightPanel.Controls.Add(grpOzet);

            lblSeciliKartLimit = new Label { Text = "Limit: 0,00 ₺", Location = new Point(20, 30), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.Gray };
            lblSeciliKartBorc = new Label { Text = "Borç: 0,00 ₺", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.Red };
            grpOzet.Controls.Add(lblSeciliKartLimit);
            grpOzet.Controls.Add(lblSeciliKartBorc);

            // 3. ÖDEME ALANI
            GroupBox grpOdeme = new GroupBox { Text = "Borç Ödeme İşlemi", Location = new Point(10, 350), Size = new Size(360, 220), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            rightPanel.Controls.Add(grpOdeme);

            // Hesap Seçimi
            grpOdeme.Controls.Add(new Label { Text = "Ödenecek Hesap:", Location = new Point(20, 40), AutoSize = true, Font = new Font("Segoe UI", 9) });
            cmbHesaplar = new ComboBox { Location = new Point(20, 65), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            grpOdeme.Controls.Add(cmbHesaplar);

            // Tutar
            grpOdeme.Controls.Add(new Label { Text = "Ödenecek Tutar (TL):", Location = new Point(20, 110), AutoSize = true, Font = new Font("Segoe UI", 9) });
            numOdeme = new NumericUpDown { Location = new Point(20, 135), Width = 150, DecimalPlaces = 2, Maximum = 1000000, Font = new Font("Segoe UI", 12) };
            grpOdeme.Controls.Add(numOdeme);

            // Buton
            btnBorcOde = new Button();
            btnBorcOde.Text = "BORÇ ÖDE";
            btnBorcOde.Location = new Point(190, 133);
            btnBorcOde.Size = new Size(150, 32);
            btnBorcOde.BackColor = Color.FromArgb(0, 102, 204);
            btnBorcOde.ForeColor = Color.White;
            btnBorcOde.FlatStyle = FlatStyle.Flat;
            btnBorcOde.FlatAppearance.BorderSize = 0;
            btnBorcOde.Cursor = Cursors.Hand;
            btnBorcOde.Click += btnBorcOde_Click;
            grpOdeme.Controls.Add(btnBorcOde);
        }

        // --- VERİ YÜKLEME ---
        private async Task KartlariYukle()
        {
            gridKartlar.Rows.Clear();
            var kartlar = await _krediRepo.GetByMusteriIdAsync(Session.MusteriId);

            foreach (var kart in kartlar)
            {
                int rowIndex = gridKartlar.Rows.Add(
                    FormatCardNumber(kart.KartNumarasi),
                    $"{kart.Limit:N2} ₺",
                    $"{kart.GuncelBorc:N2} ₺"
                );
                gridKartlar.Rows[rowIndex].Tag = kart; // Nesneyi sakla
            }
        }

        private async Task HesaplariDoldur()
        {
            var hesaplar = await _hesapRepo.GetByMusteriIdAsync(Session.MusteriId);
            var vadesizler = hesaplar.Where(x => x.HesapTuruId == 1).ToList(); // Sadece Vadesiz TL

            cmbHesaplar.DataSource = vadesizler.Any() ? vadesizler : hesaplar;
            cmbHesaplar.DisplayMember = "HesapNo";
            cmbHesaplar.ValueMember = "Id";
        }

        // --- SEÇİM DEĞİŞİNCE GÖRSELİ GÜNCELLE ---

        private void GridKartlar_SelectionChanged(object sender, EventArgs e)
        {
            // Eğer seçim yoksa işlem yapma
            if (gridKartlar.SelectedRows.Count == 0) return;

            // KORUMA KALKANI: Tag henüz atanmamışsa (null ise) hemen çık!
            // Bu satır hatayı engelleyen kısımdır.
            if (gridKartlar.SelectedRows[0].Tag == null) return;

            var kart = (KrediKarti)gridKartlar.SelectedRows[0].Tag;

            // Ekstra güvenlik: Çevirme işlemi başarısız olursa çık
            if (kart == null) return;

            // --- Mavi Kartı Güncelle ---
            // lblKartNo henüz oluşturulmadıysa (nadir durum) hata verme
            if (lblKartNo != null)
                lblKartNo.Text = FormatCardNumber(kart.KartNumarasi);

            if (lblKartSahibi != null)
                lblKartSahibi.Text = Session.AdSoyad?.ToUpper();

            // --- Özeti Güncelle ---
            if (lblSeciliKartLimit != null)
                lblSeciliKartLimit.Text = $"Limit: {kart.Limit:N2} ₺";

            if (lblSeciliKartBorc != null)
                lblSeciliKartBorc.Text = $"Güncel Borç: {kart.GuncelBorc:N2} ₺";

            // --- Ödeme Kutusunu Hazırla ---
            if (numOdeme != null)
            {
                // Varsayılan olarak borç kadarını yaz ama negatif olmasın
                numOdeme.Value = (kart.GuncelBorc > 0) ? kart.GuncelBorc : 0;
            }
        }

        // --- ÖDEME İŞLEMİ ---
        private async void btnBorcOde_Click(object sender, EventArgs e)
        {
            if (gridKartlar.SelectedRows.Count == 0) { MessageBox.Show("Lütfen listeden bir kart seçin."); return; }
            if (cmbHesaplar.SelectedItem == null) { MessageBox.Show("Lütfen ödeme yapılacak hesabı seçin."); return; }
            if (numOdeme.Value <= 0) { MessageBox.Show("Lütfen geçerli bir tutar girin."); return; }

            var kart = (KrediKarti)gridKartlar.SelectedRows[0].Tag;
            decimal odenecekTutar = numOdeme.Value;
            int hesapId = (int)cmbHesaplar.SelectedValue;

            if (odenecekTutar > kart.GuncelBorc)
            {
                if (MessageBox.Show("Ödemek istediğiniz tutar güncel borçtan fazla. Devam edilsin mi?", "Uyarı", MessageBoxButtons.YesNo) == DialogResult.No)
                    return;
            }

            btnBorcOde.Enabled = false;
            try
            {
                await _krediRepo.BorcOdeAsync(kart.Id, hesapId, odenecekTutar);
                MessageBox.Show("Ödeme başarıyla gerçekleşti!");

                // Ekranı Yenile
                await KartlariYukle();
                await HesaplariDoldur(); // Hesap bakiyesi düştüğü için onu da yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                btnBorcOde.Enabled = true;
            }
        }

        private string FormatCardNumber(string num)
        {
            if (string.IsNullOrEmpty(num) || num.Length < 16) return num;
            return $"{num.Substring(0, 4)} {num.Substring(4, 4)} {num.Substring(8, 4)} {num.Substring(12, 4)}";
        }
    }
}