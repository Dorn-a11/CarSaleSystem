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
    public class StoreService
    {
        clsGlobal global = new clsGlobal();

        public List<Store> GetAll()
        {
            List<Store> stores = new List<Store>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Store_GetAll";
                cmd.Connection = global.Connection();

                cmd.Connection.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Store store = new Store();

                    store.StoreId = dr["store_id"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(dr["store_id"]);

                    store.StoreName = dr["store_name"] == DBNull.Value
                        ? ""
                        : dr["store_name"].ToString();

                    store.Phone = dr["phone"] == DBNull.Value
                        ? ""
                        : dr["phone"].ToString();

                    store.City = dr["city"] == DBNull.Value
                        ? ""
                        : dr["city"].ToString();

                    stores.Add(store);
                }

                dr.Close();
                cmd.Connection.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return stores;
        }

        public bool Insert(Store store)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Store_Insert";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_name",SqlDbType.VarChar,50).Value = store.StoreName;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = store.Phone;
                cmd.Parameters.Add("@city", SqlDbType.VarChar, 50).Value = store.City;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                result = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;

        }


        public bool Update(Store store)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Store_Update";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = store.StoreId;
                cmd.Parameters.Add("@store_name", SqlDbType.VarChar, 50).Value = store.StoreName;
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = store.Phone;
                cmd.Parameters.Add("@city", SqlDbType.VarChar, 50).Value = store.City;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                result = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;

        }


        public bool Delete(int storeId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Store_Delete";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId; 
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                result = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;

        }
    }
}
