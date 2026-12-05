using CarSaleManagementSystem.Models;
using CarSaleManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Forms
{
    
    public partial class ProductForm : Form
    {
        ProductService productService = new ProductService();
        CategoryService categoryService = new CategoryService();
        BrandService brandService = new BrandService();
        int productId;
        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadCategories();
            LoadBrands();

        }
        private void LoadCategories()
        {
            cboCategory.DataSource = categoryService.GetAll();

            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";

            cboCategory.SelectedIndex = -1;
        }
        private void LoadBrands()
        {
            cboBrand.DataSource = brandService.GetAll();

            cboBrand.DisplayMember = "brand_name";
            cboBrand.ValueMember = "brand_id";

            cboBrand.SelectedIndex = -1;
        }

        private void LoadProducts()
        {
            dgvProduct.DataSource = productService.GetAllProducts();
            dgvProduct.ClearSelection();
            
            dgvProduct.Columns["CategoryId"].Visible = false;
            dgvProduct.Columns["BrandId"].Visible = false;
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

                productId = Convert.ToInt32(row.Cells["ProductId"].Value);

                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                cboCategory.Text = row.Cells["CategoryName"].Value.ToString();
                cboBrand.Text = row.Cells["BrandName"].Value.ToString();
                numModelYear.Value = Convert.ToInt32(row.Cells["ModelYear"].Value);
                numListPrice.Value = Convert.ToDecimal(row.Cells["ListPrice"].Value);

            }
        }
        private void ClearForm()
        {
            txtProductName.Clear();

            cboBrand.SelectedIndex = -1;
            cboCategory.SelectedIndex = -1;

            numModelYear.Value = 2024;
            numListPrice.Value = 0.01m;

            productId = 0;

            txtProductName.Focus();
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            string product_name = txtProductName.Text.Trim();
     

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name!");
                txtProductName.Focus();
                return;
            }
            try
            {
                Product product = new Product();
                product.ProductName = product_name;
                product.CategoryId = Convert.ToInt32(cboCategory.SelectedValue);
                product.BrandId = Convert.ToInt32(cboBrand.SelectedValue);
                product.ModelYear = Convert.ToInt32(numModelYear.Value);
                product.ListPrice = Convert.ToDecimal(numListPrice.Value);

                productService.Insert(product);
                MessageBox.Show("Insert Category Successfully!");

                ClearForm();

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (productId == 0)
            {
                MessageBox.Show("Please select product!");
                return;
            }

            string productName = txtProductName.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Please enter category name!");
                return;
            }

            try
            {
                Product product = new Product();

                product.ProductId = productId;
                product.ProductName = productName;
                product.CategoryId = Convert.ToInt32(cboCategory.SelectedValue);
                product.BrandId = Convert.ToInt32(cboBrand.SelectedValue);
                product.ModelYear = Convert.ToInt32(numModelYear.Value);
                product.ListPrice = Convert.ToDecimal(numListPrice.Value);
                productService.Update(product);

                MessageBox.Show("Update Product Successfully!");

                productId = 0;
                ClearForm();

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
