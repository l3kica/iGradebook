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

namespace iDnevnik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bProfesor_Click(object sender, EventArgs e)
        {
            LoginProfesor loginforma2 = new LoginProfesor();
            loginforma2.ShowDialog();
        }

        private void bUcenik_Click(object sender, EventArgs e)
        {
            LoginUcenik loginforma1 = new LoginUcenik();
            loginforma1.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
