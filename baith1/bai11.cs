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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string lop =comboBox1.Text;
            string khoa =comboBox2.Text;
            string hocki = "";
            if (radioButton1.Checked) { hocki = "1"; }
            else if  (radioButton2.Checked) { hocki = "2"; }
            else if  (radioButton3.Checked) { hocki = "3"; }
            else if (radioButton4.Checked) { hocki = "4"; }
            string monhoc = "";
            int stt = 1;

            foreach (var item in checkedListBox1.CheckedItems)
            {
                monhoc += stt + ". " + item.ToString() + Environment.NewLine;
                stt++;
            }

            string message =
               $"Sinh viên: {textBox2.Text}\n" +
               $"Lớp: {lop}\n" +
               $"Niên khóa: {khoa}\n" +
               $"Đã đăng ký học Học kỳ {hocki}Các môn học sau:\n" +
               monhoc;
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
         
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            // Bỏ chọn các mục trong CheckedListBox
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
