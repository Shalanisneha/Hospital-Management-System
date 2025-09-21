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

namespace C_project
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int AID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            string DoctorName = textBox3.Text;
            int Date = int.Parse(textBox4.Text);
            string Status = textBox5.Text;

            string query = "insert into Appointment(AID, PatientName, DoctorName, Date, Status) values(@AID, @PatientName, @DoctorName, @Date, @Status)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AID", AID);
                    cmd.Parameters.AddWithValue("@PatientName", PatientName);
                    cmd.Parameters.AddWithValue("@DoctorName", DoctorName);
                    cmd.Parameters.AddWithValue("@Date", Date);
                    cmd.Parameters.AddWithValue("@Status", Status);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Inserted Successfully");
            AppointmentData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int AID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            string DoctorName = textBox3.Text;
            int Date = int.Parse(textBox4.Text);
            string Status = textBox5.Text;


            string query = "insert into Appointment(update Appointment set PatientName=@PatientName, DoctorName=@DoctorName, Date=@Date, Status=@Status where AID=@AID)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AID", AID);
                    cmd.Parameters.AddWithValue("@PatientName", PatientName);
                    cmd.Parameters.AddWithValue("@DoctorName", DoctorName);
                    cmd.Parameters.AddWithValue("@Date", Date);
                    cmd.Parameters.AddWithValue("@Status", Status);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            DoctorData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int AID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            string DoctorName = textBox3.Text;
            int Date = int.Parse(textBox4.Text);
            string Status = textBox5.Text;

            string query = "delete from Appointemnt where AID=@AID";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AID", AID);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            AppointmentData();
        }
        private void AppointmentData()
        {


            string query = "select * from Appointment";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }




                }
            }

        }
    }
}
