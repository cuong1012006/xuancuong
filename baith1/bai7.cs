using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;

namespace baith1
{
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool valid = true;
            if (textBox1.Text.Trim() == "")
            {
                errorProvider1.SetError(textBox1, "Name cannot be empty!");
                valid = false;
            }
            else { errorProvider1.Clear(); }
            int nam;
            if (!int.TryParse(textBox2.Text.Trim(), out nam)) {
                errorProvider2.SetError(textBox2, "Birth year must be a number!");
                valid = false;
            }
            else
            {
                errorProvider2.Clear();
            }
            if (!valid) {
                return;
            }
            int currentYear = DateTime.Now.Year;
            int tuoi =currentYear-nam;
            if (tuoi > 0) { 
               MessageBox.Show($"name :{textBox1.Text}\n age:{tuoi}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           textBox1.Clear();
            textBox2.Clear();
            errorProvider1.Clear();
            errorProvider2.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
          Close();
        }
    }
}
