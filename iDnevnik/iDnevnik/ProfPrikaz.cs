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
    public partial class ProfPrikaz : Form
    {
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";
        public ProfPrikaz()
        {
            InitializeComponent();
            UzmiId();
            InicijalizujCB();
            InicijalizujDGV();
        }
        string idodeljenja;
        string razred;
        private void UzmiId()
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select id_odeljenja, razred from razredni where email_profesora = '" + LoginProfesor.Email + "'";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    SqlDataReader sdr = komanda.ExecuteReader();
                    while (sdr.Read())
                    {
                        idodeljenja = sdr[0].ToString().Trim();
                        razred = sdr[1].ToString().Trim();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InicijalizujCB()
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select email from ucenik where id_odeljenja = " + idodeljenja + " and razred = " + razred;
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
                    string comstring = "select* from ocene where email_ucenika in (select email from ucenik where id_odeljenja =" + idodeljenja + " and razred = " + razred + ")";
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

        private void ProfPrikaz_Load(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select * from ocene where email_ucenika = '" + comboBox2.Text + "'";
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
