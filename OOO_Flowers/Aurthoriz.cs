using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace OOO_Flowers
{
    public partial class Aurthoriz : Form
    {
        // Добавление объекта класса DataBase:
        DataBase database = new DataBase();

        public Aurthoriz()
        {
            InitializeComponent();
        }

        private void btnAuthoriz_Click(object sender, EventArgs e)
        {
            // Создание переменных для работы с текстовыми полями:
            var loginUser = txtLogin.Text;
            var passwordUser = txtPassword.Text;

            // Создание объектов класса SqlDataAdapter() и DataTable():
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            // Создание SQL-запроса:
            string queryString = $"SELECT UserLogin, UserPassword, UserRole FROM [User$] " +
                                 $"WHERE UserLogin = '{loginUser}' AND UserPassword = '{passwordUser}'";

            // Передача новому объекту command строки запроса и подключения из класса DataBase:
            SqlCommand command = new SqlCommand(queryString, database.getConnection());

            // Вызов команды выбора command адаптером.
            // Загрузка данных в объект DataTable с помощью метода Fill(table)
            adapter.SelectCommand = command;
            adapter.Fill(table);

            // Организация обратной связи с пользователем:
            if (table.Rows.Count == 1)
            {
                MessageBox.Show("Вы успешно вошли!", "Успешно!", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                EditProduct editProduct = new EditProduct();
                editProduct.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Такого аккаунта не существует!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Переход на форму просмотра товаров:
        private void button2_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
            this.Hide();
        }
    }
}
