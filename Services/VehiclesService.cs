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
    public class VehiclesService
    {
        clsGlobal global = new clsGlobal();
        public List<Vehicle> GetByStoreAndProduct(int storeId,int productId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_GetByStoreAndProduct";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = productId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Vehicle vehicle = new Vehicle();
                    vehicle.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    vehicle.ProductName = dr["product_name"].ToString();
                    vehicle.VIN = dr["vin"].ToString();
                    vehicle.EngineNumber = dr["engine_number"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice =Convert.ToInt32( dr["purchase_price"]);
                    vehicle.VehicleStatus = dr["vehicle_status"].ToString();

                    vehicles.Add(vehicle);


                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vehicles;
        }
        public List<Vehicle> GetAll()
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_GetAll";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Vehicle vehicle = new Vehicle();
                    vehicle.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    vehicle.ProductId = Convert.ToInt32(dr["product_id"]);
                    vehicle.SupplierId = Convert.ToInt32(dr["supplier_id"]);
                    vehicle.StoreId = Convert.ToInt32(dr["store_id"]);
                    vehicle.VIN =dr["vehicle_id"].ToString();
                    vehicle.EngineNumber = dr["vehicle_id"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice =Convert.ToDecimal( dr["vehicle_id"]);
                    vehicle.VehicleStatus = dr["vehicle_status"].ToString();

                    vehicles.Add(vehicle);


                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vehicles;
        }

        public List<Vehicle> GetByProduct(int productId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicles_GetByProduct";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@product_id",SqlDbType.Int).Value = productId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Vehicle vehicle = new Vehicle();
                    vehicle.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    vehicle.ProductId = Convert.ToInt32(dr["product_id"]);
                    vehicle.SupplierId = Convert.ToInt32(dr["supplier_id"]);
                    vehicle.StoreId = Convert.ToInt32(dr["store_id"]);
                    vehicle.VIN = dr["vehicle_id"].ToString();
                    vehicle.EngineNumber = dr["vehicle_id"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice = Convert.ToDecimal(dr["vehicle_id"]);
                    vehicle.VehicleStatus = dr["vehicle_status"].ToString();

                    vehicles.Add(vehicle);


                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return vehicles;
        }
    }
}
