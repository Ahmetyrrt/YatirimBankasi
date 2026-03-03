using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;

namespace YatirimBankasi.Desktop
{
    public partial class VadeliHesaplarimControl : UserControl
    {
        private readonly IHesapRepository _hesapRepo;
        private DataGridView gridVadeliHesaplar;
        private Button btnVadeBoz;
        private Label lblToplamVadeli, lblToplamFaiz, lblOrtalamaSure;
        private Panel panelSummary;

        public VadeliHesaplarimControl(IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _hesapRepo = hesapRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            // BAŞLIK
            var lblBaslik = new Label();
            lblBaslik.Text = "Vadeli Hesaplarım";
            lblBaslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(0, 102, 204);
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.Size = new Size(400, 30);
            this.Controls.Add(lblBaslik);

            // ÖZET PANELLER
            CreateSummaryPanels();

            // DataGridView - Vadeli Hesaplar
            gridVadeliHesaplar = new DataGridView();
            gridVadeliHesaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVadeliHesaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridVadeliHesaplar.Location = new Point(250, 180);
            gridVadeliHesaplar.Name = "gridVadeliHesaplar";
            gridVadeliHesaplar.RowHeadersWidth = 51;
            gridVadeliHesaplar.Size = new Size(this.ClientSize.Width - 270, 280);
            gridVadeliHesaplar.TabIndex = 0;
            gridVadeliHesaplar.AllowUserToAddRows = false;
            gridVadeliHesaplar.Dock = DockStyle.None;
            gridVadeliHesaplar.RowTemplate.Height = 30;
            gridVadeliHesaplar.EnableHeadersVisualStyles = false;
            gridVadeliHesaplar.Margin = new Padding(0);
            // Header styling<
            gridVadeliHesaplar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            gridVadeliHesaplar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridVadeliHesaplar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            
            this.Controls.Add(gridVadeliHesaplar);

            // Button - Vade Boz
            btnVadeBoz = new Button();
            btnVadeBoz.Location = new Point(250, this.ClientSize.Height - 80);
            btnVadeBoz.Name = "btnVadeBoz";
            btnVadeBoz.Size = new Size(150, 40);
            btnVadeBoz.TabIndex = 1;
            btnVadeBoz.Text = "Vadeyi Boz";
            btnVadeBoz.BackColor = Color.FromArgb(0, 102, 204);
            btnVadeBoz.ForeColor = Color.White;
            btnVadeBoz.FlatStyle = FlatStyle.Flat;
            btnVadeBoz.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnVadeBoz.Cursor = Cursors.Hand;
            btnVadeBoz.Click += btnVadeBoz_Click;
            this.Controls.Add(btnVadeBoz);
        }

        private void CreateSummaryPanels()
        {
            // ÖZET PANEL CONTAINER - Sağ tarafa yerleştir
            int summaryWidth = 800;  // 3 panel için toplam genişlik
            int summaryX = this.ClientSize.Width - summaryWidth - 20;  // Sağ tarafa hizala
            
            panelSummary = new Panel();
            panelSummary.Location = new Point(summaryX, 70);
            panelSummary.Size = new Size(summaryWidth, 90);
            panelSummary.BackColor = Color.White;
            panelSummary.BorderStyle = BorderStyle.None;
            this.Controls.Add(panelSummary);

            // 1. TOPLAM BAKIYE PANELI
            CreateSummaryBox(panelSummary, 0, "Toplam Vadeli Bakiye", out lblToplamVadeli);

            // 2. TOPLAM FAİZ PANELI
            CreateSummaryBox(panelSummary, 260, "Tahmin Edilen Faiz", out lblToplamFaiz);

            // 3. ORTALAMA VADE PANELI
            CreateSummaryBox(panelSummary, 520, "Ortalama Vade (Gün)", out lblOrtalamaSure);
        }

        private void CreateSummaryBox(Panel container, int xPos, string title, out Label valueLabel)
        {
            // Dış kutu
            var panel = new Panel();
            panel.Location = new Point(xPos, 0);
            panel.Size = new Size(220, 90);
            panel.BackColor = Color.FromArgb(240, 248, 255);
            panel.BorderStyle = BorderStyle.FixedSingle;
            container.Controls.Add(panel);

            // Başlık
            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 9);
            lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblTitle.Location = new Point(10, 5);
            lblTitle.Size = new Size(200, 20);
            panel.Controls.Add(lblTitle);

            // Değer
            valueLabel = new Label();
            valueLabel.Text = "0,00 ₺";
            valueLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(0, 102, 204);
            valueLabel.Location = new Point(10, 30);
            valueLabel.Size = new Size(200, 35);
            panel.Controls.Add(valueLabel);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Önce tasarımı yap
            GridTasariminiYap();

            // Sonra verileri çek
            await HesaplariListele();
        }

