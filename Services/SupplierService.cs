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
    public class SupplierService
    {
        clsGlobal global = new clsGlobal();
        public List<Supplier> GetAll()
        {
            List<Supplier> suppliers = new List<Supplier>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Supplier_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Supplier supplier = new Supplier();
                    supplier.SupplierId = Convert.ToInt32(dr["supplier_id"]);
                    supplier.SupplierName = dr["supplier_name"].ToString();
                    supplier.Phone = dr["phone"].ToString();
                    supplier.Email = dr["email"].ToString();
                    supplier.City = dr["city"].ToString();

                    suppliers.Add(supplier);
                     
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return suppliers;
        }
    }
}
