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
    public partial class LoginProfesor : Form
    {
        public static string Email { get; set; }
        string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";
        public LoginProfesor()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection konekcija = new SqlConnection(constring))
                {
                    string lozinka = "";
                    konekcija.Open();
                    string comstring = "select email, sifra from ucitelj where email = '" + textBox1.Text + "'";
                    SqlCommand komanda = new SqlCommand(comstring, konekcija);
                    SqlDataReader sdr = komanda.ExecuteReader();
                    while (sdr.Read())
                    {
                        Email = sdr[0].ToString();
                        lozinka = sdr[1].ToString();
                    }
                    if (Email == "")
                    {
                        MessageBox.Show("Email se ne nalazi u bazi ucitelja.");
                        return;
                    }
                    if (textBox2.Text != lozinka)
                    {
                        MessageBox.Show("Lozinka netacna.");
                        return;
                    }
                    ProfPocetna pocetna = new ProfPocetna();
                    pocetna.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoginProfesor_Load(object sender, EventArgs e)
        {

        }
    }
}
