namespace Gestion_Employes
{
    partial class Connexion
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
            label1 = new Label();
            label2 = new Label();
            txtuser = new TextBox();
            txtpassword = new TextBox();
            valider = new Button();
            messageErreur = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(204, 161);
            label1.Name = "label1";
            label1.Size = new Size(153, 38);
            label1.TabIndex = 0;
            label1.Text = "Utilisateur";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.Location = new Point(204, 244);
            label2.Name = "label2";
            label2.Size = new Size(191, 38);
            label2.TabIndex = 1;
            label2.Text = "Mot de passe";
            // 
            // txtuser
            // 
            txtuser.Font = new Font("Segoe UI", 14F);
            txtuser.Location = new Point(428, 154);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(171, 45);
            txtuser.TabIndex = 2;
            // 
            // txtpassword
            // 
            txtpassword.Font = new Font("Segoe UI", 14F);
            txtpassword.Location = new Point(428, 237);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(171, 45);
            txtpassword.TabIndex = 3;
            txtpassword.UseSystemPasswordChar = true;
            // 
            // valider
            // 
            valider.BackColor = SystemColors.ButtonFace;
            valider.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            valider.ForeColor = Color.Pink;
            valider.Location = new Point(335, 327);
            valider.Name = "valider";
            valider.Size = new Size(121, 47);
            valider.TabIndex = 4;
            valider.Text = "Valider";
            valider.UseVisualStyleBackColor = false;
            valider.Click += valider_Click;
            // 
            // messageErreur
            // 
            messageErreur.AutoSize = true;
            messageErreur.Location = new Point(335, 367);
            messageErreur.Name = "messageErreur";
            messageErreur.Size = new Size(0, 25);
            messageErreur.TabIndex = 5;
            // 
            // Connexion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(messageErreur);
            Controls.Add(valider);
            Controls.Add(txtpassword);
            Controls.Add(txtuser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Connexion";
            Text = "Connexion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtuser;
        private TextBox txtpassword;
        private Button valider;
        private Label messageErreur;
    }
}