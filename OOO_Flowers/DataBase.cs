using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace OOO_Flowers
{
    class DataBase
    {
        // Подключение к базе данных Flowers:
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-MJOG9N8;Initial Catalog=Flowers;Integrated Security=True;Encrypt=False");

        // Метод открытия связи с базой данных:
        public void openConnection()
        {
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
        }

        // Метод закрытия связи с базой данных:
        public void closeConnection()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
        }

        // Метод возвращения строки подключения:
        public SqlConnection getConnection()
        {
            return con;
        }
    }
}
