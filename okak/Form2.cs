using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace okak
{
    public partial class Form2 : Form
    {
        private Form1 mainForm;

        public Form2(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
        }
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            string bookName = txtBook.Text.Trim();
            if (string.IsNullOrEmpty(bookName))
            {
                MessageBox.Show(
                    "Введите название книги!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }
            listBooks.Items.Add(bookName);

            txtBook.Clear();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            mainForm.Show();
            this.Close();
        }
    }
}