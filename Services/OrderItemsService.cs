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
    public class OrderItemsService
    {
        clsGlobal global = new clsGlobal();
        public List<OrderItem> GetAll()
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    OrderItem orderItem = new OrderItem();
                    orderItem.OrderId = Convert.ToInt32(dr["order_id"]);
                    orderItem.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    orderItem.Quantity = Convert.ToInt32(dr["quantity"]);
                    orderItem.ListPrice = Convert.ToDecimal(dr["list_price"]);
                    orderItem.Discount = Convert.ToDecimal(dr["discount"]);
                    orderItems.Add(orderItem);


                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return orderItems;
        }

        public void Insert(OrderItem orderItem)
        {

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Insert";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@order_id", SqlDbType.Int)
                    .Value = orderItem.OrderId;
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value =orderItem.Quantity;
                cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = orderItem.Discount;



                cmd.ExecuteNonQuery();

                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

                global.Connection().Close();

            }
        }

        public void Update(OrderItem orderItem)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Update";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItem.OrderItemId;
                cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = orderItem.OrderId;
                cmd.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = orderItem.Quantity;
                cmd.Parameters.Add("@list_price", SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = orderItem.Discount;

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

                global.Connection().Close();

            }
        }


        public void Delete(int orderItemId)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Delete";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItemId;


                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

                global.Connection().Close();

            }
        }
    }
}
