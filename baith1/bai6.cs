using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baith1
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked) { 
              textBox1.Font=new Font("Time New Roman",textBox1.Font.Size,textBox1.Font.Style);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton2.Checked)
            {
                textBox1.Font = new Font("Arial", textBox1.Font.Size, textBox1.Font.Style);
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton3.Checked)
            {
                textBox1.Font = new Font("Tahoma", textBox1.Font.Size, textBox1.Font.Style);
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                textBox1.Font = new Font("Courier New", textBox1.Font.Size, textBox1.Font.Style);
            }
        }
    }
}
