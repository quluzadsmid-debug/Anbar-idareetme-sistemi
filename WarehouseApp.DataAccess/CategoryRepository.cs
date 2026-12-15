using System.Collections.Generic;
using System.Data.SqlClient;
using WarehouseApp.Entities;

namespace WarehouseApp.DataAccess
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT Id, Name FROM Categories", conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new Category { Id = (int)dr["Id"], Name = dr["Name"].ToString() });
            }
            return list;
        }

        public void Add(string name)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("INSERT INTO Categories (Name) VALUES (@Name)", conn);
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}