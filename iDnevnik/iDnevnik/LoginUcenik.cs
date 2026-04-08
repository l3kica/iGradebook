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
    public partial class LoginUcenik : Form
    {
        public string constring = @"Data Source=DESKTOP-TD8FOC6;Initial Catalog=iDnevnik;Integrated Security=True";
        public static string Email { get; set; }
        public LoginUcenik()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using(SqlConnection konekcija = new SqlConnection(constring))
                {
                    string lozinka = "";
                    konekcija.Open();
                    string comstring = "select email, sifra from ucenik where email = '" + textBox1.Text + "'";
                    SqlCommand komanda = new SqlCommand(comstring,konekcija);
                    SqlDataReader sdr = komanda.ExecuteReader();
                    while(sdr.Read())
                    {
                        Email = sdr[0].ToString();
                        lozinka = sdr[1].ToString();
                    }
                    if(Email == "")
                    {
                        MessageBox.Show("Email se ne nalazi u bazi ucenika.");
                        return;
                    }
                    if(textBox2.Text != lozinka)
                    {
                        MessageBox.Show("Lozinka netacna.");
                        return;
                    }
                    UcenikPocetna pocetna = new UcenikPocetna();
                    pocetna.ShowDialog();
                    this.Close(); 
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoginUcenik_Load(object sender, EventArgs e)
        {

        }
    }
}
