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
    public class CategoryService
    {
        clsGlobal global = new clsGlobal();
        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Get_All_Category";
                cmd.Connection = global.Connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Category category = new Category();
                    category.CategoryId = Convert.ToInt32(dr["category_id"]);
                    category.CategoryName = dr["category_name"].ToString();
                    categories.Add(category);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }

            return categories;
        }
        public List<Category> GetCategoryByStoreBrand(int storeId,int brandId)
        {
            List<Category> categories = new List<Category>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Category_GetByStoreAndBrand";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brandId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Category category = new Category();
                    category.CategoryId = Convert.ToInt32(dr["category_id"]);
                    category.CategoryName = dr["category_name"].ToString();
                    categories.Add(category);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return categories;
        }
        public void Insert(Category category)
        {
    

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Insert_Category";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@category_name", SqlDbType.NVarChar, 100)
                    .Value = category.CategoryName;

                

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

        public void Update(Category category)
        {
    

            try
            {
           
                SqlCommand cmd = new SqlCommand();
       
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Update_Category";
                cmd.Connection   = global.Connection();
                cmd.Parameters.Add("@category_id", SqlDbType.Int)
                    .Value = category.CategoryId;

                cmd.Parameters.Add("@category_name", SqlDbType.NVarChar, 100)
                    .Value = category.CategoryName;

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


        public void Delete(int categoryId)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Delete_Category";
                cmd.Connection = global.Connection();
                cmd.Parameters.Add("@category_id", SqlDbType.Int)
                    .Value = categoryId;
 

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
