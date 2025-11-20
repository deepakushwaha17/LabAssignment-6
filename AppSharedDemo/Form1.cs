using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UtilityLibrary;

namespace AppSharedDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string textInput= textBox1.Text;
            string numberInput = textBox2.Text;
            string name = Utility.FormatText(textInput);
            bool isValidNumber = Utility.ValidateNumber(numberInput);
            MessageBox.Show($"Formatted Name: {name}\nIs Valid Number: {isValidNumber}");
        }
    }
}
