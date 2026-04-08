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
    public partial class ProfPocetna : Form
    {
        public ProfPocetna()
        {
            InitializeComponent();
        }

        private void bIzostanak_Click(object sender, EventArgs e)
        {
            ProfIzostanci pi = new ProfIzostanci();
            pi.ShowDialog();
        }

        private void bOcena_Click(object sender, EventArgs e)
        {
            ProfOcena po = new ProfOcena();
            po.ShowDialog();
        }

        private void bPrikaz_Click(object sender, EventArgs e)
        {
            ProfPrikaz pp = new ProfPrikaz();
            pp.ShowDialog();
        }

        private void bPrikazIz_Click(object sender, EventArgs e)
        {
            ProfPrikazIzostanaka ppi = new ProfPrikazIzostanaka();
            ppi.ShowDialog();
        }
    }
}
