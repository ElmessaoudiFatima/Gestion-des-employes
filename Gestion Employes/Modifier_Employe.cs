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

namespace Gestion_Employes
{
    public partial class Modifier_Employe : Form
    {
        public Modifier_Employe()
        {
            InitializeComponent();
        }

        private void chercher_Click(object sender, EventArgs e)
        {
            if (txtmatricule.Text == "")
            {
                labmessage.Text = "Veuillez saisir la matricule";
            }
            else
            {
                Employe emp = new Employe();
                emp.Matricule = int.Parse(txtmatricule.Text);

                if (emp.ChercherEmploye())
                {
                    txtnom.Text = emp.Nom;
                    txtprenom.Text = emp.Prenom;
                    txtville.Text = emp.Ville;
                }
                else
                {
                    labmessage.Text = "Aucun employé trouvé.";
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Accueil frm = new Accueil();
            frm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void modifier_Click(object sender, EventArgs e)
        {
            if (txtmatricule.Text == "" || txtnom.Text == "" || txtprenom.Text == "" || txtville.Text == "")
            {
                labmessage.Text = "Veuillez remplir tous les champs";
            }
            else
            {
                Employe emp = new Employe(
                    int.Parse(txtmatricule.Text),
                    txtnom.Text,
                    txtprenom.Text,
                    txtville.Text
                );

                emp.ModifierEmploye();

                labmessage.Text = "L'employé est bien modifié";
            }
        }
    }
}
