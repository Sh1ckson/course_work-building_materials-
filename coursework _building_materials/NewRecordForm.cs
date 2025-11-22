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
    public partial class NewRecordForm : Form
    {
        DB db = new DB();
        public NewRecordForm()
        {
            InitializeComponent();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Hide();//прячем окно авторизации
            DataTable table = new DataTable();

            MaterialsForm1 materialsForm = new MaterialsForm1();
            materialsForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.openConnection();

            var materials = recordMaterialsTB.Text;
            int price;
            var qyantity = quantityTB.Text;

            if(int.TryParse(priceTB.Text, out price))
            {
                var addQuary = $"insert into `buildingmaterials` (materials, price, quantity) values ('{materials}','{price}','{qyantity}')";

                var command = new MySqlCommand(addQuary, db.getConnection());
                command.ExecuteNonQuery();
                MessageBox.Show("Запись успешно создана");
            }
            else
            {
                MessageBox.Show("Ошибка записи");
            }

            db.closeConnection();
        }
        private void ClearFiels()
        {
            recordMaterialsTB.Text = "";
            priceTB.Text = "";
            quantityTB.Text = "";
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ClearFiels();
        }
        Point lastPoint;
        private void NewRecordForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void NewRecordForm_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}
