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
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int BID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            int Amount = int.Parse(textBox3.Text);
            string Status = textBox4.Text;
            

            string query = "insert into Bill(BID, PatientName, Amount, Status) values(@BID, @PatientName, @Amount, @Status)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BID", BID);
                    cmd.Parameters.AddWithValue("@PatientName", PatientName);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Status", Status);
                   
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Inserted Successfully");
            BillData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int BID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            int Amount = int.Parse(textBox3.Text);
            string Status = textBox4.Text;

            string query = "insert into Bill(update Bill set PatientName=@PatientName, Amount=@Amount, Status=@Status  where BID=@BID)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BID", BID);
                    cmd.Parameters.AddWithValue("@PatientName", PatientName);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Status", Status);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            BillData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int BID = int.Parse(textBox1.Text);
            string PatientName = textBox2.Text;
            int Amount = int.Parse(textBox3.Text);
            string Status = textBox4.Text;

            string query = "delete from Bill where BID=@BID";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BID", BID);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            BillData();
        }
        private void BillData()
        {


            string query = "select * from Bill";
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
