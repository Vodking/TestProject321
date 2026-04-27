using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TestProject321
{
    public partial class Form1 : Form
    {
        private int counter = 0;
        public Form1()
        {
            InitializeComponent();

            // определяем кнопку
            //Button button = new Button();
            // текст кнопки
            //button.Text = "Click";
            // положение кнопки
            //.Location = new Point(50, 50);
            // размер кнопки
            //button.Size = new Size { Width = 80, Height = 30 };
           
            //if(active)
            //{
            //    button.Click += (o, e) => MessageBox.Show("Hello METANIT.COM!");
            //}
            //else
            //{
            //    button.Click += (o, e) => MessageBox.Show("Hello Dasli!");
            //}


            // добавление кнопки на форму
            //this.Controls.Add(button);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                MessageBox.Show("Hello METANIT.COM!");
            }
            else
            {
                MessageBox.Show("Hello Dasli");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void counterButton_Click(object sender, EventArgs e)
        {
            counter++;
            if(counter == 10)
            {
                counterLabel.ForeColor = Color.Red;
            }
            else if(counter == 20)
            {
                counterLabel.ForeColor = Color.Green;
            }
            counterLabel.Text = counter.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            counter = 0;
            counterLabel.Text = counter.ToString();
            counterLabel.ForeColor = Color.Black;
        }

        private void secondFormButton_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2(this);
            newForm.Show();
        }
    }
}
