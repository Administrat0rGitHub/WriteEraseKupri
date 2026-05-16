using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.AppForms;
using WindowsFormsApp.Models;


namespace WindowsFormsApp.CustomControls
{
    public partial class ProductUserControls : UserControl
    {
        Product _product;
        public ProductUserControls(Product product)
        {
            InitializeComponent();
            _product = product;
            FillUserControls();
        }
        private void FillUserControls()
        {
            categoryAndNameLabel.Text = $"{_product.ProductName} | {_product.Category}";
            descriptionLabel.Text = $"Описание:{_product.Description}";
            priceLabel.Text = $"Цена: {_product.Price.ToString()}";
            supplierLabel.Text= $"Поставщик: {_product.Supplier.SupplierName}";
            manufacturerLabel.Text= $"Производитель:{_product.Manufacturer.ManufacturerName}";
            unitLabel.Text=$"Единица измерения: {_product.UnitOfMeasurement}";
            stockLabel.Text= $"Количество на складе: {_product.Stock}";
            discountLabel.Text= $"Скидка: {_product.RealDiscount}";

            if (_product.RealDiscount >= 7)
            {
                this.BackColor = ColorTranslator.FromHtml("#f1fcb2");
            }
            else { this.BackColor = ColorTranslator.FromHtml("#ceeafa"); }


        }

        private void panel1_Click(object sender, EventArgs e)
        {
            CreateUpdateForm createUpdateForm = new CreateUpdateForm(_product);
             DialogResult saved = createUpdateForm.ShowDialog();
            if (saved == DialogResult.OK)
            {
                MainForm mainForm = (MainForm)Parent.Parent.Parent.Parent;
                mainForm.RefreshProduct();

            }
        }
    }
}
