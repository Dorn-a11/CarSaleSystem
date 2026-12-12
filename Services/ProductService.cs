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
    public class ProductService
    {
        clsGlobal global = new clsGlobal();
        public List<Product> GetByStoreBrandAndCategory(int storeId,int brandId,int categoryId)
        {
            List<Product> products = new List<Product>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_GetByStoreBrandAndCategory";
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brandId;
                cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = categoryId;
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Product product = new Product();
                    product.ProductId = Convert.ToInt32(dr["product_id"]);
                    product.ProductName = dr["product_name"].ToString(); 
                    product.ModelYear = Convert.ToInt32(dr["model_year"]);
                    product.ListPrice = Convert.ToDecimal(dr["list_price"]);

                    products.Add(product);

                }
                dr.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return products;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.GetAllProducts";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read()) 
                {
                    Product product = new Product();
                    product.ProductId = Convert.ToInt32(dr["product_id"]);
                    product.ProductName = dr["product_name"].ToString(); 
                    product.BrandName = dr["brand_name"].ToString(); 
                    product.CategoryName = dr["category_name"].ToString();
                    product.ModelYear = Convert.ToInt32(dr["model_year"]);
                    product.ListPrice = Convert.ToDecimal(dr["list_price"]);

                    products.Add(product);

                }
                dr.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return products;
        }

        public List<Product> GetProductsByBrandAndCategory(int brandId , int categoryId)
        {
            List<Product> products = new List<Product>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_GetProductByBrandAndCategory";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brandId;
                cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = categoryId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Product product = new Product();
                    product.ProductId = Convert.ToInt32(dr["product_id"]);
                    product.ProductName = dr["product_name"].ToString();
                    product.ModelYear = Convert.ToInt32(dr["model_year"]);
                    product.ListPrice = Convert.ToDecimal(dr["list_price"]);

                    products.Add(product);

                }
                dr.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return products;
        }
        public void Insert(Product product)
        {


            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Products_Insert";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@product_name", SqlDbType.NVarChar, 100).Value = product.ProductName;
                cmd.Parameters.Add("@brand_id", SqlDbType.NVarChar, 100).Value = product.BrandId;
                cmd.Parameters.Add("@category_id", SqlDbType.NVarChar, 100).Value = product.CategoryId;
                cmd.Parameters.Add("@model_year", SqlDbType.NVarChar, 100).Value = product.ModelYear;
                cmd.Parameters.Add("@list_price", SqlDbType.NVarChar, 100).Value = product.ListPrice;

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

        public void Update(Product product)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Products_Update";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = product.ProductId;

                cmd.Parameters.Add("@product_name", SqlDbType.NVarChar, 100).Value = product.ProductName;
                cmd.Parameters.Add("@brand_id", SqlDbType.NVarChar, 100).Value = product.BrandId;
                cmd.Parameters.Add("@category_id", SqlDbType.NVarChar, 100).Value = product.CategoryId;
                cmd.Parameters.Add("@model_year", SqlDbType.NVarChar, 100).Value = product.ModelYear;
                cmd.Parameters.Add("@list_price", SqlDbType.NVarChar, 100).Value = product.ListPrice;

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
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = productId;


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
