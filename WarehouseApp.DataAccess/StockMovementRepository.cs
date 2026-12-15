using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WarehouseApp.Entities;

namespace WarehouseApp.DataAccess
{
    public class StockMovementRepository
    {
        public List<StockMovement> GetAll()
        {
            var list = new List<StockMovement>();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT sm.Id, sm.ProductId, p.Name AS ProductName, sm.MovementType, sm.Quantity, sm.MovementDate, sm.Note
                               FROM StockMovements sm
                               INNER JOIN Products p ON sm.ProductId = p.Id
                               ORDER BY sm.MovementDate DESC";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new StockMovement
                    {
                        Id = (int)dr["Id"],
                        ProductId = (int)dr["ProductId"],
                        ProductName = dr["ProductName"].ToString(),
                        MovementType = dr["MovementType"].ToString(),
                        Quantity = (int)dr["Quantity"],
                        MovementDate = (DateTime)dr["MovementDate"],
                        Note = dr["Note"].ToString()
                    });
                }
            }
            return list;
        }

        public void Add(StockMovement sm)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"INSERT INTO StockMovements (ProductId, MovementType, Quantity, MovementDate, Note)
                               VALUES (@ProductId, @MovementType, @Quantity, @MovementDate, @Note)";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ProductId", sm.ProductId);
                cmd.Parameters.AddWithValue("@MovementType", sm.MovementType);
                cmd.Parameters.AddWithValue("@Quantity", sm.Quantity);
                cmd.Parameters.AddWithValue("@MovementDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@Note", sm.Note ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}