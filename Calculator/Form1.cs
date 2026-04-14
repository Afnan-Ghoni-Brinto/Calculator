using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private double input1;
        private string o;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void B0_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ts.Text)) {
                return;
            }
            ts.Text += "0";
            
        }

        private void button26_Click(object sender, EventArgs e)
        {
            ts.Text += "1";
        }

        private void B2_Click(object sender, EventArgs e)
        {
            ts.Text += "2";
        }

        private void B3_Click(object sender, EventArgs e)
        {
            ts.Text += "3";
        }

        private void B4_Click(object sender, EventArgs e)
        {
            ts.Text += "4";
        }

        private void B5_Click(object sender, EventArgs e)
        {
            ts.Text += "5";
        }

        private void B6_Click(object sender, EventArgs e)
        {
            ts.Text += "6";
        }

        private void B7_Click(object sender, EventArgs e)
        {
            ts.Text += "7";
        }

        private void B8_Click(object sender, EventArgs e)
        {
            ts.Text += "8";
        }

        private void B9_Click(object sender, EventArgs e)
        {
            ts.Text += "9";
        }

        private void BD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ts.Text)) {
                ts.Text += "0";
            }
            if (ts.Text.Contains(".")) { return; }
            ts.Text += ".";
        }

        private void BAC_Click(object sender, EventArgs e)
        {
            ts.Text = string.Empty;
        }
        private void Br_Click(object sender, EventArgs e)
        {
            input1 = string.IsNullOrEmpty(ts.Text) ? 0 : double.Parse(ts.Text);
            ts.Text = string.Empty;
            o= "+";
        }

        private void E_Click(object sender, EventArgs e)
        {
            double input2 = string.IsNullOrEmpty(ts.Text) ? 0 : double.Parse(ts.Text);
            switch (o)
            {
                case "+":
                    ts.Text=(input1+input2).ToString();
                    break;
                case "-":
                    ts.Text = (input1 - input2).ToString();
                    break;
                case "*":
                    ts.Text = (input1 * input2).ToString();
                    break;
                case "/":
                    ts.Text = (input1 / input2).ToString();
                    break;
            }
        }

        private void Be_Click(object sender, EventArgs e)
        {
            input1 = string.IsNullOrEmpty(ts.Text) ? 0 : double.Parse(ts.Text);
            ts.Text = string.Empty;
            o = "-";
        }

        private void Bw_Click(object sender, EventArgs e)
        {
            input1 = string.IsNullOrEmpty(ts.Text) ? 0 : double.Parse(ts.Text);
            ts.Text = string.Empty;
            o = "*";
        }

        private void Bq_Click(object sender, EventArgs e)
        {
            input1 = string.IsNullOrEmpty(ts.Text) ? 0 : double.Parse(ts.Text);
            ts.Text = string.Empty;
            o = "/";
        }
    }
}
