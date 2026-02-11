using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoExam_v1
{
    public partial class enterForm : Form
    {
        public enterForm()
        {
            
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string username = txtLogin.Text;
            string password = txtPassword.Text;
            

            DB db = new DB();

            if (!db.ValidateUser(username, password))
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }


            if (db.ValidateUser(username, password));
            {
                
                var form = new mainForm();
                form.Show();
                this.Hide();
            }
            

        }
    }
}
