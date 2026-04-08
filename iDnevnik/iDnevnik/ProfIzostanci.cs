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
    public partial class ProfIzostanci : Form
    {
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";
        public ProfIzostanci()
        {
            InitializeComponent();
            UzmiId();
            InicijalizujCB();
            InicijalizujOstaleCB();
        }

        string idodeljenja = "";
        string razred = "";

        private void InicijalizujOstaleCB()
        {
            for(int i = 1; i < 10; i++)
            {
                comboBox1.Items.Add(i);
            }
            comboBox3.Items.Add("Opravdan");
            comboBox3.Items.Add("Neopravdan");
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ProfIzostanci_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "insert into izostanci(email_ucenika, datum, cas, status) values('" + comboBox2.Text + "', '" + dateTimePicker1.Text + "', " + comboBox1.Text + " , '" + comboBox3.Text + "')";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    komanda.ExecuteNonQuery();
                    MessageBox.Show("Izostanak uspesno dodat!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
