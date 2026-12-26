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
                    order.OrderStatus = dr["order_status"].ToString();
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

        public int SaveOrder(Order order,Customer customer,List<OrderItem> items)
        {
            SqlConnection con = global.Connection();
            SqlTransaction tran = null;
            try
            {
                tran = con.BeginTransaction();
                if(items==null || items.Count == 0)
                {
                    throw new Exception("Card is empty;");
                }
                // 2. Insert New Customer
                if (customer != null)
                {
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sales.Customer_Insert";
                    cmd.Connection = con;
                    cmd.Transaction = tran;

                    cmd.Parameters.Add("@first_name",SqlDbType.NVarChar, 50).Value =customer.FirstName;
                    cmd.Parameters.Add("@last_name",SqlDbType.NVarChar, 50).Value =customer.LastName;
                    cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = customer.Phone;
                    cmd.Parameters.Add("@email",SqlDbType.VarChar, 100).Value = customer.Email;
                    cmd.Parameters.Add("@city", SqlDbType.NVarChar, 100).Value = customer.City;
                    order.CustomerId =Convert.ToInt32(cmd.ExecuteScalar());
                    cmd.Dispose();
                }




                // 3. Insert Order
                SqlCommand cmdOrder = new SqlCommand();

                cmdOrder.CommandType = CommandType.StoredProcedure;
                cmdOrder.CommandText = "sales.Order_Insert";
                cmdOrder.Connection = con;
                cmdOrder.Transaction = tran;

                cmdOrder.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;

                cmdOrder.Parameters.Add("@order_status", SqlDbType.VarChar,20).Value =order.OrderStatus;

                cmdOrder.Parameters.Add("@order_date",SqlDbType.Date).Value = order.OrderDate;

                cmdOrder.Parameters.Add("@store_id",SqlDbType.Int).Value = order.StoreId;

                cmdOrder.Parameters.Add("@staff_id",SqlDbType.Int).Value = order.StaffId;

                int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                cmdOrder.Dispose();




                // 4. Insert Order Items
                int orderItemId = 0;

                foreach (OrderItem item in items)
                {
                    orderItemId++;

                    SqlCommand cmdItem = new SqlCommand();

                    cmdItem.CommandType = CommandType.StoredProcedure;
                    cmdItem.CommandText = "sales.OrderItem_Insert";
                    cmdItem.Connection = con;
                    cmdItem.Transaction = tran;

                    cmdItem.Parameters.Add("@order_id",SqlDbType.Int).Value = orderId;

                    cmdItem.Parameters.Add("@order_item_id",SqlDbType.Int).Value = orderItemId;

                    cmdItem.Parameters.Add("@vehicle_id",
                        SqlDbType.Int).Value =
                        item.VehicleId.HasValue
                        ? (object)item.VehicleId.Value
                        : DBNull.Value;

                    cmdItem.Parameters.Add("@quantity",SqlDbType.Int).Value = item.Quantity;

                    SqlParameter price = cmdItem.Parameters.Add("@list_price", SqlDbType.Decimal);

                    price.Precision = 12;
                    price.Scale = 2;
                    price.Value = item.ListPrice;

                    SqlParameter discount = cmdItem.Parameters.Add("@discount", SqlDbType.Decimal);

                    discount.Precision = 12;
                    discount.Scale = 2;
                    discount.Value = item.Discount;

                    cmdItem.ExecuteNonQuery();

                    cmdItem.Dispose();
                    /////////////////////



                    // 5. Update Vehicle Status
                    if (item.VehicleId > 0)
                    {
                        // 5.1 Update Vehicle Status to Sold
                        SqlCommand cmdVehicle = new SqlCommand();

                        cmdVehicle.CommandType = CommandType.Text;

                        cmdVehicle.CommandText = @"
                                                UPDATE production.vehicles
                                                SET vehicle_status = 'Sold'
                                                WHERE vehicle_id = @vehicle_id
                                                AND store_id = @store_id
                                                AND vehicle_status = 'Available'";

                        cmdVehicle.Connection = con;
                        cmdVehicle.Transaction = tran;

                        cmdVehicle.Parameters.Add("@vehicle_id",
                            SqlDbType.Int).Value = item.VehicleId;

                        cmdVehicle.Parameters.Add("@store_id",
                            SqlDbType.Int).Value = order.StoreId;

                        int affected = cmdVehicle.ExecuteNonQuery();

                        cmdVehicle.Dispose();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "Vehicle is not available: " + item.VehicleId);
                        }

                        // 5.2 Update Stock Quantity
                        SqlCommand cmdStock = new SqlCommand();

                        cmdStock.CommandType = CommandType.Text;

                        cmdStock.CommandText = @"
                                            UPDATE s
                                            SET s.quantity = s.quantity - @quantity
                                            FROM production.stocks s
                                            INNER JOIN production.vehicles v
                                                ON s.product_id = v.product_id
                                            WHERE v.vehicle_id = @vehicle_id
                                            AND s.store_id = @store_id
                                            AND s.quantity >= @quantity";

                        cmdStock.Connection = con;
                        cmdStock.Transaction = tran;

                        cmdStock.Parameters.Add("@vehicle_id",
                            SqlDbType.Int).Value = item.VehicleId;

                        cmdStock.Parameters.Add("@store_id",
                            SqlDbType.Int).Value = order.StoreId;

                        cmdStock.Parameters.Add("@quantity",
                            SqlDbType.Int).Value = item.Quantity;

                        int stockAffected = cmdStock.ExecuteNonQuery();

                        cmdStock.Dispose();

                        if (stockAffected != 1)
                        {
                            throw new Exception(
                                "Stock is insufficient or stock record not found. Vehicle ID: "
                                + item.VehicleId);
                        }
                    }
                    //////////////

                    // 5. Update Vehicle Status
                    if (item.VehicleId.HasValue)
                    {
                        // 5.1 Update Vehicle Status to Sold
                        SqlCommand cmdVehicle = new SqlCommand();

                        cmdVehicle.CommandType = CommandType.Text;

                        cmdVehicle.CommandText = @"
                                                UPDATE production.vehicles
                                                SET vehicle_status = 'Sold'
                                                WHERE vehicle_id = @vehicle_id
                                                AND store_id = @store_id
                                                AND vehicle_status = 'Available'";

                        cmdVehicle.Connection = con;
                        cmdVehicle.Transaction = tran;

                        cmdVehicle.Parameters.Add("@vehicle_id",
                            SqlDbType.Int).Value = item.VehicleId.Value;

                        cmdVehicle.Parameters.Add("@store_id",
                            SqlDbType.Int).Value = order.StoreId;

                        int affected = cmdVehicle.ExecuteNonQuery();

                        cmdVehicle.Dispose();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "Vehicle is not available: " + item.VehicleId);
                        }

                        // 5.2 Update Stock Quantity
                        SqlCommand cmdStock = new SqlCommand();

                        cmdStock.CommandType = CommandType.Text;

                        cmdStock.CommandText = @"
                                            UPDATE s
                                            SET s.quantity = s.quantity - @quantity
                                            FROM production.stocks s
                                            INNER JOIN production.vehicles v
                                                ON s.product_id = v.product_id
                                            WHERE v.vehicle_id = @vehicle_id
                                            AND s.store_id = @store_id
                                            AND s.quantity >= @quantity";

                        cmdStock.Connection = con;
                        cmdStock.Transaction = tran;

                        cmdStock.Parameters.Add("@vehicle_id",
                            SqlDbType.Int).Value = item.VehicleId.Value;

                        cmdStock.Parameters.Add("@store_id",
                            SqlDbType.Int).Value = order.StoreId;

                        cmdStock.Parameters.Add("@quantity",
                            SqlDbType.Int).Value = item.Quantity;

                        int stockAffected = cmdStock.ExecuteNonQuery();

                        cmdStock.Dispose();

                        if (stockAffected != 1)
                        {
                            throw new Exception(
                                "Stock is insufficient or stock record not found. Vehicle ID: "
                                + item.VehicleId);
                        }
                    }

                }
                // 6. Commit
                tran.Commit();

                return orderId;

            }
            catch (Exception ex)
            {
                if (tran != null)
                {
                    try
                    {
                        tran.Rollback();
                    }
                    catch { }
                }

                throw;

            }
            finally
            {

                if (tran != null)
                    tran.Dispose();

                if (con != null)
                {
                    con.Close();
                    con.Dispose();
                }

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
