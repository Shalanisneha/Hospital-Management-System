using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_project
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
                private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Patient pt = new Patient();
            pt.Show();
        }
                private void button2_Click(object sender, EventArgs e)
        {
            Doctor dc = new Doctor();
            dc.Show();
            this.Hide();
        }
                private void button3_Click(object sender, EventArgs e)
        {
            Nurse ns = new Nurse();
            ns.Show();
        }
                private void button4_Click(object sender, EventArgs e)
        {
            Appointment ap = new Appointment();
            ap.Show();
        }
                private void button7_Click(object sender, EventArgs e)
        {
            MedicalRecord md = new MedicalRecord();
            md.Show();

        }
                private void button5_Click(object sender, EventArgs e)
        {
            Bill bl = new Bill();
            bl.Show();
        }
    }
}
