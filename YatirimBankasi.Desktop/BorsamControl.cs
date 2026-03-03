using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using YatirimBankasi.Domain.Entities;
using YatirimBankasi.Infrastructure.Repositories;
using YatirimBankasi.Infrastructure.Services;
using static YatirimBankasi.Infrastructure.Services.KurServisi;

namespace YatirimBankasi.Desktop
{
    public partial class BorsamControl : UserControl
    {
        private readonly IYatirimRepository _yatirimRepo;
        private readonly KurServisi _kurServisi;
        private readonly IHesapRepository _hesapRepo;

        // UI Kontrolleri
        private DataGridView gridPortfoy;
        private Label label1, label2, label3, lblKur, label8;
        private Label lblDolarAlis, lblDolarSatis, lblEuroAlis, lblEuroSatis, lblAltinAlis, lblAltinSatis;
        private Label lblToplam;
        private ComboBox cmbYatirimTuru;
        private Panel panel1;
        private Button btnAl, btnSat;
        private NumericUpDown numMiktar;

        // Listeyi en başta "boş" olarak oluşturuyoruz ki asla null olmasın.
        private List<DovizKuru> _canliKurlar = new List<DovizKuru>();
        private decimal _seciliKurSatisFiyati = 0;
        private decimal _seciliKurAlisFiyati = 0;

        public BorsamControl(IYatirimRepository yatirimRepo, KurServisi kurServisi, IHesapRepository hesapRepo)
        {
            InitializeComponent();
            _yatirimRepo = yatirimRepo;
            _kurServisi = kurServisi;
            _hesapRepo = hesapRepo;
            CreateUI();
        }

        private void CreateUI()
        {
            // DataGridView - Portföyüm
            gridPortfoy = new DataGridView();
            gridPortfoy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPortfoy.Location = new Point(244, 233);
            gridPortfoy.Name = "gridPortfoy";
            gridPortfoy.RowHeadersWidth = 51;
            gridPortfoy.Size = new Size(512, 440);
            gridPortfoy.TabIndex = 0;
            this.Controls.Add(gridPortfoy);

            // Label - Portföyüm Başlığı
            label1 = new Label();
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            label1.Location = new Point(308, 197);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 1;
            label1.Text = "Portföyüm";
            this.Controls.Add(label1);

            // Label - Yatırım Türü
            label2 = new Label();
            label2.AutoSize = true;
            label2.Location = new Point(762, 252);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 2;
            label2.Text = "Yatırım Türü";
            this.Controls.Add(label2);

            // ComboBox - Yatırım Türü
            cmbYatirimTuru = new ComboBox();
            cmbYatirimTuru.FormattingEnabled = true;
            cmbYatirimTuru.Location = new Point(870, 252);
            cmbYatirimTuru.Name = "cmbYatirimTuru";
            cmbYatirimTuru.Size = new Size(227, 28);
            cmbYatirimTuru.TabIndex = 3;
            this.Controls.Add(cmbYatirimTuru);

            // Label - Anlık Kur
            label3 = new Label();
            label3.AutoSize = true;
            label3.Location = new Point(1135, 233);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 4;
            label3.Text = "Anlık Kur";
            this.Controls.Add(label3);

            // Label - Kur Değeri
            lblKur = new Label();
            lblKur.AutoSize = true;
            lblKur.Location = new Point(1233, 233);
            lblKur.Name = "lblKur";
            lblKur.Size = new Size(50, 20);
            lblKur.TabIndex = 5;
            lblKur.Text = "-";
            this.Controls.Add(lblKur);

            // Panel - Kur Listesi Paneli
            panel1 = new Panel();
            panel1.BackColor = Color.FromArgb(60, 60, 60);
            panel1.Location = new Point(1326, 233);
            panel1.Name = "panel1";
            panel1.Size = new Size(247, 492);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            this.Controls.Add(panel1);

            // Panel içine kurlari yazacak labellar
            CreateKurLabels();

            // Label - Miktar
            label8 = new Label();
            label8.AutoSize = true;
            label8.Location = new Point(788, 303);
            label8.Name = "label8";
            label8.Size = new Size(51, 20);
            label8.TabIndex = 9;
            label8.Text = "Miktar";
            this.Controls.Add(label8);

            // NumericUpDown - Miktar
            numMiktar = new NumericUpDown();
            numMiktar.DecimalPlaces = 2;
            numMiktar.Location = new Point(870, 301);
            numMiktar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(150, 27);
            numMiktar.TabIndex = 10;
            this.Controls.Add(numMiktar);

            // Button - Sat
            btnSat = new Button();
            btnSat.BackColor = Color.Red;
            btnSat.Location = new Point(883, 344);
            btnSat.Name = "btnSat";
            btnSat.Size = new Size(94, 29);
            btnSat.TabIndex = 7;
            btnSat.Text = "Sat";
            btnSat.UseVisualStyleBackColor = false;
            btnSat.Click += btnSat_Click;
            this.Controls.Add(btnSat);

            // Button - Al
            btnAl = new Button();
            btnAl.BackColor = Color.FromArgb(0, 192, 0);
            btnAl.Location = new Point(1003, 344);
            btnAl.Name = "btnAl";
            btnAl.Size = new Size(94, 29);
            btnAl.TabIndex = 8;
            btnAl.Text = "Al";
            btnAl.UseVisualStyleBackColor = false;
            btnAl.Click += btnAl_Click;
            this.Controls.Add(btnAl);

            // Label - Toplam
            lblToplam = new Label();
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(959, 445);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(50, 20);
            lblToplam.TabIndex = 11;
            lblToplam.Text = "0 TL";
            this.Controls.Add(lblToplam);
        }

