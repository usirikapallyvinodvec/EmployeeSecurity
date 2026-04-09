using Npgsql;
using System.Data;

namespace EmployeeSecurity.Models
{
    public class DapperContext
    {
        private readonly IConfiguration _conn;
        public DapperContext(IConfiguration conn)
        {
            _conn = conn;
        }

        public IDbConnection Getconn()
        {
            return new NpgsqlConnection(_conn.GetConnectionString("DefaultConnection"));
        }

    }
}
