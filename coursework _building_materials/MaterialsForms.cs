using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;


namespace coursework__building_materials
{
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModofiedNew,
        Deleted
    }
    public partial class MaterialsForm1 : Form
    {
        DB db = new DB();

        int selectedRow;
        public MaterialsForm1()
        {
            InitializeComponent();
        }
        private void ClearFiels()
        {
            IDTB.Text = "";
            materialsTB.Text = "";
            priceTB.Text = "";
            quantetyTB.Text = "";
        }
        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id", "id");
            dataGridView1.Columns.Add("materials", "Тип товара");
            dataGridView1.Columns.Add("price", "Цена");
            dataGridView1.Columns.Add("quantity", "Количество");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetInt32(2), record.GetInt32(3), RowState.ModofiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            MySqlCommand command = new MySqlCommand($"SELECT * FROM `buildingmaterials`", db.getConnection());

            db.openConnection();
            MySqlDataReader reader = command.ExecuteReader();

            while(reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();

        }


        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void materialsForm_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                IDTB.Text = row.Cells[0].Value.ToString();
                materialsTB.Text = row.Cells[1].Value.ToString();
                priceTB.Text = row.Cells[2].Value.ToString();
                quantetyTB.Text = row.Cells[3].Value.ToString();
            }

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
        }
        private void NEWBT_Click(object sender, EventArgs e)
        {
            this.Hide();//прячем окно авторизации
            NewRecordForm newRecord = new NewRecordForm();
            newRecord.Show();
        }

        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string searchSrting = $"select * from `buildingmaterials` where concat (id,materials,price,quantity) like '%" +  SearchTB.Text + "%'";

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
                dataGridView1.Rows[index].Cells[4].Value = RowState.Deleted;
            }
        }
        private void UpdateRow()
        {
            db.openConnection();
            try
            {
                for (int index = 0; index < dataGridView1.Rows.Count; index++)
                {
                    var rowState = (RowState)dataGridView1.Rows[index].Cells[4].Value;

                    if (rowState == RowState.Existed)
                    {
                        continue;
                    }

                    if (rowState == RowState.Deleted)
                    {
                        var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                        var deleteQuery = $"DELETE FROM buildingmaterials WHERE id = {id}";

                        var command = new MySqlCommand(deleteQuery, db.getConnection());
                        command.ExecuteNonQuery();
                    }

                    if (rowState == RowState.Modified)
                    {
                        var id = dataGridView1.Rows[index].Cells[0].Value.ToString();
                        var materials = dataGridView1.Rows[index].Cells[1].Value.ToString();
                        var price = dataGridView1.Rows[index].Cells[2].Value.ToString();
                        var quantety = dataGridView1.Rows[index].Cells[3].Value.ToString();

                        var RedactQuery = $"UPDATE buildingmaterials SET materials = '{materials}',price = '{price}', quantity = '{quantety}' WHERE id = '{id}'";
                        var command = new MySqlCommand(RedactQuery, db.getConnection());
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
            finally
            {
                db.closeConnection();
            }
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
            int price;
            var quantety = quantetyTB.Text;
            

            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {
                if(int.TryParse(priceTB.Text, out price))
                {
                    dataGridView1.Rows[selectedRowIndex].SetValues(id, materials, price, quantety);
                    dataGridView1.Rows[selectedRowIndex].Cells[4].Value = RowState.Modified;
                }
                else
                {
                    MessageBox.Show("Цена должна быть в числовом формате");
                }
            }
        }

        private void REDACTBT_Click(object sender, EventArgs e)
        {
            Redact();
            ClearFiels();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ClearFiels();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        Point lastPoint;
        private void materialsForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void materialsForm_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();//прячем окно авторизации
            
            MainForm main = new MainForm();
            main.Show();
        }
    }
}
