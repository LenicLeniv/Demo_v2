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
    public partial class orderUC : UserControl
    {
        private Order _order;

        public orderUC()
        {
            InitializeComponent();
        }
        public Order Order
        {
            get { return _order; }
            set
            {
                _order = value;
                lblArticle.Text = "Артикул: " + value.Article;
                lblDateOrder.Text = "Дата заказа: " + value.DateOrder;
                lblStatus.Text = "Статус: " + value.Status;
                lblPickup.Text = "Адрес Доставки: " + value.Pickup;
                lblDateDelivery.Text = "Дата доставки: " + value.DateDelivery;
            }


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int orderId = this.Order.Id;
            var result = MessageBox.Show("Вы точно хотите удалить заказ?", "Удаление заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                new DB().DeleteOrder(orderId);
                MessageBox.Show("Заказ успешно удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Parent.Controls.Remove(this);

            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            using (var editForm = new orderAddForm(_order)) // ← та же форма, что и для добавления!
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Обновляем список заказов в основной форме
                    var form = this.FindForm() as orderForm;
                    form?.LoadOrders(); // ← метод, который перезагружает карточки
                }
            }


        }
    }
}
