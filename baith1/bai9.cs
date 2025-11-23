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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0) {
                for (int i = 0; i < listBox1.Items.Count; i++) { 
                  int value =int.Parse(listBox1.Items[i].ToString());
                    if (value % 2 == 0) {
                        MessageBox.Show($"số phần tử chẵn trong listbox là'{value}'");
                    }
                } 
            }
            else
            {
                MessageBox.Show("Không có phần tử nào trong listbox",
                "thông báo");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name=txtten.Text.Trim();
            if (name.Length == 0) {
                MessageBox.Show("không được để trống", "thông báo");
                return;
            }
            if (!listBox1.Items.Contains(name)) { 
             listBox1.Items.Add(name);
              txtten.Clear();
              txtten.Focus();
            }
            else
            {
                MessageBox.Show("số đã tồn tại");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int tong = 0;
            foreach (var item in listBox1.Items)
            {
                if (int.TryParse(item.ToString().Trim(), out int giaTri))
                {
                    tong += giaTri;
                }
                else
                {
                    MessageBox.Show($"Phần tử '{item}' không phải số!");
                    return;
                }
            }

            MessageBox.Show($"Tổng các phần tử là {tong}");
        }

        private void button4_Click(object sender, EventArgs e)
        {
           if (listBox1.Items.Count > 0)
            {
                listBox1.Items.RemoveAt(0);
            }
            if (listBox1.Items.Count > 0)
            {
                listBox1.Items.RemoveAt(listBox1.Items.Count-1);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem!= null)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
            else { MessageBox.Show("vui lòng chọn phần tử để xóa","thông báo"); }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
            {
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    int value = int.Parse(listBox1.Items[i].ToString().Trim());
                    listBox1.Items[i] = value + 2;
                }
            }
            else {
                MessageBox.Show("Không có phần tử nào trong listbox",
                "thông báo"); }
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if(listBox1.Items.Count > 0)
            {
                for (int i = 0;i < listBox1.Items.Count; i++)
                {
                    int value = int.Parse(listBox1.Items[i].ToString().Trim());
                    listBox1.Items[i]=value*value;
                }
            }
            else
            {
                MessageBox.Show("Không có phần tử nào trong listbox",
                "thông báo");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
            {
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    int value = int.Parse(listBox1.Items[i].ToString());
                    if (value % 2 != 0)
                    {
                        MessageBox.Show($"số phần tử lẻ trong listbox là'{value}'");
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có phần tử nào trong listbox",
                "thông báo");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
