using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3_TextBox_part3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //we want an answer in true or false.
            //thus first we put texbox ka text in variable:
            String str = textBox1.Text;
            //then we make boolean and compare the first textbox with the text of another textbox:
            bool found = str.Contains(textBox2.Text);

            //then we simply use if-else for message display:
            if (found == true)
                MessageBox.Show("String searched: " + found.ToString());
            else
                MessageBox.Show("String searched: " + found.ToString());



        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
