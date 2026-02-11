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
    public partial class orderForm : Form
    {
        public orderForm()
        {
            InitializeComponent();
            LoadOrders();
        }
        private readonly DB db = new DB();
        public void LoadOrders()
        {
            flowLayoutPanel1.Controls.Clear();

            var orders = db.GetOrders();

            foreach (var order in orders)
            {
                var orderCard = new orderUC
                {

                };

                orderCard.Order = order;
                flowLayoutPanel1.Controls.Add(orderCard);

            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            var form = new mainForm();
            this.Hide();
            form.Show();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new orderAddForm();
            form.Show();
        }
    }
}
