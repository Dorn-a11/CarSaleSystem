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
    public class StaffService
    {
        clsGlobal global = new clsGlobal();
        public List<Staff> GetAll()
        {
            List<Staff> staffs = new List<Staff>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staff_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Staff staff = new Staff();
                    staff.StaffId = Convert.ToInt32(dr["staff_id"]);
                    staff.FirstName = dr["first_name"].ToString();
                    staff.LastName = dr["last_name"].ToString();
                    staff.Email = dr["email"].ToString();
                    staff.Phone = dr["phone"].ToString();
                    staff.StoreId = Convert.ToInt32(dr["store_id"]);
                    if (dr["manager_id"] != DBNull.Value)
                    {
                        staff.ManagerId = Convert.ToInt32(dr["manager_id"]);
                    }
                    else
                    {
                        staff.ManagerId = null;
                    }
                    staffs.Add(staff);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return staffs;
        }
    }
}
