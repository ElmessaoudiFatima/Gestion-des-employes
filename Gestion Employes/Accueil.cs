using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestion_Employes
{
    public partial class Accueil : Form
    {
        public Accueil()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection();
            connection.ConnectionString = "data source =HAWHAW\\SQLEXPRESS;initial catalog = Employe ;" +
                "integrated security = True;TrustServerCertificate=True";
            String sql = "select * from employes";
            connection.Open();
            SqlCommand cmd = new SqlCommand(sql, connection);
            SqlDataAdapter dp = new SqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            dp.Fill(dt);
            gridview.DataSource = dt;
        }

        private void fichierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ajouterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ajouter_Employe formAjouter = new Ajouter_Employe();
            formAjouter.Show();
            this.Hide();
        }

        private void supprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Supprimer_Employe formSupprimer = new Supprimer_Employe();
            formSupprimer.Show();
            this.Hide();
        }

        private void modifierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Modifier_Employe formModifier = new Modifier_Employe();
            formModifier.Show();
            this.Hide();
        }

        private void rechercher_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection();
            connection.ConnectionString = "data source =HAWHAW\\SQLEXPRESS;initial catalog = Employe ;" +
                "integrated security = True;TrustServerCertificate=True";
            String sql = "select * from employes where matricule=" + int.Parse(txtmarticule.Text) + "";
            connection.Open();
            SqlCommand cmd = new SqlCommand(sql, connection);
            SqlDataAdapter dp = new SqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            dp.Fill(dt);
            gridview.DataSource = dt;
        }

        private void gridview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vérifier si on a cliqué sur le bouton Supprimer
            if (e.RowIndex >= 0 && gridview.Columns[e.ColumnIndex].HeaderText == "Supprimer")
            {
                // Récupérer le matricule de la ligne
                string matricule = gridview.Rows[e.RowIndex].Cells["matricule"].Value.ToString();

                // Supprimer de la base de données
                SqlConnection connection = new SqlConnection();
                connection.ConnectionString = "data source =HAWHAW\\SQLEXPRESS;initial catalog = Employe ;" +
                            "integrated security = True;TrustServerCertificate=True";

                string sql = "delete from employes where matricule = @matricule";

                connection.Open();
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@matricule", matricule);
                cmd.ExecuteNonQuery();
                connection.Close();

                // Recharger les données
                Form1_Load(sender, e);
                
            }
            
            if (e.RowIndex >= 0 && gridview.Columns[e.ColumnIndex].HeaderText == "Modifier")
            {
                // Récupérer toutes les valeurs de la ligne
                string matricule = gridview.Rows[e.RowIndex].Cells["matricule"].Value?.ToString();
                string nom = gridview.Rows[e.RowIndex].Cells["nom"].Value?.ToString();
                string prenom = gridview.Rows[e.RowIndex].Cells["prenom"].Value?.ToString();
                string ville = gridview.Rows[e.RowIndex].Cells["ville"].Value?.ToString();

                // Vérifier que le matricule existe
                if (!string.IsNullOrEmpty(matricule))
                {
                    // Mettre à jour la base de données avec les nouvelles valeurs
                    SqlConnection connection = new SqlConnection();
                    connection.ConnectionString = "data source =HAWHAW\\SQLEXPRESS;initial catalog = Employe ;integrated security = True;TrustServerCertificate=True";

                    string sql = "UPDATE employes SET nom = @nom, prenom = @prenom, ville = @ville WHERE matricule = @matricule";

                    connection.Open();
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@ville", ville);
                    cmd.Parameters.AddWithValue("@matricule", matricule);

                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
    }
}
