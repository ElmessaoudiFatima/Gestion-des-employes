namespace Gestion_Employes
{
    partial class Modifier_Employe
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
            chercher = new Button();
            label = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            labmessage = new Label();
            modifier = new Button();
            button2 = new Button();
            txtmatricule = new TextBox();
            txtnom = new TextBox();
            txtprenom = new TextBox();
            txtville = new TextBox();
            SuspendLayout();
            // 
            // chercher
            // 
            chercher.BackColor = SystemColors.ButtonFace;
            chercher.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            chercher.ForeColor = Color.Pink;
            chercher.Location = new Point(564, 92);
            chercher.Name = "chercher";
            chercher.Size = new Size(160, 52);
            chercher.TabIndex = 0;
            chercher.Text = "Chercher";
            chercher.UseVisualStyleBackColor = false;
            chercher.Click += chercher_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label.Location = new Point(195, 99);
            label.Name = "label";
            label.Size = new Size(142, 38);
            label.TabIndex = 1;
            label.Text = "Matricule";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.Location = new Point(195, 151);
            label2.Name = "label2";
            label2.Size = new Size(82, 38);
            label2.TabIndex = 2;
            label2.Text = "Nom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.Location = new Point(195, 205);
            label3.Name = "label3";
            label3.Size = new Size(120, 38);
            label3.TabIndex = 3;
            label3.Text = "Prenom";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.Location = new Point(195, 256);
            label4.Name = "label4";
            label4.Size = new Size(75, 38);
            label4.TabIndex = 4;
            label4.Text = "Ville";
            label4.Click += label4_Click;
            // 
            // labmessage
            // 
            labmessage.AutoSize = true;
            labmessage.Location = new Point(345, 396);
            labmessage.Name = "labmessage";
            labmessage.Size = new Size(0, 25);
            labmessage.TabIndex = 5;
            // 
            // modifier
            // 
            modifier.BackColor = SystemColors.ButtonFace;
            modifier.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            modifier.ForeColor = Color.Pink;
            modifier.Location = new Point(236, 329);
            modifier.Name = "modifier";
            modifier.Size = new Size(142, 46);
            modifier.TabIndex = 6;
            modifier.Text = "Modifier";
            modifier.UseVisualStyleBackColor = false;
            modifier.Click += modifier_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ButtonFace;
            button2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button2.ForeColor = Color.Pink;
            button2.Location = new Point(418, 329);
            button2.Name = "button2";
            button2.Size = new Size(128, 46);
            button2.TabIndex = 7;
            button2.Text = "Retour";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtmatricule
            // 
            txtmatricule.Font = new Font("Segoe UI", 14F);
            txtmatricule.Location = new Point(345, 96);
            txtmatricule.Name = "txtmatricule";
            txtmatricule.Size = new Size(185, 45);
            txtmatricule.TabIndex = 8;
            // 
            // txtnom
            // 
            txtnom.Font = new Font("Segoe UI", 14F);
            txtnom.Location = new Point(345, 145);
            txtnom.Name = "txtnom";
            txtnom.Size = new Size(185, 45);
            txtnom.TabIndex = 9;
            // 
            // txtprenom
            // 
            txtprenom.Font = new Font("Segoe UI", 14F);
            txtprenom.Location = new Point(345, 199);
            txtprenom.Name = "txtprenom";
            txtprenom.Size = new Size(185, 45);
            txtprenom.TabIndex = 10;
            // 
            // txtville
            // 
            txtville.Font = new Font("Segoe UI", 14F);
            txtville.Location = new Point(345, 253);
            txtville.Name = "txtville";
            txtville.Size = new Size(185, 45);
            txtville.TabIndex = 11;
            // 
            // Modifier_Employe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtville);
            Controls.Add(txtprenom);
            Controls.Add(txtnom);
            Controls.Add(txtmatricule);
            Controls.Add(button2);
            Controls.Add(modifier);
            Controls.Add(labmessage);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label);
            Controls.Add(chercher);
            Name = "Modifier_Employe";
            Text = "Modifier_Employe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button chercher;
        private Label label;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labmessage;
        private Button modifier;
        private Button button2;
        private TextBox txtmatricule;
        private TextBox txtnom;
        private TextBox txtprenom;
        private TextBox txtville;
    }
}