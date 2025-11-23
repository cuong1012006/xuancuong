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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a;
            int b;
            bool c=true;
            if (!int.TryParse(textBox1.Text, out a))
            {
                errorProvider1.SetError(textBox1, "không phải số");
                c= false;
            }
            else { errorProvider1.SetError(textBox1, ""); }
            if (!int.TryParse(textBox2.Text, out b))
            {
                errorProvider1.SetError(textBox2, "không phải số");
                c= false;
            }
            else { errorProvider1.SetError(textBox2, ""); }
            if (!c) { return; }
            int ketqua = -b/a;
            textBox3.Text = ketqua + "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
              textBox3.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
