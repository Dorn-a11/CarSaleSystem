using CarSaleManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSaleManagementSystem
{
    public class clsGlobal
    {
        public static User LogonUser = new User();
        public static string str = "";

        SqlConnection con = new SqlConnection(
        @"Data Source=PHANDORN\SQLEXPRESS;Initial Catalog=DbCar;User Id=sa;Password=123"
    );

        public SqlConnection Connection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            return con;
        }



    }
}