        private void CreateKurLabels()
        {
            // Panel başlığı
            var lblBaslik = new Label();
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBaslik.Location = new Point(53, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(133, 20);
            lblBaslik.TabIndex = 3;
            lblBaslik.Text = "Güncel Fiyat Listesi";
            panel1.Controls.Add(lblBaslik);

            // DOLAR
            var labelDolar = new Label();
            labelDolar.AutoSize = true;
            labelDolar.BackColor = Color.White;
            labelDolar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelDolar.Location = new Point(7, 90);
            labelDolar.Name = "labelDolar";
            labelDolar.Size = new Size(46, 20);
            labelDolar.TabIndex = 0;
            labelDolar.Text = "Dolar";
            panel1.Controls.Add(labelDolar);

            lblDolarAlis = new Label();
            lblDolarAlis.AutoSize = true;
            lblDolarAlis.BackColor = Color.White;
            lblDolarAlis.Location = new Point(110, 77);
            lblDolarAlis.Name = "lblDolarAlis";
            lblDolarAlis.Size = new Size(36, 20);
            lblDolarAlis.TabIndex = 9;
            lblDolarAlis.Text = "Alış:";
            panel1.Controls.Add(lblDolarAlis);

            lblDolarSatis = new Label();
            lblDolarSatis.AutoSize = true;
            lblDolarSatis.BackColor = Color.White;
            lblDolarSatis.Location = new Point(110, 120);
            lblDolarSatis.Name = "lblDolarSatis";
            lblDolarSatis.Size = new Size(43, 20);
            lblDolarSatis.TabIndex = 4;
            lblDolarSatis.Text = "Satış:";
            panel1.Controls.Add(lblDolarSatis);

            // EURO
            var labelEuro = new Label();
            labelEuro.AutoSize = true;
            labelEuro.BackColor = Color.White;
            labelEuro.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelEuro.Location = new Point(13, 231);
            labelEuro.Name = "labelEuro";
            labelEuro.Size = new Size(39, 20);
            labelEuro.TabIndex = 1;
            labelEuro.Text = "Euro";
            panel1.Controls.Add(labelEuro);

            lblEuroAlis = new Label();
            lblEuroAlis.AutoSize = true;
            lblEuroAlis.BackColor = Color.White;
            lblEuroAlis.Location = new Point(110, 202);
            lblEuroAlis.Name = "lblEuroAlis";
            lblEuroAlis.Size = new Size(33, 20);
            lblEuroAlis.TabIndex = 7;
            lblEuroAlis.Text = "Alış";
            panel1.Controls.Add(lblEuroAlis);

            lblEuroSatis = new Label();
            lblEuroSatis.AutoSize = true;
            lblEuroSatis.BackColor = Color.White;
            lblEuroSatis.Location = new Point(110, 254);
            lblEuroSatis.Name = "lblEuroSatis";
            lblEuroSatis.Size = new Size(40, 20);
            lblEuroSatis.TabIndex = 8;
            lblEuroSatis.Text = "Satış";
            panel1.Controls.Add(lblEuroSatis);

            // ALTIN
            var labelAltin = new Label();
            labelAltin.AutoSize = true;
            labelAltin.BackColor = Color.White;
            labelAltin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelAltin.Location = new Point(13, 395);
            labelAltin.Name = "labelAltin";
            labelAltin.Size = new Size(40, 20);
            labelAltin.TabIndex = 2;
            labelAltin.Text = "Altın";
            panel1.Controls.Add(labelAltin);

            lblAltinAlis = new Label();
            lblAltinAlis.AutoSize = true;
            lblAltinAlis.BackColor = Color.White;
            lblAltinAlis.Location = new Point(110, 377);
            lblAltinAlis.Name = "lblAltinAlis";
            lblAltinAlis.Size = new Size(36, 20);
            lblAltinAlis.TabIndex = 6;
            lblAltinAlis.Text = "Alış:";
            panel1.Controls.Add(lblAltinAlis);

            lblAltinSatis = new Label();
            lblAltinSatis.AutoSize = true;
            lblAltinSatis.BackColor = Color.White;
            lblAltinSatis.Location = new Point(110, 426);
            lblAltinSatis.Name = "lblAltinSatis";
            lblAltinSatis.Size = new Size(43, 20);
            lblAltinSatis.TabIndex = 5;
            lblAltinSatis.Text = "Satış:";
            panel1.Controls.Add(lblAltinSatis);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                // 1. Veriyi Çek (İnternet yoksa sahte veri gelecek)
                var gelenVeri = _kurServisi.CanliKurlariGetir();
                if (gelenVeri != null) _canliKurlar = gelenVeri;

                // 2. KUTULARA YAZDIR (Burası Çok Önemli)
                KurlariPaneleYaz(_canliKurlar);

                // 3. ComboBox Doldur - Yatırım Türleri
                var yatirimTurleri = new List<YatirimTuru>
                {
                    new YatirimTuru { Id = 1, Kod = "USD", Ad = "ABD DOLARI" },
                    new YatirimTuru { Id = 2, Kod = "EUR", Ad = "EURO" },
                    new YatirimTuru { Id = 3, Kod = "XAU", Ad = "ALTIN" }
                };
                
                cmbYatirimTuru.DataSource = yatirimTurleri;
                cmbYatirimTuru.DisplayMember = "Ad";      // ABD DOLARI, EURO, ALTIN göster
                cmbYatirimTuru.ValueMember = "Id";        // Id'yi value olarak tut

                // Eventleri Bağla
                cmbYatirimTuru.SelectedIndexChanged += CmbYatirimTuru_SelectedIndexChanged;
                numMiktar.ValueChanged += NumMiktar_ValueChanged;

                // İlk Seçimi Tetikle
                if (yatirimTurleri.Count > 0)
                {
                    cmbYatirimTuru.SelectedIndex = 0;
                    CmbYatirimTuru_SelectedIndexChanged(null, null);
                }

                await PortfoyYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void KurlariPaneleYaz(List<DovizKuru> kurlar)
        {
            Yazdir(kurlar, "USD", lblDolarAlis, lblDolarSatis);
            Yazdir(kurlar, "EUR", lblEuroAlis, lblEuroSatis);
            Yazdir(kurlar, "GA", lblAltinAlis, lblAltinSatis);
        }

        private void Yazdir(List<DovizKuru> liste, string kod, Label lblAlis, Label lblSatis)
        {
            var veri = liste.FirstOrDefault(x => x.Kod == kod);
            if (veri != null)
            {
                lblAlis.Text = $"Alış: {veri.Alis:N2} ₺";
                lblSatis.Text = $"Satış: {veri.Satis:N2} ₺";
                lblSatis.ForeColor = Color.Green; // Satış fiyatı yeşil olsun
            }
        }

        private async System.Threading.Tasks.Task PortfoyYenile()
        {
            try
            {
                var portfoy = await _yatirimRepo.GetPortfoyAsync(Session.MusteriId);
                
                // Yatırım Türlerini mapping için hazırla
                var yatirimTurleri = new Dictionary<int, string>
                {
                    { 1, "ABD DOLARI" },
                    { 2, "EURO" },
                    { 3, "ALTIN" }
                };

                // Portföyü DataGridView'a bağla
                gridPortfoy.DataSource = portfoy.ToList();
                
                // YatirimTuruId column'unun header'ını değiştir
                if (gridPortfoy.Columns["YatirimTuruId"] != null)
                {
                    gridPortfoy.Columns["YatirimTuruId"].HeaderText = "Yatırım Türü";
                }

                // CellFormatting event'i kullan (daha güvenli)
                gridPortfoy.CellFormatting -= GridPortfoy_CellFormatting;
                gridPortfoy.CellFormatting += GridPortfoy_CellFormatting;
                
                // Gereksizleri gizle
                if (gridPortfoy.Columns["Id"] != null) gridPortfoy.Columns["Id"].Visible = false;
                if (gridPortfoy.Columns["MusteriId"] != null) gridPortfoy.Columns["MusteriId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Portföy yenileme hatası: {ex.Message}");
            }
        }

        // CellFormatting event handler
        private void GridPortfoy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && gridPortfoy.Columns[e.ColumnIndex].Name == "YatirimTuruId")
            {
                if (e.Value != null)
                {
                    int turId = Convert.ToInt32(e.Value);
                    var yatirimTurleri = new Dictionary<int, string>
                    {
                        { 1, "ABD DOLARI" },
                        { 2, "EURO" },
                        { 3, "ALTIN" }
                    };

                    if (yatirimTurleri.ContainsKey(turId))
                    {
                        e.Value = yatirimTurleri[turId];
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void CmbYatirimTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbYatirimTuru.SelectedItem is DovizKuru secilen)
            {
                _seciliKurSatisFiyati = secilen.Satis;
                Hesapla();
            }
        }

        private void NumMiktar_ValueChanged(object sender, EventArgs e) => Hesapla();

        private void Hesapla()
        {
            lblToplam.Text = $"{numMiktar.Value * _seciliKurSatisFiyati:N2} TL";
        }

        private async void btnAl_Click(object sender, EventArgs e)
        {
            if (numMiktar.Value <= 0) return;
            decimal toplam = numMiktar.Value * _seciliKurSatisFiyati;

            var hesaplar = await _hesapRepo.GetByMusteriIdAsync(Session.MusteriId);
            var vadesiz = hesaplar.FirstOrDefault(x => x.HesapTuruId == 1);

            if (vadesiz == null || vadesiz.Bakiye < toplam)
            {
                MessageBox.Show("Yetersiz Bakiye veya Vadesiz Hesap Yok!");
                return;
            }

            int turId = cmbYatirimTuru.SelectedValue.ToString() == "USD" ? 1 :
                        cmbYatirimTuru.SelectedValue.ToString() == "EUR" ? 2 : 3;

            await _yatirimRepo.YatirimYapAsync(Session.MusteriId, turId, numMiktar.Value, _seciliKurSatisFiyati, vadesiz.Id, toplam);

            MessageBox.Show("Yatırım Başarılı!");
            await PortfoyYenile();
        }
        private async void btnSat_Click(object sender, EventArgs e)
        {
            if (_seciliKurAlisFiyati == 0)
            {
                MessageBox.Show("Şu an kur bilgisi '0' görünüyor. Lütfen yukarıdan Dolar/Euro seçimini değiştirip tekrar deneyin.");
                return;
            }
            // ----------------------------

            if (numMiktar.Value <= 0)
                // 1. Miktar Kontrolü
                if (numMiktar.Value <= 0)
                {
                    MessageBox.Show("Lütfen satılacak miktarı girin.");
                    return;
                }

            // 2. Fiyat ve Tutar Hesaplama
            // DİKKAT: Satarken "Bankanın Alış Fiyatı"nı kullanıyoruz!
            decimal miktar = numMiktar.Value;
            decimal toplamTutar = miktar * _seciliKurAlisFiyati;

            // 3. Paranın yatacağı Vadesiz TL Hesabını Bul
            var hesaplar = await _hesapRepo.GetByMusteriIdAsync(Session.MusteriId);
            var vadesizHesap = hesaplar.FirstOrDefault(x => x.HesapTuruId == 1); // 1 = Vadesiz Hesap

            if (vadesizHesap == null)
            {
                MessageBox.Show("Paranın aktarılacağı vadesiz TL hesabınız bulunamadı.");
                return;
            }

            try
            {
                // 4. Hangi para birimini satıyoruz? (ID'sini bulalım)
                int yatirimTuruId = 0;
                string secilenKod = cmbYatirimTuru.SelectedValue?.ToString();

                if (secilenKod == "USD") yatirimTuruId = 1;
                else if (secilenKod == "EUR") yatirimTuruId = 2;
                else if (secilenKod == "GA") yatirimTuruId = 3;

                if (yatirimTuruId == 0) return;

                // 5. Repository'deki SATIŞ metodunu çağır (Veritabanı İşlemi)
                // Eğer bu metodun altı kırmızı yanıyorsa, Repository'e eklememişiz demektir.
                await _yatirimRepo.SatisYapAsync(
                    Session.MusteriId,
                    yatirimTuruId,
                    miktar,
                    vadesizHesap.Id,
                    toplamTutar
                );

                // 6. Kullanıcıya Bilgi Ver
                MessageBox.Show($"{miktar} {secilenKod} bozduruldu.\nHesabınıza {toplamTutar:N2} TL eklendi.");

                // 7. Listeyi Yenile (Güncel durumu görelim)
                await PortfoyYenile();
            }
            catch (Exception ex)
            {
                // Yeterli bakiye yoksa Repository hata fırlatır, burada yakalarız
                MessageBox.Show("İşlem Başarısız: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}