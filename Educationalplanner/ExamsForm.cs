using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Educationalplanner
{
    public partial class ExamsForm : Form
    {
        int selectedId = -1;
        private void LoadExams()
        {
            DataTable dt = new DataTable();

            SQLiteDataAdapter da =
                Database.GetExams();

            da.Fill(dt);

            dataGridView1.DataSource = dt;

            dataGridView1.Columns["Id"].Visible = false;
        }
        public ExamsForm()
        {
            InitializeComponent();
        }

        private void ExamsForm_Load(object sender, EventArgs e)
        {
            LoadExams();
            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Database.AddExam(
        txtCourse.Text,
        txtDate.Text,
        txtTime.Text,
        txtLocation.Text);

            MessageBox.Show("امتحان ثبت شد");

            LoadExams();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId =
                    Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Id"].Value);

                txtCourse.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Course"].Value.ToString();

                txtDate.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Date"].Value.ToString();

                txtTime.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Time"].Value.ToString();

                txtLocation.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Location"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                Database.DeleteExam(selectedId);

                MessageBox.Show("امتحان حذف شد");

                LoadExams();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                Database.UpdateExam(
                    selectedId,
                    txtCourse.Text,
                    txtDate.Text,
                    txtTime.Text,
                    txtLocation.Text);

                MessageBox.Show("امتحان ویرایش شد");

                LoadExams();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
