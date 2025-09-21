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
    public partial class MedicalRecord : Form
    {
        public MedicalRecord()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int patientid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            int age = int.Parse(textBox3.Text);
            string gender = textBox4.Text;
            string address = textBox5.Text;

            string query = "insert into patients(patiendid, patientname, age, gender, address) values(@patientid, @patientname, @age, @gender, @address)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PatientID", patientid);
                    cmd.Parameters.AddWithValue("@Patientname", patientname);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Inserted Successfully");
            PatientData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int MID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            string DoctorName = textBox3.Text;
            string Nurse = textBox4.Text;
            string DIagnosis = textBox5.Text;
            string Prescription = textBox6.Text;
            string Treatment = textBox7.Text;

            string query = "insert into MedicalRecord(update MedicalRecord set PatientName=@PatientName, DoctorName=@DoctorName, Nurse=@urse, Diagnosis=@Diagnosis, Prescription=@Prescription, Treatment=@Treatment  where MID=@MID)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MID", MID);
                    cmd.Parameters.AddWithValue("@PatientName", PatientName);
                    cmd.Parameters.AddWithValue("@DoctorName", DoctorName);
                    cmd.Parameters.AddWithValue("@Nurse", Nurse);
                    cmd.Parameters.AddWithValue("@Diagnosis", Diagnosis);
                    cmd.Parameters.AddWithValue("@Prescription", Prescription);
                    cmd.Parameters.AddWithValue("@Treatment", Treatment);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            MedicalRecordData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int MID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            string DoctorName = textBox3.Text;
            string Nurse = textBox4.Text;
            string DIagnosis = textBox5.Text;
            string Prescription = textBox6.Text;
            string Treatment = textBox7.Text;

            string query = "delete from MedicalRecord where MID=@MID";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MID", MID);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            MedicalRecordData();
        }
        private void MedicalRecordData()
        {


            string query = "select * from MedicalRecord";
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
