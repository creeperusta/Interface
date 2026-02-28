using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace İnterface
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

        private void plane_Click(object sender, EventArgs e)
        {
            plane plane = new plane();
            plane.name = nametxt.Text;
            plane.surname = surnametxt.Text;
            plane.go = startbox.Text;
            plane.stop = comebox.Text;
            MessageBox.Show("Name: " + plane.name + "\nSurname: " + plane.surname + "\nGo: " + plane.go + "\nStop: " + plane.stop);
        }

        private void train_Click(object sender, EventArgs e)
        {
            train train = new train();
            train.name = nametxt.Text;
            train.surname = surnametxt.Text;
            train.go = startbox.Text;
            train.stop = comebox.Text;
            MessageBox.Show("Name: " + train.name + "\nSurname: " + train.surname + "\nGo: " + train.go + "\nStop: " + train.stop);
        }
    }
}
