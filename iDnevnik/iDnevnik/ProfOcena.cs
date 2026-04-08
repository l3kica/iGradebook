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
    public partial class ProfOcena : Form
    {
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";


        string idodeljenja = "";
        string razred = "";

        public ProfOcena()
        {
            InitializeComponent();
            UzmiId();
            InicijalizujCB();
            InicijalizujOstaleCB();
        }

        private void InicijalizujOstaleCB()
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
                        comboBox3.Items.Add(sdr[0].ToString());
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            for (int i = 1; i < 6; i++)
            {
                comboBox1.Items.Add(i);
            }
        }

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
                        idodeljenja = sdr[0].ToString();
                        razred = sdr[1].ToString();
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


        private void ProfOcena_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "insert into ocene(predmet, email_ucenika, datum, ocena) values('" + comboBox3.Text + "', '" + comboBox2.Text + "', '" + dateTimePicker1.Text +"' , " + comboBox1.Text +")";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    komanda.ExecuteNonQuery();
                    MessageBox.Show("Ocena uspesno uneta!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
