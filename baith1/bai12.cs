
using System;
using System.Windows.Forms;

namespace BasicCalculator
{
    public partial class Form1 : Form
    {
        double value = 0;
        string operation = "";
        bool operationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, EventArgs e)
        {
            if ((txtDisplay.Text == "0") || operationPressed)
                txtDisplay.Clear();

            operationPressed = false;
            Button b = (Button)sender;
            txtDisplay.Text += b.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b.Text;
            value = double.Parse(txtDisplay.Text);
            operationPressed = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double second = double.Parse(txtDisplay.Text);

            switch (operation)
            {
                case "+": txtDisplay.Text = (value + second).ToString(); break;
                case "-": txtDisplay.Text = (value - second).ToString(); break;
                case "*": txtDisplay.Text = (value * second).ToString(); break;
                case "/":
                    if (second == 0)
                        txtDisplay.Text = "Error";
                    else
                        txtDisplay.Text = (value / second).ToString();
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            value = 0;
            operation = "";
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text != "0")
            {
                double num = double.Parse(txtDisplay.Text);
                txtDisplay.Text = (num * -1).ToString();
            }
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }
    }
}
