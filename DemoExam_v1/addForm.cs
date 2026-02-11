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
    public partial class addForm : Form
    {
        private readonly int? _productId = null;
        private readonly DB db = new DB();
        public addForm()
        {
            InitializeComponent();
            LoadDependencies();
        }

        public addForm(Product product) : this() // вызываем базовый конструктор
        {
            _productId = product.id;
            Text = "Редактировать товар"; // Меняем заголовок
            lblLabel.Text = "Редактирование товара";
            FillForm(product); // Заполняем поля данными
        }




        private void LoadDependencies()
        {
            // Заполняем ComboBox данными
            cmbCategory.DataSource = new DB().GetProductCategories();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            cmbSupplier.DataSource = new DB().GetSuppliers();
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";

            cmbProducer.DataSource = new DB().GetProducers();
            cmbProducer.DisplayMember = "Name";
            cmbProducer.ValueMember = "Id";
        }

        // Ниже методы для редактирования!! 
        private void FillForm(Product product)
        {
            txtArticle.Text = product.article;
            txtName.Text = product.name;
            txtDesc.Text = product.description;
            numPrice.Value = product.price;
            numQuantity.Value = product.quantity;
            numSale.Value = product.sale;
            txtPhoto.Text = product.photo ?? ""; // null → пустая строка

            // Выбираем категорию в ComboBox
            cmbCategory.SelectedValue = GetCategoryIdByName(product.category);
            cmbSupplier.SelectedValue = GetSupplierIdByName(product.supplier);
            cmbProducer.SelectedValue = GetProducerIdByName(product.producer);
        }
        
        
        private int GetCategoryIdByName(string name)
        {
           
            var categories = db.GetProductCategories();
            return categories.First(c => c.Name == name).Id;
        }

        private int GetSupplierIdByName(string name)
        {
            var suppliers = db.GetSuppliers();
            return suppliers.First(s => s.Name == name).Id;
        }

        private int GetProducerIdByName(string name)
        {
            var producers = db.GetProducers();
            return producers.First(p => p.Name == name).Id;
        }

        //Всё выше касается редактирования, ниже - добавления
        private void btnSave_Click(object sender, EventArgs e)
        {
           //Дима, здесь валидация!!!!! 

            try
            {
                //Редактирование товара
                if (_productId.HasValue)
                {
                    db.UpdateProduct(
                txtArticle.Text,
                _productId.Value,
                db.GetProductNameId(txtName.Text), 
                (int)cmbCategory.SelectedValue,
                (int)cmbSupplier.SelectedValue,
                (int)cmbProducer.SelectedValue,
                (int)numPrice.Value,
                (int)numQuantity.Value,
                (int)numSale.Value,
                txtDesc.Text,
                string.IsNullOrEmpty(txtPhoto.Text) ? null : txtPhoto.Text);
                }
                else {
                    // Добавление нового товара
                    string article = txtArticle.Text;
                    int productNameId = db.GetProductNameId(txtName.Text);
                    int categoryId = (int)cmbCategory.SelectedValue;
                    int supplierId = (int)cmbSupplier.SelectedValue;
                    int producerId = (int)cmbProducer.SelectedValue;
                    int price = (int)numPrice.Value;
                    int quantity = (int)numQuantity.Value;
                    int sale = (int)numSale.Value;
                    string desc = txtDesc.Text;
                    string photo = txtPhoto.Text;

                    // Добавляем в БД
                    db.AddProduct(article, productNameId, categoryId, supplierId, producerId, price, quantity, sale, desc, photo);

                    MessageBox.Show("Товар добавлен успешно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
