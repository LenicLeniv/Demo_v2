using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoExam_v1
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private readonly DB db = new DB();

        public void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();

            var products = db.GetProducts();

            foreach (var product in products)
            {
                var productCard = new productUC
                {
                    
                };

                productCard.Product = product;
                flowLayoutPanel1.Controls.Add(productCard);

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var addForm = new addForm())
            {

                if (addForm.ShowDialog() == DialogResult.OK)
                {

                    LoadProducts(); 
                }
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            var form = new orderForm();
            form.Show();
            this.Hide();
        }
    }
}


