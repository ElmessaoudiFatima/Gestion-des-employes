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
    public partial class Ajouter_Employe : Form
    {
        public Ajouter_Employe()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void enregistrer_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "" || txtNom.Text == "" || txtPrenom.Text == "" || txtVille.Text == "")
            {
                labMessage.Text = "Veuillez remplir tous les champs";
            }
            else
            {
                // Création d’un objet Employe
                Employe emp = new Employe(
                    int.Parse(txtMatricule.Text),
                    txtNom.Text,
                    txtPrenom.Text,
                    txtVille.Text
                );

                // Appel de la méthode d’ajout
                emp.AjouterEmploye();

                // Message de confirmation
                labMessage.Text = "L'employé est bien ajouté";
            }
        }


        private void retour_Click(object sender, EventArgs e)
        {
            Accueil frm = new Accueil();
            frm.Show();
            this.Hide();
        }
    }
}
