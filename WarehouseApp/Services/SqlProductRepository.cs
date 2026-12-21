using System;
using System.Data;
using System.Data.SqlClient;
using WarehouseApp.Models;
namespace WarehouseApp.Services
{
    public class SqlProductRepository : IProductRepository
    {
        private readonly string _connectionString;
        public SqlProductRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("Не задана строка подключения.", nameof(connectionString));
            _connectionString = connectionString;
        }
        public int Add(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            const string sql = "INSERT INTO Products(Name, Category, Price, Quantity) OUTPUT INSERTED.Id VALUES(@name,@category,@price,@quantity)";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = product.Name;
                cmd.Parameters.Add("@category", SqlDbType.NVarChar, 50).Value = product.Category;
                cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = product.Price;
                cmd.Parameters["@price"].Precision = 10; cmd.Parameters["@price"].Scale = 2;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = product.Quantity;
                con.Open(); return (int)cmd.ExecuteScalar();
            }
        }
        public Product GetById(int id)
        {
            const string sql = "SELECT Id, Name, Category, Price, Quantity FROM Products WHERE Id=@id";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new Product { Id=r.GetInt32(0), Name=r.GetString(1), Category=r.GetString(2), Price=r.GetDecimal(3), Quantity=r.GetInt32(4) };
                }
            }
        }
        public void UpdateQuantity(int id, int newQuantity)
        {
            const string sql = "UPDATE Products SET Quantity=@quantity WHERE Id=@id";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = newQuantity;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; con.Open();
                if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Товар не найден.");
            }
        }
        public System.Collections.Generic.List<Product> GetAll()
        {
            const string sql = "SELECT Id, Name, Category, Price, Quantity FROM Products ORDER BY Id";
            var items = new System.Collections.Generic.List<Product>();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) items.Add(new Product { Id=r.GetInt32(0), Name=r.GetString(1), Category=r.GetString(2), Price=r.GetDecimal(3), Quantity=r.GetInt32(4) });
            }
            return items;
        }

        public int Count()
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", con))
            { con.Open(); return (int)cmd.ExecuteScalar(); }
        }
    }
}
