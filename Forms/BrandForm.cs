using CarSaleManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Forms
{
    public partial class BrandForm : Form
    {
        BrandService brandService = new BrandService();
        int brandId = 0;
        public BrandForm()
        {
            InitializeComponent();
        }

        private void BrandForm_Load(object sender, EventArgs e)
        {
            LoadBrand();
        }

        private void LoadBrand()
        {
            DataTable dt = brandService.GetAll();

            dgvBrand.DataSource = dt;
            dgvBrand.ClearSelection();
            dgvBrand.CurrentCell = null;
        }

        private void EnableControl()
        {
            txtBrandName.Enabled = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtBrandName.Text.Trim();
                if (name == ""){
                    MessageBox.Show("Please input name.");
                    txtBrandName.Focus();
                    return;
                }

                brandService.InsertBrand(name);
                MessageBox.Show("Insert Brand Success.");
                txtBrandName.Clear();
                LoadBrand();



            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvBrand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBrand.Rows[e.RowIndex];
                brandId = Convert.ToInt32(row.Cells["brand_id"].Value);
                txtBrandName.Text = row.Cells["brand_name"].Value.ToString();

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (brandId == 0)
            {
                MessageBox.Show("Please select a brand!");
                return;
            }

            string brandName = txtBrandName.Text.Trim();

            if (brandName == "")
            {
                MessageBox.Show("Please enter brand name!");
                return;
            }

            try
            {
                brandService.UpdateBrand(brandId, brandName);

                MessageBox.Show("Update Successfully!");

                txtBrandName.Clear();
                brandId = 0;

                LoadBrand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (brandId == 0)
            {
                MessageBox.Show("Please select a brand!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this brand?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    brandService.DeleteBrand(brandId);

                    MessageBox.Show("Delete Successfully!");

                    brandId = 0;
                    txtBrandName.Clear();

                    LoadBrand();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
