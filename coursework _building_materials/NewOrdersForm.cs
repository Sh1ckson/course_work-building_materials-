using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace coursework__building_materials
{
    public partial class NewOrdersForm : Form
    {
        DB db = new DB();
        public NewOrdersForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.openConnection();
            var username = usernameTB.Text;
            var materials = recordMaterialsTB.Text;
            var adres = adresTB.Text;

            try
            {
                var addQuary = $"insert into `orders` (username, materials, adres) values ('{username}','{materials}','{adres}')";

                var command = new MySqlCommand(addQuary, db.getConnection());
                command.ExecuteNonQuery();
                MessageBox.Show("Запись успешно создана");
            }
            catch
            {
                MessageBox.Show("Ошибка записи");
            }

            db.closeConnection();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Hide();//прячем окно авторизации
            DataTable table = new DataTable();

            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
        }
        private void ClearFiels()
        {
            recordMaterialsTB.Text = "";
            usernameTB.Text = "";
            adresTB.Text = "";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ClearFiels();
        }
        Point lastPoint;

        private void NewOrdersForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void NewOrdersForm_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}
