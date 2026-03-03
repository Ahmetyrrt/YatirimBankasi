namespace YatirimBankasi.Desktop
{
    partial class LoginForm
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
            
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Name = "LoginForm";
            this.Text = "Yatýrým Bankasý - Giriþ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            
            this.ResumeLayout(false);
        }
    }
}
