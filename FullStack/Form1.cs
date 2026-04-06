using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace الة_حاسبة_2
{

    public partial class Form1 : Form
    {
    
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void label14_Click(object sender, EventArgs e)
        {
            textBox1.Text += label14.Text;
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            textBox1.Text += label1.Text;
          
        }

        private void label2_Click(object sender, EventArgs e)
        {
            textBox1.Text += label2.Text;
          
        }

        private void label7_Click(object sender, EventArgs e)
        {
            textBox1.Text += label7.Text;
        }

        private void label8_Click(object sender, EventArgs e)
        {
            textBox1.Text += label8.Text;
        }

        private void label9_Click(object sender, EventArgs e)
        {
            textBox1.Text += label9.Text;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            textBox1.Text += label6.Text;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            textBox1.Text += label4.Text;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            textBox1.Text += label3.Text;
        }

        private void label10_Click(object sender, EventArgs e)
        {
            textBox1.Text += label10.Text;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            textBox1.Text += label5.Text;
        }

        private void label11_Click(object sender, EventArgs e)
        {
            textBox1.Text += label11.Text;
        }

        private void label16_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void label12_Click(object sender, EventArgs e)
        {
            textBox1.Text += label12.Text;
        }

        private void label13_Click(object sender, EventArgs e)
        {
            textBox1.Text += label13.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        


           
        }

        private void label15_Click(object sender, EventArgs e)
        {


            string expression = textBox1.Text;
            var result = new DataTable().Compute(expression, null);
            textBox2.Text= result.ToString();

        }
    }
}
// text box1  يلي منكتب عليها 