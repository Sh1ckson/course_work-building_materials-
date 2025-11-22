using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace coursework__building_materials
{
    public partial class NewRecordPlaceForm : Form
    {
        DB db = new DB();
        public NewRecordPlaceForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db.openConnection();

            var materials = recordMaterialsTB.Text;
            var place = placeTB.Text;
            try
            { 
                var addQuary = $"insert into `placematerials` (materials, place) values ('{materials}','{place}')";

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

            PlaceMaterialsInBoxForm placeMaterialsInBoxForm = new PlaceMaterialsInBoxForm();
            placeMaterialsInBoxForm.ShowDialog();
        }
        private void ClearFiels()
        {
            recordMaterialsTB.Text = "";
            placeTB.Text = "";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ClearFiels();
        }
        Point lastPoint;

        private void NewRecordPlaceForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void NewRecordPlaceForm_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}
