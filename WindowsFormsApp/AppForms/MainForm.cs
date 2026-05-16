using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.CustomControls;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.AppForms
{
    public partial class MainForm : Form
    {
        User _user = Program.currentUser;
        public MainForm()
        {
            InitializeComponent();
            sortiComboBox.SelectedIndex = 0;
            filterComboBox.SelectedIndex = 0;
            AcssesControl();
            SetName();



        }

        private void SetName()
        {
            if (_user != null)
            {
                label4.Text = _user.FullName;
            }else
            {
                label4.Text = "Гость";
            }
        }

        public void RefreshProduct()
        {
            flowLayoutPanel1.Controls.Clear();
            IQueryable<Product> productsIQueryable = Program.context.Product;

            if (!string.IsNullOrWhiteSpace(searhTextBox.Text))
            {
                productsIQueryable = productsIQueryable.Where(p => p.Categories.CategoryName.ToLower().Contains(searhTextBox.Text.ToLower()) ||
                p.Supplier.SupplierName.ToLower().Contains(searhTextBox.Text.ToLower()) ||
                p.ProductName.ToLower().Contains(searhTextBox.Text.ToLower()) ||
                p.Description.Contains(searhTextBox.Text.ToLower()) ||
                p.Manufacturer.ManufacturerName.ToLower().Contains(searhTextBox.Text.ToLower()) ||
                p.Sku.ToLower().Contains(searhTextBox.Text.ToLower())
                );
            }

            if (sortiComboBox.SelectedIndex == 0)
            {
                productsIQueryable = productsIQueryable.OrderByDescending(p => p.Price);
            }
            else
            {
                productsIQueryable = productsIQueryable.OrderBy(p => p.Price);
            }

            if (filterComboBox.SelectedIndex > 0)
            {
                string filter = filterComboBox.Text;
                productsIQueryable = productsIQueryable.Where(c => c.Category.Equals(filter));

            }

            var products = productsIQueryable.ToList();
            foreach (Product product in products)
            {
                ProductUserControls productUserControls = new ProductUserControls(product);
                flowLayoutPanel1.Controls.Add(productUserControls);
            }

        }
        private void AcssesControl()
        {
            if (_user != null)
            {
                if (_user.Role == "Администратор" || _user.Role == "Менеджер")
                {
                    filterComboBox.Enabled= true;
                    sortiComboBox.Enabled= true;
                    searhTextBox.Enabled= true;
                }
            }
        }


        private void sortiComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProduct();
        }

        private void searhTextBox_TextChanged(object sender, EventArgs e)
        {
            RefreshProduct();
        }

        private void filterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshProduct();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateF createUpdateForm = new CreateF();
            createUpdateForm.Show();
        }
    }
}
