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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace C_project
{
    public partial class Nurse : Form
    {
        public Nurse()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int NurseID = int.Parse(textBox1.Text);
            string NurseName = textBox2.Text;
            string Phone = string.Parse(textBox3.Text);
            string Department = textBox4.Text;

            string query = "insert into Nurse(NurseID, NurseName, Phone, Department) values(@NurseID, @NurseName, @Phone, @Department)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NurseID", NurseID);
                    cmd.Parameters.AddWithValue("@NurseName", NurseName);
                    cmd.Parameters.AddWithValue("@Phone", Phone);
                    cmd.Parameters.AddWithValue("@Department", Department);
                  
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Inserted Successfully");
            NurseData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int NurseID = int.Parse(textBox1.Text);
            string NurseName = textBox2.Text;
            string Phone = string.Parse(textBox3.Text);
            string Department = textBox4.Text;

            string query = "insert into Nurse(update Nurse set NurseName=@NurseName, Phone=@Phone, Department=@Department where NurseID=@NurseID)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NurseID", NurseID);
                    cmd.Parameters.AddWithValue("@NurseName", NurseName);
                    cmd.Parameters.AddWithValue("@Phone", Phone);
                    cmd.Parameters.AddWithValue("@Department", Department);
              
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            NurseData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int NurseID = int.Parse(textBox1.Text);
            string NurseName = textBox2.Text;
            string Phone = string.Parse(textBox3.Text);
            string Department = textBox4.Text;
            

            string query = "delete from Nurse where NurseID=@NurseID";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NurseID", NurseID);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            NurseData();
        }
        private void DoctorData()
        {


            string query = "select * from Nurse";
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
