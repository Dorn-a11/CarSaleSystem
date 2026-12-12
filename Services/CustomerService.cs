using CarSaleManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Services
{
    public class CustomerService
    {
        clsGlobal global = new clsGlobal();
        public List<Customer> GetAll()
        {
            List<Customer> customers = new List<Customer>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customer_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Customer customer = new Customer();
                    customer.CustomerId = Convert.ToInt32(dr["customer_id"]);
                    customer.FirstName = dr["first_name"].ToString();
                    customer.LastName = dr["last_name"].ToString();
                    customer.Phone = dr["phone"].ToString();
                    customer.Email = dr["email"].ToString();
                    customer.City = dr["city"].ToString();
                    customers.Add(customer);
                    
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return customers;
        }
    }
}
