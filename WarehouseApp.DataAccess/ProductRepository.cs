using System.Collections.Generic;
using System.Data.SqlClient;
using WarehouseApp.Entities;

namespace WarehouseApp.DataAccess
{
    public class ProductRepository
    {
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT p.Id, p.CategoryId, c.Name AS CategoryName, p.Name, p.Barcode, p.Price, p.StockQuantity
                               FROM Products p
                               INNER JOIN Categories c ON p.CategoryId = c.Id";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        Id = (int)dr["Id"],
                        CategoryId = (int)dr["CategoryId"],
                        CategoryName = dr["CategoryName"].ToString(),
                        Name = dr["Name"].ToString(),
                        Barcode = dr["Barcode"].ToString(),
                        Price = (decimal)dr["Price"],
                        StockQuantity = (int)dr["StockQuantity"]
                    });
                }
            }
            return list;
        }

        public void Add(Product p)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"INSERT INTO Products (CategoryId, Name, Barcode, Price, StockQuantity) 
                               VALUES (@CategoryId, @Name, @Barcode, @Price, @StockQuantity)";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Barcode", p.Barcode);
                cmd.Parameters.AddWithValue("@Price", p.Price);
                cmd.Parameters.AddWithValue("@StockQuantity", p.StockQuantity);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStock(int productId, int quantityChange)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "UPDATE Products SET StockQuantity = StockQuantity + @Change WHERE Id = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Change", quantityChange);
                cmd.Parameters.AddWithValue("@Id", productId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}