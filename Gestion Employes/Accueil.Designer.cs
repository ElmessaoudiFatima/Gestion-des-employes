namespace Gestion_Employes
{
    partial class Accueil
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            message = new Label();
            menuStrip1 = new MenuStrip();
            fichierToolStripMenuItem = new ToolStripMenuItem();
            ajouterToolStripMenuItem = new ToolStripMenuItem();
            modifierToolStripMenuItem = new ToolStripMenuItem();
            supprimerToolStripMenuItem = new ToolStripMenuItem();
            gridview = new DataGridView();
            Supprimer = new DataGridViewButtonColumn();
            Modifier = new DataGridViewButtonColumn();
            label1 = new Label();
            txtmarticule = new TextBox();
            rechercher = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridview).BeginInit();
            SuspendLayout();
            // 
            // message
            // 
            message.AutoSize = true;
            message.Location = new Point(296, 205);
            message.Name = "message";
            message.Size = new Size(0, 25);
            message.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fichierToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(984, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fichierToolStripMenuItem
            // 
            fichierToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ajouterToolStripMenuItem, modifierToolStripMenuItem, supprimerToolStripMenuItem });
            fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            fichierToolStripMenuItem.Size = new Size(97, 29);
            fichierToolStripMenuItem.Text = "Employe";
            fichierToolStripMenuItem.Click += fichierToolStripMenuItem_Click;
            // 
            // ajouterToolStripMenuItem
            // 
            ajouterToolStripMenuItem.Name = "ajouterToolStripMenuItem";
            ajouterToolStripMenuItem.Size = new Size(197, 34);
            ajouterToolStripMenuItem.Text = "Ajouter";
            ajouterToolStripMenuItem.Click += ajouterToolStripMenuItem_Click;
            // 
            // modifierToolStripMenuItem
            // 
            modifierToolStripMenuItem.Name = "modifierToolStripMenuItem";
            modifierToolStripMenuItem.Size = new Size(197, 34);
            modifierToolStripMenuItem.Text = "Modifier";
            modifierToolStripMenuItem.Click += modifierToolStripMenuItem_Click;
            // 
            // supprimerToolStripMenuItem
            // 
            supprimerToolStripMenuItem.Name = "supprimerToolStripMenuItem";
            supprimerToolStripMenuItem.Size = new Size(197, 34);
            supprimerToolStripMenuItem.Text = "Supprimer";
            supprimerToolStripMenuItem.Click += supprimerToolStripMenuItem_Click;
            // 
            // gridview
            // 
            gridview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridview.Columns.AddRange(new DataGridViewColumn[] { Supprimer, Modifier });
            gridview.Location = new Point(39, 115);
            gridview.Name = "gridview";
            gridview.RowHeadersWidth = 62;
            gridview.Size = new Size(916, 306);
            gridview.TabIndex = 2;
            gridview.CellContentClick += gridview_CellContentClick;
            // 
            // Supprimer
            // 
            Supprimer.HeaderText = "Supprimer";
            Supprimer.MinimumWidth = 8;
            Supprimer.Name = "Supprimer";
            Supprimer.Width = 150;
            // 
            // Modifier
            // 
            Modifier.HeaderText = "Modifier";
            Modifier.MinimumWidth = 8;
            Modifier.Name = "Modifier";
            Modifier.Width = 150;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(197, 60);
            label1.Name = "label1";
            label1.Size = new Size(142, 38);
            label1.TabIndex = 3;
            label1.Text = "Matricule";
            // 
            // txtmarticule
            // 
            txtmarticule.Font = new Font("Segoe UI", 14F);
            txtmarticule.Location = new Point(395, 53);
            txtmarticule.Name = "txtmarticule";
            txtmarticule.Size = new Size(219, 45);
            txtmarticule.TabIndex = 4;
            // 
            // rechercher
            // 
            rechercher.BackColor = SystemColors.ButtonFace;
            rechercher.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            rechercher.ForeColor = Color.Pink;
            rechercher.Location = new Point(711, 56);
            rechercher.Name = "rechercher";
            rechercher.Size = new Size(168, 42);
            rechercher.TabIndex = 5;
            rechercher.Text = "Rechercher";
            rechercher.UseVisualStyleBackColor = false;
            rechercher.Click += rechercher_Click;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 450);
            Controls.Add(rechercher);
            Controls.Add(txtmarticule);
            Controls.Add(label1);
            Controls.Add(gridview);
            Controls.Add(message);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Accueil";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label message;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fichierToolStripMenuItem;
        private ToolStripMenuItem ajouterToolStripMenuItem;
        private ToolStripMenuItem modifierToolStripMenuItem;
        private ToolStripMenuItem supprimerToolStripMenuItem;
        private DataGridView gridview;
        private Label label1;
        private TextBox txtmarticule;
        private Button rechercher;
        private DataGridViewButtonColumn Supprimer;
        private DataGridViewButtonColumn Modifier;
    }
}
