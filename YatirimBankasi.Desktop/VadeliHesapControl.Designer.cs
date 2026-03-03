namespace YatirimBankasi.Desktop
{
    partial class VadeliHesapControl
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbVadesizHesaplar = new System.Windows.Forms.ComboBox();
            this.numTutar = new System.Windows.Forms.NumericUpDown();
            this.cmbVadeSuresi = new System.Windows.Forms.ComboBox();
            this.lblKazancSonuc = new System.Windows.Forms.Label();
            this.btnHesapAc = new System.Windows.Forms.Button();
            this.lblHesap = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.lblVadeSuresi = new System.Windows.Forms.Label();
            this.lblKazanc = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).BeginInit();
            this.SuspendLayout();
            
            // cmbVadesizHesaplar
            this.cmbVadesizHesaplar.FormattingEnabled = true;
            this.cmbVadesizHesaplar.Location = new System.Drawing.Point(500, 260);
            this.cmbVadesizHesaplar.Name = "cmbVadesizHesaplar";
            this.cmbVadesizHesaplar.Size = new System.Drawing.Size(300, 28);
            this.cmbVadesizHesaplar.TabIndex = 0;
            this.cmbVadesizHesaplar.BackColor = System.Drawing.Color.White;
            this.cmbVadesizHesaplar.ForeColor = System.Drawing.Color.Black;
            
            // numTutar
            this.numTutar.DecimalPlaces = 2;
            this.numTutar.Location = new System.Drawing.Point(500, 320);
            this.numTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numTutar.Name = "numTutar";
            this.numTutar.Size = new System.Drawing.Size(300, 27);
            this.numTutar.TabIndex = 1;
            
            // cmbVadeSuresi
            this.cmbVadeSuresi.FormattingEnabled = true;
            this.cmbVadeSuresi.Items.AddRange(new object[] { "30", "60", "90", "180", "365" });
            this.cmbVadeSuresi.Location = new System.Drawing.Point(500, 380);
            this.cmbVadeSuresi.Name = "cmbVadeSuresi";
            this.cmbVadeSuresi.Size = new System.Drawing.Size(300, 28);
            this.cmbVadeSuresi.TabIndex = 2;
            this.cmbVadeSuresi.BackColor = System.Drawing.Color.White;
            this.cmbVadeSuresi.ForeColor = System.Drawing.Color.Black;
            
            // lblKazancSonuc
            this.lblKazancSonuc.AutoSize = true;
            this.lblKazancSonuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKazancSonuc.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblKazancSonuc.Location = new System.Drawing.Point(500, 440);
            this.lblKazancSonuc.Name = "lblKazancSonuc";
            this.lblKazancSonuc.Size = new System.Drawing.Size(80, 23);
            this.lblKazancSonuc.TabIndex = 3;
            this.lblKazancSonuc.Text = "0,00 TL";
            
            // btnHesapAc
            this.btnHesapAc.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.btnHesapAc.ForeColor = System.Drawing.Color.White;
            this.btnHesapAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapAc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHesapAc.Location = new System.Drawing.Point(500, 500);
            this.btnHesapAc.Name = "btnHesapAc";
            this.btnHesapAc.Size = new System.Drawing.Size(150, 45);
            this.btnHesapAc.TabIndex = 4;
            this.btnHesapAc.Text = "Hesap Aç";
            this.btnHesapAc.UseVisualStyleBackColor = false;
            this.btnHesapAc.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // lblHesap
            this.lblHesap.AutoSize = true;
            this.lblHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHesap.Location = new System.Drawing.Point(350, 260);
            this.lblHesap.Name = "lblHesap";
            this.lblHesap.Size = new System.Drawing.Size(98, 23);
            this.lblHesap.TabIndex = 5;
            this.lblHesap.Text = "Vadesiz Hesap:";
            
            // lblTutar
            this.lblTutar.AutoSize = true;
            this.lblTutar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTutar.Location = new System.Drawing.Point(350, 320);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(51, 23);
            this.lblTutar.TabIndex = 6;
            this.lblTutar.Text = "Tutar:";
            
            // lblVadeSuresi
            this.lblVadeSuresi.AutoSize = true;
            this.lblVadeSuresi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVadeSuresi.Location = new System.Drawing.Point(350, 380);
            this.lblVadeSuresi.Name = "lblVadeSuresi";
            this.lblVadeSuresi.Size = new System.Drawing.Size(104, 23);
            this.lblVadeSuresi.TabIndex = 7;
            this.lblVadeSuresi.Text = "Vade Süresi (gün):";
            
            // lblKazanc
            this.lblKazanc.AutoSize = true;
            this.lblKazanc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKazanc.Location = new System.Drawing.Point(350, 440);
            this.lblKazanc.Name = "lblKazanc";
            this.lblKazanc.Size = new System.Drawing.Size(122, 23);
            this.lblKazanc.TabIndex = 8;
            this.lblKazanc.Text = "Tahmini Kazanç:";
            
            // VadeliHesapControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblKazanc);
            this.Controls.Add(this.lblVadeSuresi);
            this.Controls.Add(this.lblTutar);
            this.Controls.Add(this.lblHesap);
            this.Controls.Add(this.btnHesapAc);
            this.Controls.Add(this.lblKazancSonuc);
            this.Controls.Add(this.cmbVadeSuresi);
            this.Controls.Add(this.numTutar);
            this.Controls.Add(this.cmbVadesizHesaplar);
            this.Name = "VadeliHesapControl";
            this.Size = new System.Drawing.Size(1370, 536);
            this.Padding = new System.Windows.Forms.Padding(20, 200, 20, 20);
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        internal System.Windows.Forms.ComboBox cmbVadesizHesaplar;
        internal System.Windows.Forms.NumericUpDown numTutar;
        internal System.Windows.Forms.ComboBox cmbVadeSuresi;
        internal System.Windows.Forms.Label lblKazancSonuc;
        internal System.Windows.Forms.Button btnHesapAc;
        private System.Windows.Forms.Label lblHesap;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Label lblVadeSuresi;
        private System.Windows.Forms.Label lblKazanc;
    }
}
