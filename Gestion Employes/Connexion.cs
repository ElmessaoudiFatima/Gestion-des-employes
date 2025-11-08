using Microsoft.Data.SqlClient;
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
using System.Data.SqlTypes;

namespace Gestion_Employes
{
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
        }

        private void valider_Click(object sender, EventArgs e)
        {
            if (txtuser.Text == "" || txtpassword.Text == "")
            {
                messageErreur.Text = "Veuillez remplir tous les champs";
            }
            else
            {
                SqlConnection connection = new SqlConnection();
                connection.ConnectionString = "data source =HAWHAW\\SQLEXPRESS;initial catalog = Employe ;" +
                    "integrated security = True;TrustServerCertificate=True";
                String sql = "select * from connexion where utilisateur = '" + txtuser.Text + "' and password = '" + txtpassword.Text + "'";
                connection.Open();
                SqlCommand cmd = new SqlCommand(sql, connection);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Accueil frm = new Accueil();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    messageErreur.Text = "Veuillez remplir les bonnes informations";
                }

            }
        }
    }
}
