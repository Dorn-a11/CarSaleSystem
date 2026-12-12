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
    public class OrderService
    {
        clsGlobal global = new clsGlobal();
        public List<Order> GetAll()
        {
            List<Order> orders = new List<Order>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Order order = new Order();
                    order.CustomerId = Convert.ToInt32(dr["customer_id"]);
                    order.OrderStatus =Convert.ToBoolean( dr["order_status"]);
                    order.OrderDate =Convert.ToDateTime( dr["order_date"]);
                    order.StaffId = Convert.ToInt32(dr["staff_id"]);
                    order.StoreId = Convert.ToInt32(dr["store_id"]);
                    orders.Add(order);

                     
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return orders;
        }

        public void Insert(Order order)
        {

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Insert";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@customer_id", SqlDbType.NVarChar, 100)
                    .Value = order.CustomerId;
                cmd.Parameters.Add("@order_status",SqlDbType.Bit).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date",SqlDbType.DateTime).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id",SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id",SqlDbType.Int).Value=order.StoreId;



                cmd.ExecuteNonQuery();

                cmd.Dispose();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

                global.Connection().Close();

            }
        }

        public void Update(Order order)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Update";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@order_id", SqlDbType.NVarChar, 100)
                    .Value = order.OrderId;
                cmd.Parameters.Add("@customer_id", SqlDbType.NVarChar, 100)
                    .Value = order.CustomerId;
                cmd.Parameters.Add("@order_status", SqlDbType.Bit).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date", SqlDbType.DateTime).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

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


        public void Delete(int orderId)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Delete";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@order_id", SqlDbType.NVarChar, 100)
                    .Value = orderId;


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
