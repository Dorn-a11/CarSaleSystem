using CarSaleManagementSystem.Models;
using CarSaleManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Forms
{
    public partial class PersonForm : Form
    {

        private PersonService personService = new PersonService();

        private string selectedImagePath = null;
        private int selectedPersonId = 0;
        public PersonForm()
        {
            InitializeComponent();
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Person Image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;

                    using (var stream = new FileStream(
                        selectedImagePath, FileMode.Open, FileAccess.Read))
                    using (var tempImage = Image.FromStream(stream))
                    {
                        picPerson.Image = new Bitmap(tempImage);
                    }

                    picPerson.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter full name!");
                    txtFullName.Focus();
                    return;
                }

                string imagePath = null;

                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    imagePath = personService.SaveImage(selectedImagePath);
                }

                Person person = new Person
                {
                    FullName = txtFullName.Text.Trim(),
                    Gender = cboGender.Text,
                    DateOfBirth = dtpDateOfBirth.Value.Date,
                    ImagePath = imagePath
                };

                bool id = personService.Insert(person);

                MessageBox.Show("Person saved successfully! ID: " + id);

                //LoadPerson();
                //ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PersonForm_Load(object sender, EventArgs e)
        {
            cboGender.Items.Clear();
            cboGender.Items.Add("Male");
            cboGender.Items.Add("Female");
        }

        //private void LoadPerson()
        //{
        //    dgvPerson.DataSource = null;
        //    dgvPerson.DataSource = personService.get();

        //    dgvPerson.AutoSizeColumnsMode =
        //        DataGridViewAutoSizeColumnsMode.Fill;

        //    dgvPerson.SelectionMode =
        //        DataGridViewSelectionMode.FullRowSelect;

        //    dgvPerson.MultiSelect = false;
        //    dgvPerson.ReadOnly = true;
        //}
    }
}
