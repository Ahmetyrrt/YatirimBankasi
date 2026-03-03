namespace YatirimBankasi.Desktop
{
    partial class DashboardControl
    {
        /// <summary> 
        ///Gerekli tasarýmcý deðiþkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanýlan tüm kaynaklarý temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doðru; aksi halde yanlýþ.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileþen Tasarýmcýsý üretimi kod

        /// <summary> 
        /// Tasarýmcý desteði için gerekli metot
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(1370, 800);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResumeLayout(false);
        }

        #endregion
    }
}
