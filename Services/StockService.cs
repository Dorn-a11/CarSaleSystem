using CarSaleManagementSystem.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Services
{
    public class StockService
    {
        clsGlobal global = new clsGlobal();
        public List<Stock> GetAllStock()
        {
            List<Stock> stocks = new List<Stock>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Stock stock = new Stock();
                    stock.StockId = Convert.ToInt32(dr["stock_id"]); 
                    stock.StoreName =dr["store_name"].ToString();
                    stock.Quantity =Convert.ToInt32( dr["quantity"]); 
                    stock.ProductName =dr["product_name"].ToString();

                    stocks.Add(stock);

                }
                dr.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return stocks;
        }
        public void Insert(Stock stock)
        {


            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_Insert";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = stock.StoreId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = stock.Quantity;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = stock.ProductId; 

                cmd.ExecuteNonQuery();

                cmd.Dispose();
            }
            catch
            {
                throw;
            }
            finally
            {

                global.Connection().Close();

            }
        }

        public void Update(Stock stock)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_Update";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@stock_id", SqlDbType.Int).Value = stock.StockId;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = stock.StoreId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = stock.Quantity;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = stock.ProductId;


                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch
            {
                throw;
            }
            finally
            {

                global.Connection().Close();

            }
        }


        public void Delete(int productId)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.usp_Products_Delete";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@stock_id", SqlDbType.Int).Value = productId;


                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch
            {
                throw;
            }
            finally
            {

                global.Connection().Close();

            }
        }
    }
}
