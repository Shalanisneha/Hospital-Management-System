using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mysqlx.Sql;

namespace C_project
{
    internal class DatabaseConnection
    {
        private MySqlConnection connection;
        public DatabaseConnection()
        {
            string connectionstring = "Server=DESKTOP-JG9M3A8\\SQLEXPRES;Database=C#project;Uid=root;Pwd=1234";
                connection = new MySqlConnection(connectionString);
        }
    }
}
