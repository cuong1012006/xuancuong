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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name =txtnhap.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Vui lòng không để trống","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);
             return;
            }
            if (!listBox1.Items.Contains(name)) { 
              listBox1.Items.Add(name);
               txtnhap.Clear();
                txtnhap.Focus();
            }
            else
            {
                MessageBox.Show("Sinh viên đã tồn tại trong danh sách!", "Thông báo");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                listBox2.Items.Add(listBox1.SelectedItem);
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
            else
                MessageBox.Show("Hãy chọn sinh viên trong Lớp A!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox1.Items) { 
              listBox2.Items.Add((string)item);
            }
            listBox1.Items.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                listBox1.Items.Add(listBox2.SelectedItem);
                listBox2.Items.Remove(listBox2.SelectedItem);
            }
            else
            {
                MessageBox.Show("Hãy chọn sinh viên trong lớp b");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox2.Items)
            {
                listBox1.Items.Add(item);
            }
            listBox2.Items.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedItem != null)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
            if (listBox2.SelectedItem != null)
            {
                listBox2.Items.Remove(listBox2.SelectedItem);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult c = MessageBox.Show("Bạn có chắc chắn muốn kết thúc chương trình không", "Thông báo",MessageBoxButtons.YesNo);
            if (c == DialogResult.Yes) { 
             Close();
             }
        }

        private void txtnhap_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
