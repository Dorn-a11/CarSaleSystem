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
        CustomerService customerService = new CustomerService();
        StaffService staffService = new StaffService();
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
            LoadCustomer();
  LoadStaff();
            flpBrand.Controls.Clear();
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();


            //SetupCartColumns();
            dgvCart.ClearSelection();
        }
     
        private void LoadCustomer()
        {
            cboSelectCustomer.DataSource = customerService.GetAll();
            cboSelectCustomer.DisplayMember = "FirstName";
            cboSelectCustomer.ValueMember = "CustomerId";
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
        private void LoadStaff()
        {
            cboStaff.DataSource =staffService.GetAll();
            cboStaff.DisplayMember = "FirstName";
            cboStaff.ValueMember = "StaffId";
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
                vehicle.ProductName,
                vehicle.VIN,
                vehicle.Color,
                vehicle.PurchasePrice
            );

            dgvCart.ClearSelection();
            CalculateGrandTotal();

        }

        private void CalculateGrandTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.IsNewRow) continue;

                total += Convert.ToDecimal(row.Cells["colPrice"].Value);
            }

            lblGrandTotal.Text = total.ToString("N2");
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
            try
            {
                // 1. ពិនិត្យ Store
                if (cboStore.SelectedValue == null)
                {
                    MessageBox.Show("Please select Store!");
                    return;
                }

                // 2. បង្កើត Order Model
                Order order = new Order();

                order.StoreId = Convert.ToInt32(cboStore.SelectedValue);
                order.StaffId =Convert.ToInt32( cboStaff.SelectedValue); // ប្ដូរទៅជា Staff ID របស់អ្នក Login
                order.OrderStatus = "Pending";
                order.OrderDate = DateTime.Now;

                // 3. បង្កើត Customer Model
                Customer customer = null;

                // ឧទាហរណ៍៖ ប្រសិនបើជ្រើសរើស New Customer
                if (rdoNew.Checked)
                {
                    customer = new Customer();

                    customer.FirstName = txtFirstName.Text.Trim();
                    customer.LastName = txtLastName.Text.Trim();
                    customer.Phone = txtPhone.Text.Trim();
                    customer.Email = txtEmail.Text.Trim();
                    customer.City = txtCity.Text.Trim();

                    if (string.IsNullOrWhiteSpace(customer.FirstName) ||
                        string.IsNullOrWhiteSpace(customer.LastName))
                    {
                        MessageBox.Show("Please enter customer name!");
                        return;
                    }
                }
                else
                {
                    // Existing Customer
                    if (cboSelectCustomer.SelectedValue == null)
                    {
                        MessageBox.Show("Please select Customer!");
                        return;
                    }

                    order.CustomerId = Convert.ToInt32(cboSelectCustomer.SelectedValue);
                }

                // 4. បង្កើត List OrderItem
                List<OrderItem> items = new List<OrderItem>();

                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    OrderItem item = new OrderItem();

                    item.VehicleId = Convert.ToInt32(
                        row.Cells["colVehicleId"].Value
                    );

                    item.Quantity = 1;

                    item.ListPrice = Convert.ToDecimal(
                        row.Cells["colPrice"].Value
                    );

                    item.Discount = 0;

                    items.Add(item);
                }

                // 5. Save Order
                OrderService service = new OrderService();

                int orderId = service.SaveOrder(order, customer, items);

                MessageBox.Show(
                    "Save Order Successfully!\nOrder ID: " + orderId,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 6. Clear Cart
                dgvCart.Rows.Clear();
                lblGrandTotal.Text = "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(dgvCart.SelectedRows.Count ==0)
            {
                MessageBox.Show("Please select row");
            }

            dgvCart.Rows.RemoveAt(dgvCart.SelectedRows[0].Index);
            dgvCart.ClearSelection();
            CalculateGrandTotal();

        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if(dgvCart.Rows.Count ==  0)
            {
                MessageBox.Show("Card is empty.");
            }
            dgvCart.Rows.Clear();
        }
    }
}
