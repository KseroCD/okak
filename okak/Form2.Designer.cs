namespace okak
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtBook;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.ListBox listBooks;
        private System.Windows.Forms.Button btnBack;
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
            this.txtBook = new System.Windows.Forms.TextBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.listBooks = new System.Windows.Forms.ListBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.label1.Location = new System.Drawing.Point(90, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 32);
            this.label1.Text = "Каталог книг";

            this.txtBook.Location = new System.Drawing.Point(40, 70);
            this.txtBook.Name = "txtBook";
            this.txtBook.Size = new System.Drawing.Size(280, 22);
            this.txtBook.TabIndex = 0;

            this.btnAddBook.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddBook.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddBook.Location = new System.Drawing.Point(90, 110);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(180, 45);
            this.btnAddBook.TabIndex = 1;
            this.btnAddBook.Text = "Добавить книгу";
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);

            this.listBooks.FormattingEnabled = true;
            this.listBooks.ItemHeight = 16;
            this.listBooks.Location = new System.Drawing.Point(40, 180);
            this.listBooks.Name = "listBooks";
            this.listBooks.Size = new System.Drawing.Size(280, 116);
            this.listBooks.TabIndex = 2;

            this.btnBack.BackColor = System.Drawing.Color.LightCoral;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBack.Location = new System.Drawing.Point(90, 320);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 45);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "Вернуться на главную";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(370, 400);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBook);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.listBooks);
            this.Controls.Add(this.btnBack);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Каталог книг";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}