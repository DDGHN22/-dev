using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 

namespace ödev1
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

        private void button1_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog pencere = new OpenFileDialog();

            if (pencere.ShowDialog() == DialogResult.OK)
            {
                
                string yol = pencere.FileName;
                label1.Text = "Seçilen Yol: " + yol;

                
                string icerik = File.ReadAllText(yol);
                textBox1.Text = icerik;
            }
            else
            {
               
                MessageBox.Show("Lütfen bir dosya seçiniz!");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
