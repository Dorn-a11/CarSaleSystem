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
    public partial class StockForm : Form
    {
        StockService stockService = new StockService();
        ProductService productService = new ProductService();
        StoreService storeService = new StoreService();
        public StockForm()
        {
            InitializeComponent();
        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            LoadStock();
            LoadProduct();
            LoadStore();
        }

        private void LoadStock()
        {
            dgvStock.DataSource = stockService.GetAllStock();
            dgvStock.Columns["StoreId"].Visible = false;
            dgvStock.Columns["ProductId"].Visible = false;
        }

        private void LoadProduct()
        {
            cboProduct.DataSource = productService.GetAllProducts();

            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductId";

            cboProduct.SelectedIndex = -1;
        }

        private void LoadStore()
        {
            cboStore.DataSource = storeService.GetAll();

            cboStore.DisplayMember = "StoreName";
            cboStore.ValueMember = "StoreId";

            cboStore.SelectedIndex = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
             

 
            try
            {
                Stock stock = new Stock();
                stock.StoreId = Convert.ToInt32(cboStore.SelectedValue);
                stock.Quantity = Convert.ToInt32(numQuantity.Value);
                stock.ProductId = Convert.ToInt32(cboProduct.SelectedValue);


                stockService.Insert(stock);
                MessageBox.Show("Insert Stock Successfully!");

            

                LoadStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
