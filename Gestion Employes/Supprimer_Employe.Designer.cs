namespace Gestion_Employes
{
    partial class Supprimer_Employe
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
            txtMatricule = new TextBox();
            supprimer = new Button();
            labMessage = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(239, 189);
            label1.Name = "label1";
            label1.Size = new Size(142, 38);
            label1.TabIndex = 0;
            label1.Text = "Matricule";
            // 
            // txtMatricule
            // 
            txtMatricule.Font = new Font("Segoe UI", 14F);
            txtMatricule.Location = new Point(409, 182);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(163, 45);
            txtMatricule.TabIndex = 1;
            // 
            // supprimer
            // 
            supprimer.BackColor = SystemColors.ButtonFace;
            supprimer.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            supprimer.ForeColor = Color.Pink;
            supprimer.Location = new Point(239, 251);
            supprimer.Name = "supprimer";
            supprimer.Size = new Size(167, 54);
            supprimer.TabIndex = 2;
            supprimer.Text = "Supprimer";
            supprimer.UseVisualStyleBackColor = false;
            supprimer.Click += supprimer_Click;
            // 
            // labMessage
            // 
            labMessage.AutoSize = true;
            labMessage.Location = new Point(334, 329);
            labMessage.Name = "labMessage";
            labMessage.Size = new Size(0, 25);
            labMessage.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button1.ForeColor = Color.Pink;
            button1.Location = new Point(431, 251);
            button1.Name = "button1";
            button1.Size = new Size(126, 54);
            button1.TabIndex = 4;
            button1.Text = "Retour";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Supprimer_Employe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(labMessage);
            Controls.Add(supprimer);
            Controls.Add(txtMatricule);
            Controls.Add(label1);
            Name = "Supprimer_Employe";
            Text = "Supprimer_Employe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMatricule;
        private Button supprimer;
        private Label labMessage;
        private Button button1;
    }
}