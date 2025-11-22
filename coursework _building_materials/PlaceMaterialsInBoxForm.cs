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
using MySqlX.XDevAPI.Relational;

namespace coursework__building_materials
{
    enum RowState2
    {
        Existed,
        New,
        Modified,
        ModofiedNew,
        Deleted
    }

    public partial class PlaceMaterialsInBoxForm : Form
    {
        DB db = new DB();

        int selectedRow;
        private void ClearFiels()
        {
            IDTB.Text = "";
            materialsTB.Text = "";
            placeTB.Text = "";
        }
        public PlaceMaterialsInBoxForm()
        {
            InitializeComponent();
        }

        private void ClearBox_Click(object sender, EventArgs e)
        {
            ClearFiels();
        }
        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id", "id");
            dataGridView1.Columns.Add("materials", "Тип товара");
            dataGridView1.Columns.Add("place", "Расположение");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), RowState2.ModofiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            MySqlCommand command = new MySqlCommand($"SELECT * FROM `placematerials`", db.getConnection());

            db.openConnection();
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void PlaceMaterialsInBoxForm_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                IDTB.Text = row.Cells[0].Value.ToString();
                materialsTB.Text = row.Cells[1].Value.ToString();
                placeTB.Text = row.Cells[2].Value.ToString();
            }

        }

        private void RestartBox_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string searchSrting = $"select * from `placematerials` where concat (id,materials,place) like '%" + SearchTB.Text + "%'";

            MySqlCommand command = new MySqlCommand(searchSrting, db.getConnection());

            db.openConnection();
            MySqlDataReader read = command.ExecuteReader();
            while (read.Read())
            {
                ReadSingleRow(dgw, read);
            }

            read.Close();
        }

        private void SearchTB_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void DeleteRow()
        {
            int index = dataGridView1.CurrentCell.RowIndex;

            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView1.Rows[index].Cells[3].Value = RowState2.Deleted;
            }
        }

        private void UpdateRow()
        {
            db.openConnection();
            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {
                var rowState = (RowState2)dataGridView1.Rows[index].Cells[3].Value;

                if (rowState == RowState2.Existed)
                {
                    continue;
                }

                if (rowState == RowState2.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from `placematerials` where id = {id}";

                    var command = new MySqlCommand(deleteQuery, db.getConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState2.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();
                    var materials = dataGridView1.Rows[index].Cells[1].Value.ToString();
                    var place = dataGridView1.Rows[index].Cells[2].Value.ToString();

                    var RedactQuery = $"update `placematerials` set materials = '{materials}', place = '{place}' where id = '{id}' ";
                    var command = new MySqlCommand(RedactQuery, db.getConnection());
                    command.ExecuteNonQuery();
                }

            }
            db.closeConnection();
        }
        private void DELETEBT_Click(object sender, EventArgs e)
        {
            DeleteRow();
            ClearFiels();
        }

        private void SAVETB_Click(object sender, EventArgs e)
        {
            UpdateRow();
            ClearFiels();
        }

        private void Redact()
        {
            var selectedRowIndex = dataGridView1.CurrentCell.RowIndex;

            var id = IDTB.Text;
            var materials = materialsTB.Text;
            var place = placeTB.Text;


            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                dataGridView1.Rows[selectedRowIndex].SetValues(id, materials, place);
                dataGridView1.Rows[selectedRowIndex].Cells[3].Value = RowState2.Modified;
            }
            else
            {
                MessageBox.Show("Ошибка редактирования таблицы");
            }
        }

        private void REDACTBT_Click(object sender, EventArgs e)
        {
            Redact();
            ClearFiels();
        }
        Point lastPoint;

        private void PlaceMaterialsInBoxForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void PlaceMaterialsInBoxForm_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void BackBox_Click(object sender, EventArgs e)
        {
            this.Hide();//прячем окно авторизации

            MainForm main = new MainForm();
            main.Show();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void NEWBT_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewRecordPlaceForm placeForm = new NewRecordPlaceForm();
            placeForm.Show();
        }
    }
}
