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
    public partial class UcenikIzostanci : Form
    {
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";

        public UcenikIzostanci()
        {
            InitializeComponent();
            InicijalizujDGV();
        }

        private void InicijalizujDGV()
        {

            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    konekcija.Open();
                    string comstring = "select* from izostanci where email_ucenika = '" + LoginUcenik.Email + "'";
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



        private void UcenikIzostanci_Load(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                try
                {
                    using (SqlConnection konekcija = new SqlConnection(constring))
                    {
                        konekcija.Open();
                        string comstring = "select * from izostanci where email_ucenika = '" + LoginUcenik.Email + "' and status = 'Neopravdan'";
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
            else
            {
                try
                {
                    using (SqlConnection konekcija = new SqlConnection(constring))
                    {
                        konekcija.Open();
                        string comstring = "select * from izostanci where email_ucenika = '" + LoginUcenik.Email + "'";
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
}
