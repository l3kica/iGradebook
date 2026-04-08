using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace iDnevnik
{
    public partial class UcenikOcene : Form
    {
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";
        public UcenikOcene()
        {
            InitializeComponent();
            InicijalizujCB();
            InicijalizujDGV();
        }

        private void InicijalizujCB()
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select predmet from predmeti";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    SqlDataReader sdr = komanda.ExecuteReader();
                    while (sdr.Read())
                    {
                        comboBox2.Items.Add(sdr[0].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void InicijalizujDGV()
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select* from ocene where email_ucenika = '" + LoginUcenik.Email + "'";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    SqlDataAdapter sda = new SqlDataAdapter(comstring, konekcija);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UcenikOcene_Load(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select* from ocene where email_ucenika = '" + LoginUcenik.Email + "' and predmet = '" + comboBox2.Text + "'";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    SqlDataAdapter sda = new SqlDataAdapter(comstring, konekcija);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
