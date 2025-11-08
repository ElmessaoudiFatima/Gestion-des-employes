namespace Gestion_Employes
{
    partial class Ajouter_Employe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            matricule = new Label();
            nom = new Label();
            label3 = new Label();
            label4 = new Label();
            txtVille = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            txtMatricule = new TextBox();
            enregistrer = new Button();
            labMessage = new Label();
            retour = new Button();
            SuspendLayout();
            // 
            // matricule
            // 
            matricule.AutoSize = true;
            matricule.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            matricule.ForeColor = SystemColors.InactiveCaptionText;
            matricule.Location = new Point(157, 80);
            matricule.Name = "matricule";
            matricule.Size = new Size(142, 38);
            matricule.TabIndex = 0;
            matricule.Text = "Matricule";
            // 
            // nom
            // 
            nom.AutoSize = true;
            nom.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            nom.Location = new Point(157, 145);
            nom.Name = "nom";
            nom.Size = new Size(82, 38);
            nom.TabIndex = 1;
            nom.Text = "Nom";
            nom.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.Location = new Point(157, 209);
            label3.Name = "label3";
            label3.Size = new Size(120, 38);
            label3.TabIndex = 2;
            label3.Text = "Prénom";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.Location = new Point(157, 274);
            label4.Name = "label4";
            label4.Size = new Size(75, 38);
            label4.TabIndex = 3;
            label4.Text = "Ville";
            // 
            // txtVille
            // 
            txtVille.Font = new Font("Segoe UI", 14F);
            txtVille.Location = new Point(320, 268);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(196, 45);
            txtVille.TabIndex = 4;
            // 
            // txtPrenom
            // 
            txtPrenom.Font = new Font("Segoe UI", 14F);
            txtPrenom.Location = new Point(320, 203);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(196, 45);
            txtPrenom.TabIndex = 5;
            // 
            // txtNom
            // 
            txtNom.Font = new Font("Segoe UI", 14F);
            txtNom.Location = new Point(320, 139);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(196, 45);
            txtNom.TabIndex = 6;
            // 
            // txtMatricule
            // 
            txtMatricule.Font = new Font("Segoe UI", 14F);
            txtMatricule.Location = new Point(320, 74);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(196, 45);
            txtMatricule.TabIndex = 7;
            // 
            // enregistrer
            // 
            enregistrer.BackColor = SystemColors.ButtonFace;
            enregistrer.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            enregistrer.ForeColor = Color.Pink;
            enregistrer.Location = new Point(215, 331);
            enregistrer.Name = "enregistrer";
            enregistrer.Size = new Size(174, 49);
            enregistrer.TabIndex = 8;
            enregistrer.Text = "Enregistrer";
            enregistrer.UseVisualStyleBackColor = false;
            enregistrer.Click += enregistrer_Click;
            // 
            // labMessage
            // 
            labMessage.AutoSize = true;
            labMessage.Location = new Point(303, 398);
            labMessage.Name = "labMessage";
            labMessage.Size = new Size(0, 25);
            labMessage.TabIndex = 9;
            // 
            // retour
            // 
            retour.BackColor = SystemColors.ButtonFace;
            retour.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            retour.ForeColor = Color.Pink;
            retour.Location = new Point(428, 331);
            retour.Name = "retour";
            retour.Size = new Size(134, 49);
            retour.TabIndex = 10;
            retour.Text = "Retour";
            retour.UseVisualStyleBackColor = false;
            retour.Click += retour_Click;
            // 
            // Ajouter_Employe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(retour);
            Controls.Add(labMessage);
            Controls.Add(enregistrer);
            Controls.Add(txtMatricule);
            Controls.Add(txtNom);
            Controls.Add(txtPrenom);
            Controls.Add(txtVille);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(nom);
            Controls.Add(matricule);
            Name = "Ajouter_Employe";
            Text = "Ajouter_Employe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label matricule;
        private Label nom;
        private Label label3;
        private Label label4;
        private TextBox txtVille;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private TextBox txtMatricule;
        private Button enregistrer;
        private Label labMessage;
        private Button retour;
    }
}