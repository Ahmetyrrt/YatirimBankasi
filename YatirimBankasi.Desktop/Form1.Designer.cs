namespace YatirimBankasi.Desktop
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Name = "Form1";
            this.Text = "Yatýrým Bankasý";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            
            this.ResumeLayout(false);
        }

        #region Designer support
        #endregion
    }
}
