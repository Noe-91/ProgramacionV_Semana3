namespace Semana3_NoeliaRamos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnMostrar;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.CheckBox chkSaludo;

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
            this.btnMostrar = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.chkSaludo = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();

            this.txtNombre.Location = new System.Drawing.Point(40, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 23);

            this.chkSaludo.AutoSize = true;
            this.chkSaludo.Location = new System.Drawing.Point(40, 70);
            this.chkSaludo.Name = "chkSaludo";
            this.chkSaludo.Size = new System.Drawing.Size(66, 19);
            this.chkSaludo.Text = "Saludar";

            this.btnMostrar.Location = new System.Drawing.Point(40, 110);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(100, 30);
            this.btnMostrar.Text = "Mostrar";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);

            this.ClientSize = new System.Drawing.Size(300, 180);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.chkSaludo);
            this.Controls.Add(this.btnMostrar);
            this.Name = "Form1";
            this.Text = "Semana 3";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
