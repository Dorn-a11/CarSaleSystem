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
    public partial class OrderForm : Form
    {
        ProductService productService = new ProductService();
        VehiclesService vehicleService = new VehiclesService();
        BrandService brandService = new BrandService();
        CategoryService categoryService = new CategoryService();
        StoreService storeService = new StoreService();
        private int selectStore = 0;
        private int selectBrand = 0;
        private int selectCategory = 0;
        private int selectProduct = 0;
        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadStore();
            flpBrand.Controls.Clear();
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();


            SetupCartColumns();
            dgvCart.ClearSelection();
        }

        private void LoadStore()
        {

            List<Store> stores = storeService.GetAll();
            cboStore.DataSource = null;
            cboStore.DisplayMember = "StoreName";
            cboStore.ValueMember = "StoreId";
            cboStore.DataSource = stores;
            cboStore.SelectedIndex = -1;
        }

        private void cboStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cboStore.SelectedIndex == -1)
            {
                return;
            }
            if (cboStore.SelectedValue == null)
            {
                return;
            }
            if(int.TryParse(cboStore.SelectedValue.ToString(),out int storeId))
            {
                selectStore = storeId;
                flpBrand.Controls.Clear();
                flpCategory.Controls.Clear();
                flpProduct.Controls.Clear();
                flpVehicle.Controls.Clear();
                LoadBrand(selectStore);
            }
          


        }
        private void LoadBrand(int storeId) 
        {
            flpBrand.Controls.Clear();
            DataTable dt = brandService.GetByStore(storeId);
            foreach (DataRow dr in dt.Rows)
            {
                Button btnBrand = new Button();
                btnBrand.Text = dr["brand_name"].ToString();
                btnBrand.Tag = Convert.ToInt32(dr["brand_id"]);
                btnBrand.Width = 100;
                btnBrand.Height = 50;
                btnBrand.Margin = new Padding(5);
                btnBrand.ForeColor = Color.Black;
                btnBrand.BackColor = Color.White;
                btnBrand.Click += BtnBrand_Click;
                flpBrand.Controls.Add(btnBrand);
            }
        
        }

        private void BtnBrand_Click(object sender, EventArgs e)
        {
            Button btnBrand = (Button)sender;
            HighlightButton(flpBrand, btnBrand);
            selectBrand = Convert.ToInt32(btnBrand.Tag);
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();
            LoadCategory(selectStore, selectBrand);
        }

        private void LoadCategory(int storeId,int brandId)
        {
            flpCategory.Controls.Clear();
            List<Category> categories = categoryService.GetCategoryByStoreBrand(storeId,brandId);
            foreach (Category c in categories)
            {

                Button btnCategory = new Button();
                btnCategory.Text = c.CategoryName;
                btnCategory.Tag = Convert.ToInt32(c.CategoryId);
                btnCategory.Width = 100;
                btnCategory.Height = 50;
                btnCategory.Margin = new Padding(5);
                btnCategory.ForeColor = Color.White;
                btnCategory.BackColor = Color.Green;
                btnCategory.Click += BtnCategory_Click;
                flpCategory.Controls.Add(btnCategory);

            }
        }

        private void BtnCategory_Click(object sender, EventArgs e)
        {
            Button btnCategory = (Button)sender;
        
            selectCategory = Convert.ToInt32(btnCategory.Tag);
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();
            LoadProduct(selectStore,selectBrand, selectCategory);

        }

        private void LoadProduct(int storeId,int brandId,int categoryId)
        {
            flpProduct.Controls.Clear();
            List<Product> products = productService.GetByStoreBrandAndCategory(storeId, brandId,categoryId);
            foreach(Product product in products)
            {
                Button btn = new Button();
                btn.Text = product.ProductName;
                btn.Tag = product.ProductId;
                btn.Width = 100;
                btn.Height = 50;
                btn.Margin = new Padding(5);
                btn.ForeColor = Color.White;
                btn.BackColor = Color.Green;

                btn.Click += ProductButton_Click;

                flpProduct.Controls.Add(btn);
            }
        }
        private void ProductButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            selectProduct = Convert.ToInt32(btn.Tag);
            flpVehicle.Controls.Clear();
            LoadVehicles(selectStore,selectProduct);

        }
        private void LoadVehicles(int storeId,int productId)
        {
            flpVehicle.Controls.Clear();

            List<Vehicle> vehicles = vehicleService.GetByStoreAndProduct(storeId, productId);

            foreach (Vehicle vehicle in vehicles)
            {
                Button btnVehicle = new Button();

                btnVehicle.Text =
                    "Vehicles ID :"+vehicle.VehicleId+
                    "VIN: " + vehicle.VIN + "\n" +
                    "Engine: " + vehicle.EngineNumber + "\n" +
                    "Color: " + vehicle.Color + "\n" +
                    "Price: " + vehicle.PurchasePrice.ToString("N2");

                // Store Vehicle object
                btnVehicle.Tag = vehicle;

                btnVehicle.Width = 190;
                btnVehicle.Height = 230;
                btnVehicle.Margin = new Padding(5);
                btnVehicle.Click += VehicleButton_Click;

                flpVehicle.Controls.Add(btnVehicle);
            }
        }

        private void VehicleButton_Click(object sender, EventArgs e)
        {
            Button btnVehicle = (Button)sender;
            Vehicle vehicle = (Vehicle)btnVehicle.Tag; 

            // Check duplicate vehicle
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                int vehicleId = Convert.ToInt32(row.Cells["colVehicleId"].Value);

                if (vehicleId == vehicle.VehicleId)
                {
                    MessageBox.Show("This vehicle is already in cart!");
                    return;
                }
            }

            // Add to cart
            dgvCart.Rows.Add(
                vehicle.VehicleId,
                vehicle.ProductId,
                vehicle.VIN,
                vehicle.Color,
                vehicle.PurchasePrice
            );
            CalculateTotal();

        }

     

        private void CalculateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                total += Convert.ToDecimal(row.Cells["colPrice"].Value);
            }

            lblGrandTotal.Text = total.ToString("N2");
        }

        private void SetupCartColumns()
        {
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add("colVehicleId", "Vehicle ID");
            dgvCart.Columns.Add("colProduct", "Product");
            dgvCart.Columns.Add("colVIN", "VIN");
            dgvCart.Columns.Add("colColor", "Color");
            dgvCart.Columns.Add("colPrice", "Price");

            // Remove Button Column
            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();

            btnRemove.Name = "colRemove";
            btnRemove.HeaderText = "Action";
            btnRemove.Text = "x";
          
            btnRemove.UseColumnTextForButtonValue = true;
            btnRemove.DefaultCellStyle.BackColor = Color.OrangeRed;
            btnRemove.DefaultCellStyle.ForeColor = Color.White;
            btnRemove.DefaultCellStyle.SelectionBackColor = Color.DarkRed;
            btnRemove.DefaultCellStyle.SelectionForeColor = Color.White;
            btnRemove.FlatStyle = FlatStyle.Flat;

            dgvCart.Columns.Add(btnRemove);


        }


        private void HighlightButton(FlowLayoutPanel flowLayoutPanel, Button selectButton)
        {
            // Reset all buttons
            foreach (Control control in flowLayoutPanel.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.Black;
                    btn.FlatAppearance.BorderColor = Color.LightGray;
                }
            }

            // Highlight selected button
            selectButton.BackColor = Color.DodgerBlue;
            selectButton.ForeColor = Color.White;
            selectButton.FlatAppearance.BorderColor = Color.DodgerBlue;
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            string user = clsGlobal.str;
        }
    }
}
