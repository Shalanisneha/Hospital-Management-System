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
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int Doctortid = int.Parse(textBox1.Text);
            string Doctorname = textBox2.Text;
            string speciality =textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "insert into Doctor(DotorID, DoctorName, Speciality, Phone, Department) values(@DoctorID,@DoctorName,@Speciality,@Phone,@Department)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", DoctorID);
                    cmd.Parameters.AddWithValue("@DoctorName", DoctorName);
                    cmd.Parameters.AddWithValue("@Speciality", Speciality);
                    cmd.Parameters.AddWithValue("@Phone", Phone);
                    cmd.Parameters.AddWithValue("@Department", Department);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Inserted Successfully");
            DoctorData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int DoctorID = int.Parse(textBox1.Text);
            string Doctorname = textBox2.Text;
            string speciality = textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;


            string query = "insert into patients(update patients set DoctorName=@DoctorName,Speciality=@Speciality,Phone=@Phone,Department=@Department where DoctorID=@DoctorID)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", DoctorID);
                    cmd.Parameters.AddWithValue("@DoctorName", DoctorName);
                    cmd.Parameters.AddWithValue("@Speciality", Speciality);
                    cmd.Parameters.AddWithValue("@Phone", Phone);
                    cmd.Parameters.AddWithValue("@Department", Department);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            DoctorData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int DoctorID = int.Parse(textBox1.Text);
            string Doctorname = textBox2.Text;
            string speciality = textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "delete from Doctor where Doctorid=@DoctorID";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", DoctorID);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            DoctorData();
        }
        private void DoctorData()
        {


            string query = "select * from Doctor";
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