        private void GridTasariminiYap()
        {
            gridVadeliHesaplar.AutoGenerateColumns = false;
            gridVadeliHesaplar.Columns.Clear();

            // 1. Hesap Numarası (IBAN)
            gridVadeliHesaplar.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Hesap Numarası",
                DataPropertyName = "Iban",
                Width = 150
            });

            // 2. Bakiye
            var bakiyeCol = new DataGridViewTextBoxColumn
            {
                HeaderText = "Vadeli Bakiye (₺)",
                DataPropertyName = "Bakiye",
                Width = 120
            };
            bakiyeCol.DefaultCellStyle.Format = "N2";
            bakiyeCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridVadeliHesaplar.Columns.Add(bakiyeCol);

            // 3. Vade Başlangıç
            var vadeBaslangicCol = new DataGridViewTextBoxColumn
            {
                HeaderText = "Açılış Tarihi",
                DataPropertyName = "VadeBaslangıcTarihi",
                Width = 110
            };
            vadeBaslangicCol.DefaultCellStyle.Format = "dd.MM.yyyy";
            gridVadeliHesaplar.Columns.Add(vadeBaslangicCol);

            // 4. Vade Bitiş
            var vadeBitisCol = new DataGridViewTextBoxColumn
            {
                HeaderText = "Vade Bitiş",
                DataPropertyName = "VadeBitisTarihi",
                Width = 110
            };
            vadeBitisCol.DefaultCellStyle.Format = "dd.MM.yyyy";
            gridVadeliHesaplar.Columns.Add(vadeBitisCol);

            // Görsel Ayarlar
            gridVadeliHesaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVadeliHesaplar.MultiSelect = false;
            gridVadeliHesaplar.ReadOnly = true;
            gridVadeliHesaplar.RowHeadersVisible = false;
            gridVadeliHesaplar.AllowUserToAddRows = false;
            gridVadeliHesaplar.BackgroundColor = Color.White;
            
            // Alternating row colors
            gridVadeliHesaplar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
        }

        private async System.Threading.Tasks.Task HesaplariListele()
        {
            try
            {
                // Direkt vadeli hesapları çek
                var vadeliHesaplar = await _hesapRepo.GetVadeliHesaplarByMusteriIdAsync(Session.MusteriId);

                if (vadeliHesaplar == null || !vadeliHesaplar.Any())
                {
                    gridVadeliHesaplar.DataSource = null;
                    GuncelleOzet(0, 0, 0);
                    MessageBox.Show("Hiç vadeli hesabınız bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    gridVadeliHesaplar.DataSource = vadeliHesaplar.ToList();
                    
                    // ÖZETİ GÜNCELLE
                    decimal toplamBakiye = vadeliHesaplar.Sum(x => x.Bakiye);
                    decimal toplamFaiz = 0;  // Faiz hesabı yoksa 0
                    int ortalamaGun = 0;
                    
                    // Vade günlerini hesapla
                    var vadeliListesi = vadeliHesaplar.Where(x => x.VadeBaslangıcTarihi.HasValue && x.VadeBitisTarihi.HasValue).ToList();
                    if (vadeliListesi.Count > 0)
                    {
                        ortalamaGun = (int)vadeliListesi.Average(x => 
                        {
                            var gun = (x.VadeBitisTarihi.Value - x.VadeBaslangıcTarihi.Value).TotalDays;
                            return gun > 0 ? gun : 0;
                        });
                    }
                    
                    GuncelleOzet(toplamBakiye, toplamFaiz, ortalamaGun);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuncelleOzet(decimal toplamBakiye, decimal toplamFaiz, int ortalamaGun)
        {
            lblToplamVadeli.Text = $"{toplamBakiye:N2} ₺";
            lblToplamFaiz.Text = $"{toplamFaiz:N2} ₺";
            lblOrtalamaSure.Text = $"{ortalamaGun} gün";
        }

        private async void btnVadeBoz_Click(object sender, EventArgs e)
        {
            // 1. KONTROL: Kullanıcı bir satır seçti mi?
            if (gridVadeliHesaplar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bozmak istediğiniz vadeli hesabı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ONAY: Kullanıcıya uyarı göster
            DialogResult cevap = MessageBox.Show(
                "DİKKAT! Hesabın vadesini bozuyorsunuz.\n\n" +
                "• Faiz geliri YANACAK.\n" +
                "• Ana paranız vadesiz hesaba aktarılacak.\n" +
                "• Vadeli hesap kapatılacak.\n\n" +
                "Onaylıyor musunuz?",
                "Vade Bozma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            // 3. EĞER EVET DİYORSA İŞLEMİ YAP
            if (cevap == DialogResult.Yes)
            {
                try
                {
                    // Seçili satırın arkasındaki Hesap nesnesini al
                    var seciliSatir = gridVadeliHesaplar.SelectedRows[0];
                    var seciliHesap = (Hesap)seciliSatir.DataBoundItem;

                    int hesapId = seciliHesap.Id;
                    decimal aktarilanTutar = seciliHesap.Bakiye;

                    // Butonu devre dışı bırak (çift tıklamayı önle)
                    btnVadeBoz.Enabled = false;

                    // Vadeyi boz (Repository'deki metod çalışacak)
                    await _hesapRepo.VadeyiBozAsync(hesapId, Session.MusteriId);

                    // Başarı mesajı
                    MessageBox.Show(
                        $"İşlem Başarılı!\n\n" +
                        $"Vadeli hesabınız kapatıldı.\n" +
                        $"{aktarilanTutar:N2} ₺ vadesiz hesabınıza aktarıldı.",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Listeyi yenile
                    await HesaplariListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Butonu tekrar aktif et
                    btnVadeBoz.Enabled = true;
                }
            }
        }
    }
}
