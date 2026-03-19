namespace zad5_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.ListBox listBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonCheck = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            // buttonCheck
            this.buttonCheck.Location = new System.Drawing.Point(30, 20);
            this.buttonCheck.Size = new System.Drawing.Size(220, 30);
            this.buttonCheck.Text = "Проверить треугольники";
            this.buttonCheck.Click += new System.EventHandler(this.buttonCheck_Click);

            // listBox1
            this.listBox1.Location = new System.Drawing.Point(30, 70);
            this.listBox1.Size = new System.Drawing.Size(420, 180);

            // Form1
            this.ClientSize = new System.Drawing.Size(500, 280);
            this.Controls.Add(this.buttonCheck);
            this.Controls.Add(this.listBox1);
            this.Text = "Треугольники";

            this.ResumeLayout(false);
        }
    }
}
