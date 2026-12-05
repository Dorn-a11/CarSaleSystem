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
    public partial class CategoryForm : Form
    {
        CategoryService categoryService = new CategoryService();
        int categoryId = 0;
        public CategoryForm()
        {
            InitializeComponent();
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            LoadCategory();
        }
        private void LoadCategory()
        {
            dgvCategory.DataSource = categoryService.GetAll();

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();
           

            if (categoryName == "")
            {
                MessageBox.Show("Please enter category name!");
                return;
            }

            try
            {
                Category category = new Category();

                category.CategoryName = categoryName;

                categoryService.Insert(category);

                MessageBox.Show("Insert Category Successfully!");

                txtCategoryName.Clear();

                LoadCategory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];

                categoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);

                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (categoryId == 0)
            {
                MessageBox.Show("Please select category!");
                return;
            }

            string categoryName = txtCategoryName.Text.Trim();

            if (categoryName == "")
            {
                MessageBox.Show("Please enter category name!");
                return;
            }

            try
            {
                Category category = new Category();

                category.CategoryId = categoryId;
                category.CategoryName = categoryName;

                categoryService.Update(category);

                MessageBox.Show("Update Category Successfully!");

                categoryId = 0;
                txtCategoryName.Clear();

                LoadCategory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (categoryId == 0)
            {
                MessageBox.Show("Please select category!");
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
                    categoryService.Delete(categoryId);

                    MessageBox.Show("Delete Category Successfully!");

                    categoryId = 0;
                    txtCategoryName.Clear();

                    LoadCategory();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
