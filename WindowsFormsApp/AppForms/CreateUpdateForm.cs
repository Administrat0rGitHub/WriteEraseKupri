using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.AppForms
{
    public partial class CreateUpdateForm : Form
    {
        Product _product;
        public CreateUpdateForm(Product product)
        {
            InitializeComponent();
            _product = product;
            InsertData();
        }

        private void InsertData()
        {
          skuTextBox.Text = _product.Sku;
            productNameTextBox.Text = _product.ProductName;
            unitOfMeasurementTextBox.Text = _product.UnitOfMeasurement;
            priceNumericUpDown.Value = (int)_product.Price;
            maxDiscountNumericUpDown.Value=(int)_product.MaxDiscount;
            realDiscountNumericUpDown.Value= (int)_product.RealDiscount;
            stockNumericUpDown.Value= (int)_product.Stock;
            descriptionTextBox.Text= _product.Description;
            photoTextBox.Text= _product.Photo;
        }

        private void productBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.writeEraseDataSet);

        }

        private void CreateUpdateForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet.Supplier". При необходимости она может быть перемещена или удалена.
            this.supplierTableAdapter.Fill(this.writeEraseDataSet.Supplier);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet.Manufacturer". При необходимости она может быть перемещена или удалена.
            this.manufacturerTableAdapter.Fill(this.writeEraseDataSet.Manufacturer);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet.Product". При необходимости она может быть перемещена или удалена.
            //this.productTableAdapter.Fill(this.writeEraseDataSet.Product);

        }

    }
}
