using CarSaleManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Services
{
    public class BrandService
    {
        clsGlobal global = new clsGlobal();
        public DataTable GetByStore(int storeId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Brand_GetByStore";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                SqlDataReader dr = cmd.ExecuteReader();
                dt.Load(dr);
                dr.Close();
                dr.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                global.Connection().Close();
            }

            return dt;
        }
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Get_All_Brand";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                dt.Load(dr);
                dr.Close();
                dr.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                global.Connection().Close();
            }

            return dt;
        }

        public void InsertBrand(string name)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType= CommandType.StoredProcedure;
                cmd.CommandText = "production.InsertBrand";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@brand_name",SqlDbType.NVarChar,500).Value = name;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                global.Connection().Close();
            }

        }

        public void UpdateBrand(int id, string name)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.UpdateBrand";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@brand_name", SqlDbType.NVarChar, 50).Value = name;
                cmd.ExecuteNonQuery();
                cmd.Dispose();

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (global.Connection()!=null && global.Connection().State ==ConnectionState.Open)
                {
                    global.Connection().Close();
                }
            }
        }

        public void DeleteBrand(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.DeleteBrand";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = id; 
                cmd.ExecuteNonQuery();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (global.Connection() != null && global.Connection().State == ConnectionState.Open)
                {
                    global.Connection().Close();
                }
            }
        }

    }
}
