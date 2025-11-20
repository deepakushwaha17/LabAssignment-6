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

namespace AppPrivateDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBox1.Text;
            string numberInput= textBox2.Text;

            string formatted=Utility.FormatText(inputText);
            bool isNumber=Utility.ValidateNumber(numberInput);
            MessageBox.Show($"Formatted Text: {formatted}\nIs Valid Number: {isNumber}");
        }
    }
}
