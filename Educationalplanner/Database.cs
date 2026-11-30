using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;
using System.Data;
using System.Windows.Forms;

namespace Educationalplanner
{
    public class Database
    {

        public static string connectionString =
            "Data Source=" + System.IO.Path.Combine(Application.StartupPath, "Education.db") + ";Version=3;";

        public static void CreateDatabase()
        {
            if (!File.Exists("Education.db"))
            {
                SQLiteConnection.CreateFile("Education.db");
            }

            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"CREATE TABLE IF NOT EXISTS Courses(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            CourseName TEXT,
            Teacher TEXT,
            Day TEXT,
            Time TEXT
        )";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void AddCourse(string courseName, string teacher,
                             string day, string time)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"INSERT INTO Courses
          (CourseName, Teacher, Day, Time)
          VALUES
          (@CourseName, @Teacher, @Day, @Time)";

                SQLiteCommand cmd = new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@CourseName", courseName);
                cmd.Parameters.AddWithValue("@Teacher", teacher);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@Time", time);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static SQLiteDataAdapter GetCourses()
        {
            SQLiteConnection con =
                new SQLiteConnection(connectionString);

            string sql = "SELECT * FROM Courses";

            SQLiteDataAdapter da =
                new SQLiteDataAdapter(sql, con);

            return da;
        }
        public static void DeleteCourse(int id)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql = "DELETE FROM Courses WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void UpdateCourse(int id,
                                string courseName,
                                string teacher,
                                string day,
                                string time)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"UPDATE Courses
          SET CourseName=@CourseName,
              Teacher=@Teacher,
              Day=@Day,
              Time=@Time
          WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@CourseName", courseName);
                cmd.Parameters.AddWithValue("@Teacher", teacher);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@Time", time);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static SQLiteDataAdapter SearchCourses(string keyword)
        {
            SQLiteConnection con =
                new SQLiteConnection(connectionString);

            string sql =
                "SELECT * FROM Courses WHERE CourseName LIKE @key OR Teacher LIKE @key";

            SQLiteDataAdapter da =
                new SQLiteDataAdapter(sql, con);

            da.SelectCommand.Parameters.AddWithValue("@key", "%" + keyword + "%");

            return da;
        }
        public static void CreateTasksTable()
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"CREATE TABLE IF NOT EXISTS Tasks(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT,
            Course TEXT,
            Date TEXT,
            Description TEXT
        )";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void AddTask(string title,
                           string course,
                           string date,
                           string description)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"INSERT INTO Tasks
          (Title, Course, Date, Description)
          VALUES
          (@Title, @Course, @Date, @Description)";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Description", description);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static SQLiteDataAdapter GetTasks()
        {
            SQLiteConnection con =
                new SQLiteConnection(connectionString);

            string sql = "SELECT * FROM Tasks";

            SQLiteDataAdapter da =
                new SQLiteDataAdapter(sql, con);

            return da;
        }
        public static void DeleteTask(int id)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql = "DELETE FROM Tasks WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void UpdateTask(int id,
                              string title,
                              string course,
                              string date,
                              string description)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"UPDATE Tasks
          SET Title=@Title,
              Course=@Course,
              Date=@Date,
              Description=@Description
          WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void CreateExamsTable()
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"CREATE TABLE IF NOT EXISTS Exams(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Course TEXT,
            Date TEXT,
            Time TEXT,
            Location TEXT
        )";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void AddExam(string course,
                           string date,
                           string time,
                           string location)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"INSERT INTO Exams
          (Course, Date, Time, Location)
          VALUES
          (@Course, @Date, @Time, @Location)";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Time", time);
                cmd.Parameters.AddWithValue("@Location", location);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static SQLiteDataAdapter GetExams()
        {
            SQLiteConnection con =
                new SQLiteConnection(connectionString);

            string sql = "SELECT * FROM Exams";

            SQLiteDataAdapter da =
                new SQLiteDataAdapter(sql, con);

            return da;
        }
        public static void DeleteExam(int id)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql = "DELETE FROM Exams WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void UpdateExam(int id,
                              string course,
                              string date,
                              string time,
                              string location)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"UPDATE Exams
          SET Course=@Course,
              Date=@Date,
              Time=@Time,
              Location=@Location
          WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Time", time);
                cmd.Parameters.AddWithValue("@Location", location);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void CreateScheduleTable()
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"CREATE TABLE IF NOT EXISTS Schedule(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Course TEXT,
            Day TEXT,
            Time TEXT,
            Teacher TEXT
        )";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static void AddSchedule(string course,
                              string day,
                              string time,
                              string teacher)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"INSERT INTO Schedule
          (Course, Day, Time, Teacher)
          VALUES
          (@Course, @Day, @Time, @Teacher)";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@Time", time);
                cmd.Parameters.AddWithValue("@Teacher", teacher);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static SQLiteDataAdapter GetSchedule()
        {
            SQLiteConnection con =
                new SQLiteConnection(connectionString);

            string sql = "SELECT * FROM Schedule";

            SQLiteDataAdapter da =
                new SQLiteDataAdapter(sql, con);

            return da;
        }
        public static void DeleteSchedule(int id)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                    "DELETE FROM Schedule WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public DataTable GetWeeklySchedule()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT CourseName, Day, Time FROM Courses";

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                return dt;
            }
        }


        public static void UpdateSchedule(int id,
                                 string course,
                                 string day,
                                 string time,
                                 string teacher)
        {
            using (SQLiteConnection con =
                new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql =
                @"UPDATE Schedule
          SET Course=@Course,
              Day=@Day,
              Time=@Time,
              Teacher=@Teacher
          WHERE Id=@Id";

                SQLiteCommand cmd =
                    new SQLiteCommand(sql, con);

                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@Day", day);
                cmd.Parameters.AddWithValue("@Time", time);
                cmd.Parameters.AddWithValue("@Teacher", teacher);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }
        public static DataTable GetAllCourses()
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();

                string sql = "SELECT * FROM Courses";

                SQLiteDataAdapter da = new SQLiteDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

    }
}
