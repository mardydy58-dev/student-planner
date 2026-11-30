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
    public partial class CoursesForm : Form
    {
        int selectedid = -1;
        private void LoadCourses()
        {
            DataTable dt = new DataTable();

            SQLiteDataAdapter da = Database.GetCourses();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["Id"].Visible = false;
        }
        public CoursesForm()
        {
            InitializeComponent();
        }

        private void CoursesForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           
        {
            Database.AddCourse(
                txtCourseName.Text,
                txtTeacher.Text,
                cmbDay.Text,
                txtTime.Text
            );

            MessageBox.Show("درس با موفقیت ثبت شد");
                LoadCourses();

        }
    }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedid =
                    Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Id"].Value);

                txtCourseName.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["CourseName"].Value.ToString();

                txtTeacher.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Teacher"].Value.ToString();

                cmbDay.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Day"].Value.ToString();

                txtTime.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Time"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedid != -1)
            {
                Database.DeleteCourse(selectedid);

                MessageBox.Show("درس حذف شد");

                LoadCourses();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedid != -1)
            {
                Database.UpdateCourse(
                    selectedid,
                    txtCourseName.Text,
                    txtTeacher.Text,
                    cmbDay.Text,
                    txtTime.Text);

                MessageBox.Show("درس ویرایش شد");

                LoadCourses();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            SQLiteDataAdapter da =
                Database.SearchCourses(txtSearch.Text);

            da.Fill(dt);

            dataGridView1.DataSource = dt;
            
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadCourses();
        }
    }
}

