using CarSaleManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarSaleManagementSystem.Services
{
    public class PersonService
    {
        clsGlobal global = new clsGlobal();
        private readonly string imageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Persons");
        public PersonService()
        {
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }
        }

        public string SaveImage(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath))
            {
                return null;
            }
            string extension = Path.GetExtension(sourcePath);
            string fileName = Guid.NewGuid().ToString("N") + extension;
            string destinationPath = Path.Combine(imageFolder, fileName);
            File.Copy(sourcePath, destinationPath, true);
            return Path.Combine("Images", "Persons", fileName);
        }

        public string GetImagePath(string imagePath)
        {
            if(string.IsNullOrEmpty(imagePath))
            {
                return null;
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,imagePath);
        }

        public bool Insert(Person person)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.Person_Insert";
                cmd.Connection = global.Connection();

                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = person.FullName;
                cmd.Parameters.Add("@Gender", SqlDbType.NVarChar).Value = person.Gender;
                cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = person.DateOfBirth;
                cmd.Parameters.Add("@ImagePath", SqlDbType.NVarChar).Value = person.ImagePath;

                cmd.ExecuteScalar();
                result = true;
 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Success");
            }
        




            return result;
        }


        //// Update
        //public bool Update(Person person)
        //{
        //    using (SqlConnection con = clsGlobal.Connection())
        //    using (SqlCommand cmd = new SqlCommand("dbo.Person_Update", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.AddWithValue("@PersonId", person.PersonId);
        //        cmd.Parameters.AddWithValue("@FullName", person.FullName);
        //        cmd.Parameters.AddWithValue("@Gender",
        //            (object)person.Gender ?? DBNull.Value);
        //        cmd.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);
        //        cmd.Parameters.AddWithValue("@ImagePath",
        //            (object)person.ImagePath ?? DBNull.Value);

        //        con.Open();

        //        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        //    }
        //}

        //// Delete
        //public bool Delete(int personId)
        //{
        //    using (SqlConnection con = clsGlobal.Connection())
        //    using (SqlCommand cmd = new SqlCommand("dbo.Person_Delete", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@PersonId", personId);

        //        con.Open();

        //        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        //    }
        //}

        //// Get All
        //public List<Person> GetAll()
        //{
        //    List<Person> list = new List<Person>();

        //    using (SqlConnection con = clsGlobal.Connection())
        //    using (SqlCommand cmd = new SqlCommand("dbo.Person_GetAll", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        con.Open();

        //        using (SqlDataReader dr = cmd.ExecuteReader())
        //        {
        //            while (dr.Read())
        //            {
        //                list.Add(new Person
        //                {
        //                    PersonId = Convert.ToInt32(dr["PersonId"]),
        //                    FullName = dr["FullName"].ToString(),
        //                    Gender = dr["Gender"] == DBNull.Value
        //                        ? null : dr["Gender"].ToString(),
        //                    DateOfBirth = dr["DateOfBirth"] == DBNull.Value
        //                        ? DateTime.MinValue
        //                        : Convert.ToDateTime(dr["DateOfBirth"]),
        //                    ImagePath = dr["ImagePath"] == DBNull.Value
        //                        ? null : dr["ImagePath"].ToString(),
        //                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
        //                });
        //            }
        //        }
        //    }

        //    return list;
        //}

        //// Get By ID
        //public Person GetById(int personId)
        //{
        //    using (SqlConnection con = clsGlobal.Connection())
        //    using (SqlCommand cmd = new SqlCommand("dbo.Person_GetById", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@PersonId", personId);

        //        con.Open();

        //        using (SqlDataReader dr = cmd.ExecuteReader())
        //        {
        //            if (dr.Read())
        //            {
        //                return new Person
        //                {
        //                    PersonId = Convert.ToInt32(dr["PersonId"]),
        //                    FullName = dr["FullName"].ToString(),
        //                    Gender = dr["Gender"] == DBNull.Value
        //                        ? null : dr["Gender"].ToString(),
        //                    DateOfBirth = dr["DateOfBirth"] == DBNull.Value
        //                        ? DateTime.MinValue
        //                        : Convert.ToDateTime(dr["DateOfBirth"]),
        //                    ImagePath = dr["ImagePath"] == DBNull.Value
        //                        ? null : dr["ImagePath"].ToString(),
        //                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"])
        //                };
        //            }
        //        }
        //    }

        //    return null;
        //}
    }
}
