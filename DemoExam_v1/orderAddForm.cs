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
using System.Xml.Linq;

namespace DemoExam_v1
{
    public partial class orderAddForm : Form
    {
        private readonly int? _orderId = null;
        private readonly DB db = new DB();
        public orderAddForm()
        {
            InitializeComponent();
            LoadDependencies();
        }
        public orderAddForm(Order order) : this() // ← вызываем базовый конструктор
        {
            _orderId = order.Id;
            Text = "Редактировать заказ";
            lblLabel.Text = "Редактирование заказа";
            FillForm(order); // ← заполняем поля данными заказа
        }

        private void FillForm(Order order)
        {
            // Даты
            mtxtDateOrder.Text = order.DateOrder;
            mtxtDateDelivery.Text = order.DateDelivery;

            // ComboBox'ы (выбираем по ID)
            if (!string.IsNullOrEmpty(order.Pickup) && int.TryParse(order.Pickup, out int pickupId))
            {
                cmbPickup.SelectedValue = pickupId; // ← теперь передаём число!
            }
            else
            {
                cmbPickup.SelectedIndex = -1; // ← если ID не найден, сбрасываем выбор
            }

            if (!string.IsNullOrEmpty(order.User) && int.TryParse(order.Pickup, out int userId))
            {
                cmbUser.SelectedValue = userId; // ← теперь передаём число!
            }
            else
            {
                cmbUser.SelectedIndex = -1; // ← если ID не найден, сбрасываем выбор
            }

            if (!string.IsNullOrEmpty(order.Status) && int.TryParse(order.Status, out int statusId))
            {
                cmbStatus.SelectedValue = statusId; // ← теперь передаём число!
            }
            else
            {
                cmbStatus.SelectedIndex = -1; // ← если ID не найден, сбрасываем выбор
            }

            if (!string.IsNullOrEmpty(order.Article))
            {
                cmbArticle.Text = order.Article; // или ищи по значению в списке
                numQuantity.Value = order.Quantity;
            }
            // Загружаем позиции заказа в список/таблицу
            
        }

        

        private void LoadDependencies()
        {
            // Заполняем ComboBox данными
            cmbArticle.DataSource = new DB().GetOrderArticles();
            cmbArticle.DisplayMember = "Name";
            cmbArticle.ValueMember = "Name";

            cmbPickup.DataSource = new DB().GetPickups();
            cmbPickup.DisplayMember = "Name";
            cmbPickup.ValueMember = "Id";

            cmbStatus.DataSource = new DB().GetStatuses();
            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "Id";

            cmbUser.DataSource = new DB().GetUsers();
            cmbUser.DisplayMember = "Name";
            cmbUser.ValueMember = "Id";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //тут собственно нейронка сделала(
            string dateOrderText = mtxtDateOrder.Text.Replace("_", "").Trim();
            if (!DateTime.TryParseExact(dateOrderText, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime dateOrder))
            {
                MessageBox.Show("Неверный формат даты заказа. Используйте формат ГГГГ.ММ.ДД", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string dateDeliveryText = mtxtDateDelivery.Text.Replace("_","".Trim());
                if (!DateTime.TryParseExact(dateDeliveryText, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime dateDelivery))
                {
                    MessageBox.Show("Неверный формат даты доставки!\nИспользуйте формат: ГГГГ.ММ.ДД", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
          
            

            int fkPickupAddress = (int)cmbPickup.SelectedValue;
            int fkStatus = (int)cmbStatus.SelectedValue;
            int fkUser = (int)cmbUser.SelectedValue;

            var items = new List<orderItems>
            {
                new orderItems
                {
                    Article = (string)cmbArticle.SelectedValue,
                    Quantity = (int)numQuantity.Value
                }
            };

            try
            { 
                if (_orderId.HasValue)
                {
                    db.EditOrder(
                    _orderId.Value,
                    dateOrder,
                    dateDelivery,
                    (int)cmbPickup.SelectedValue,
                    (int)cmbUser.SelectedValue,
                    (int)cmbStatus.SelectedValue,
                    new List<orderItems> {
                        new orderItems {
                            Article = cmbArticle.Text,
                            Quantity = (int)numQuantity.Value
                        }
                    }
                );
                    MessageBox.Show("Заказ обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else {
                    int orderId = db.AddOrder(dateOrder, dateDelivery, fkPickupAddress, fkUser, fkStatus, items);
                    MessageBox.Show($"Заказ успешно добавлен с ID: {orderId}", "Успешно создан заказ", MessageBoxButtons.OK);
                    this.Close(); 
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        
       
    }
}
