using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem
{
    public class LoginService
    {
        clsGlobal global = new clsGlobal();

        public DataTable Login(string username, string password)
        {
            DataTable dt = new DataTable();
            SqlConnection con = null;

            try
            {
                con = global.Connection();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_User_Login";
                cmd.Connection = con;

                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

                SqlDataReader dr = cmd.ExecuteReader();

                dt.Load(dr);

                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

            return dt;
        }
    }
}
