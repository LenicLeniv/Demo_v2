using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoExam_v1
{
    public partial class productUC : UserControl
    {
        private Product _product;
        public productUC()
        {
            InitializeComponent();
        }

        public Product Product
        {
            get { return _product; }
            set
            {
                _product = value;
                lblName.Text = value.category + " | " + value.name;
                lblDesc.Text = "Описание товара: " +value.description;
                lblProd.Text = "Производитель: " + value.producer;
                lblSupp.Text = "Поставщик: " + value.supplier;
                int percentprice = value.price - (value.price / 100 * value.sale);
                lblPercent.Text = percentprice.ToString();
                lblPrice.Text = value.price.ToString();
                lblQuantity.Text = "Количество: " + value.quantity.ToString();
                lblSale.Text = value.sale.ToString() + "%";

                if (value.sale > 15)
                    panel2.BackColor = Color.SeaGreen;

                if (value.sale > 0)
                {
                    lblPrice.ForeColor = Color.Red;
                    lblPrice.Font = new Font(lblPrice.Font, FontStyle.Strikeout);
                    
                }

                if (value.quantity == 0)
                {
                    lblPrice.ForeColor = Color.Cyan;
                    lblPrice.Font = new Font(lblPrice.Font, FontStyle.Regular);
                    lblPercent.Hide();
                }
                try
                {
                    if (!string.IsNullOrEmpty(value.photo))
                    {
                        // Обрезаем ".jpg" из строки в БД "1.jpg" = "1"
                        string resourceName = value.photo.Replace(".jpg", "");

                        var img = Properties.Resources.ResourceManager.GetObject(resourceName);

                        if (img is Image image)
                        {
                            pictureBox1.Image = image;
                        }
                        else
                        {
                            throw new Exception("Ресурс не найден");
                        }
                    }
                }
                catch (Exception)
                {
                    // Заглушка на случай ошибки
                    pictureBox1.Image = Properties.Resources.picture;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            int productId = this.Product.id;
            var result = MessageBox.Show("Вы точно хотите удалить товар?", "Удаление товара", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                new DB().DeleteProduct(productId);
                MessageBox.Show("Товар успешно удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Parent.Controls.Remove(this);
                
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_product == null) return;

            using (var editForm = new addForm(_product)) // ← передаём продукт
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // После успешного сохранения — обновляем данные на карточке
                    // Самый простой способ: перезагрузить весь список товаров в основной форме

                    // Нужно вызвать метод основной формы — через событие или напрямую:
                    var mainForm = this.Parent.Parent as mainForm; // ← зависит от структуры твоей формы
                    mainForm?.LoadProducts(); // ← метод, который перезагружает FlowLayoutPanel
                }
            }
        }
    }
}
