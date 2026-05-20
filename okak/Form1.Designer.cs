namespace okak
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnOpenCatalog;
        private System.Windows.Forms.Label label1;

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
            this.btnOpenCatalog = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.label1.Location = new System.Drawing.Point(80, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 37);
            this.label1.Text = "Главное меню";

            this.btnOpenCatalog.BackColor = System.Drawing.Color.LightBlue;
            this.btnOpenCatalog.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnOpenCatalog.Location = new System.Drawing.Point(90, 120);
            this.btnOpenCatalog.Name = "btnOpenCatalog";
            this.btnOpenCatalog.Size = new System.Drawing.Size(180, 60);
            this.btnOpenCatalog.TabIndex = 0;
            this.btnOpenCatalog.Text = "Каталог книг";
            this.btnOpenCatalog.UseVisualStyleBackColor = false;
            this.btnOpenCatalog.Click += new System.EventHandler(this.btnOpenCatalog_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(370, 250);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOpenCatalog);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главное меню";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

