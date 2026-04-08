using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iDnevnik
{
    public partial class UcenikPocetna : Form
    {
        public UcenikPocetna()
        {
            InitializeComponent();
        }

        private void UcenikPocetna_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UcenikIzostanci ui = new UcenikIzostanci();
            ui.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UcenikOcene uo = new UcenikOcene();
            uo.ShowDialog();
        }
    }
}
