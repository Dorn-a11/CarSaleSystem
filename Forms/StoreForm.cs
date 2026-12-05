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
    public partial class StoreForm : Form
    {
        StoreService storeService = new StoreService();
        int storeId = 0;
        public StoreForm()
        {
            InitializeComponent();
        }

        private void StoreForm_Load(object sender, EventArgs e)
        {
            LoadStore();
        }

        private void LoadStore()
        {
            dgvStore.DataSource = storeService.GetAll();
        }


        private void ClearControl()
        {
            txtStoreName.Clear();
            txtPhone.Clear();
            txtCity.Clear();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string store_name = txtStoreName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string city = txtCity.Text.Trim();
            if(store_name =="")
            {
                MessageBox.Show("Please input Store Name");
                return;
            }

            try
            {
                Store store = new Store();
                store.StoreName = store_name;
                store.Phone = phone;
                store.City = city;
                storeService.Insert(store);
                MessageBox.Show("Insert Success.");
                ClearControl();
                LoadStore();


            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvStore_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStore.Rows[e.RowIndex];
                storeId = Convert.ToInt32(row.Cells["StoreId"].Value);
                txtStoreName.Text = row.Cells["StoreName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(storeId == 0)
            {
                MessageBox.Show("Please select store");
                return;
            }
            string store_name = txtStoreName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string city = txtCity.Text.Trim();
            if(store_name == "" || phone == "" || city == "")
            {
                MessageBox.Show("Please input");
                return;
            }
            Store store = new Store();
            store.StoreName = store_name;
            store.Phone = phone;
            store.City = city;
            storeService.Update(store);
            MessageBox.Show("Update Success.");
            storeId = 0;
            ClearControl();
            LoadStore();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(storeId == 0)
            {
                MessageBox.Show("Please select store");
                return;
            }

            DialogResult result = MessageBox.Show(
               "Are you sure you want to delete this category?",
               "Confirm Delete",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );

            if (result == DialogResult.Yes)
            {
                try
                {
                    storeService.Delete(storeId);

                    MessageBox.Show("Delete store Successfully!");
                     
                    storeId = 0;
                    ClearControl();
                    LoadStore();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
