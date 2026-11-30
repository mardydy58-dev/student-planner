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
    public partial class TasksForm : Form
    {
        int selectedId = -1;
        private void LoadTasks()
        {
            DataTable dt = new DataTable();

            SQLiteDataAdapter da =
                Database.GetTasks();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["Id"].Visible = false;
        }
        public TasksForm()
        {
            InitializeComponent();
        }

        private void TasksForm_Load(object sender, EventArgs e)
        {
            LoadTasks();
            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Database.AddTask(
                txtTitle.Text,
                txtCourse.Text,
                txtDate.Text,
                txtDesc.Text);

            MessageBox.Show("تکلیف ثبت شد");

            LoadTasks();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
           {
                if (e.RowIndex >= 0)
                {
                    selectedId =
                        Convert.ToInt32(
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["Id"].Value);

                    txtTitle.Text =
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["Title"].Value.ToString();

                    txtCourse.Text =
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["Course"].Value.ToString();

                    txtDate.Text =
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["Date"].Value.ToString();

                    txtDesc.Text =
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["Description"].Value.ToString();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                Database.DeleteTask(selectedId);

                MessageBox.Show("تکلیف حذف شد");

                LoadTasks();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                Database.UpdateTask(
                    selectedId,
                    txtTitle.Text,
                    txtCourse.Text,
                    txtDate.Text,
                    txtDesc.Text);

                MessageBox.Show("تکلیف ویرایش شد");

                LoadTasks();
            }
        }
    }
}
