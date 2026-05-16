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
    public partial class CreateF : Form
    {
        Product _product;
        public CreateF(Product product)
        {
            InitializeComponent();
            _product = product;
        }
        public CreateF()
        {
            InitializeComponent();
            _product = new Product();

        }
        private void productBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            if (_product.isNew())
            {
                Program.context.Product.Add(_product);

            }
            if (this.Validate())
            {

                this.productBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.writeEraseDataSet1);
            }
            else
            {
                MessageBox.Show($"Ошибка при сохранении в БД:");
            }
        }

        private void CreateF_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet1.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.writeEraseDataSet1.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet1.Supplier". При необходимости она может быть перемещена или удалена.
            this.supplierTableAdapter.Fill(this.writeEraseDataSet1.Supplier);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet1.Manufacturer". При необходимости она может быть перемещена или удалена.
            this.manufacturerTableAdapter.Fill(this.writeEraseDataSet1.Manufacturer);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "writeEraseDataSet1.Product". При необходимости она может быть перемещена или удалена.
            this.productTableAdapter.Fill(this.writeEraseDataSet1.Product);

            int index = productBindingSource.Find("IdProduct", _product.IdProduct);

            if (index >= 0)
            {
                productBindingSource.Position = index; // Форма отобразит нужный товар
            }

        }
    }
}
