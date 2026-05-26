using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DeliveryManager.Models;

namespace DeliveryManager.Data
{
    public class DBManager
    {
        private const string CONNECTION_STRING =
             @"Data Source=(LocalDB)\MSSQLLocalDB;" +
             @"AttachDbFilename=|DataDirectory|\CurieratDB.mdf;" +
             @"Integrated Security = True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(CONNECTION_STRING);
        }
    }
}
