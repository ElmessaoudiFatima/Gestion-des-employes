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
    public partial class Supprimer_Employe : Form
    {
        public Supprimer_Employe()
        {
            InitializeComponent();
        }

        private void supprimer_Click(object sender, EventArgs e)
        {
            if (txtMatricule.Text == "")
            {
                labMessage.Text = "Veuillez saisir la matricule";
            }
            else
            {
                int matricule = int.Parse(txtMatricule.Text);

                // On crée un objet Employe avec uniquement la matricule
                Employe emp = new Employe();
                emp.Matricule = matricule;

                // On appelle la méthode de suppression
                emp.SupprimerEmploye();

                labMessage.Text = "L'employé est bien supprimé";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Accueil frm = new Accueil();
            frm.Show();
            this.Hide();
        }
    }
}
