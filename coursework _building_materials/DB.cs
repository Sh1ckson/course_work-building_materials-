using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace coursework__building_materials
{
    //MAMP использование приложения для создания бд и локального сервера(вся инф-ция в приложении)
    class DB
    {
        MySqlConnection connection = new MySqlConnection("server=localhost;port=3306;username=root;password=root;database=buildingMaterials");
        //функция подключится к базе данных
        public void openConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
                connection.Open();
        }
        //функция отключиться от базы данных
        public void closeConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        //функция возвращает соединение с базой данных
        public MySqlConnection getConnection()
        {
            return connection;
        }
    }
}
