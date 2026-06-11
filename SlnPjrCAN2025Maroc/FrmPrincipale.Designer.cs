namespace SlnPjrCAN2025Maroc
{
    partial class FrmPrincipale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipale));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fichierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imprimerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sauvegarderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fermerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.gestionEncadreurToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionHotelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionJoueurToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionNationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionUtilisateurToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestionSejourToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Brown;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fichierToolStripMenuItem,
            this.gestionToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(595, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fichierToolStripMenuItem
            // 
            this.fichierToolStripMenuItem.BackColor = System.Drawing.Color.Maroon;
            this.fichierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.imprimerToolStripMenuItem,
            this.sauvegarderToolStripMenuItem,
            this.fermerToolStripMenuItem,
            this.quitterToolStripMenuItem});
            this.fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            this.fichierToolStripMenuItem.Size = new System.Drawing.Size(91, 29);
            this.fichierToolStripMenuItem.Text = "FICHIER";
            // 
            // imprimerToolStripMenuItem
            // 
            this.imprimerToolStripMenuItem.BackColor = System.Drawing.Color.Brown;
            this.imprimerToolStripMenuItem.Name = "imprimerToolStripMenuItem";
            this.imprimerToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.imprimerToolStripMenuItem.Text = "Imprimer";
            // 
            // sauvegarderToolStripMenuItem
            // 
            this.sauvegarderToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.sauvegarderToolStripMenuItem.Name = "sauvegarderToolStripMenuItem";
            this.sauvegarderToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.sauvegarderToolStripMenuItem.Text = "Sauvegarder";
            // 
            // fermerToolStripMenuItem
            // 
            this.fermerToolStripMenuItem.BackColor = System.Drawing.Color.Brown;
            this.fermerToolStripMenuItem.Name = "fermerToolStripMenuItem";
            this.fermerToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.fermerToolStripMenuItem.Text = "Fermer";
            this.fermerToolStripMenuItem.Click += new System.EventHandler(this.fermerToolStripMenuItem_Click);
            // 
            // quitterToolStripMenuItem
            // 
            this.quitterToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.quitterToolStripMenuItem.Name = "quitterToolStripMenuItem";
            this.quitterToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.quitterToolStripMenuItem.Text = "Quitter";
            this.quitterToolStripMenuItem.Click += new System.EventHandler(this.quitterToolStripMenuItem_Click);
            // 
            // gestionToolStripMenuItem
            // 
            this.gestionToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.gestionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.gestionEncadreurToolStripMenuItem,
            this.gestionHotelToolStripMenuItem,
            this.gestionJoueurToolStripMenuItem,
            this.gestionNationToolStripMenuItem,
            this.gestionSejourToolStripMenuItem,
            this.gestionUtilisateurToolStripMenuItem});
            this.gestionToolStripMenuItem.Name = "gestionToolStripMenuItem";
            this.gestionToolStripMenuItem.Size = new System.Drawing.Size(100, 29);
            this.gestionToolStripMenuItem.Text = "GESTION";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(267, 6);
            // 
            // gestionEncadreurToolStripMenuItem
            // 
            this.gestionEncadreurToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.gestionEncadreurToolStripMenuItem.Name = "gestionEncadreurToolStripMenuItem";
            this.gestionEncadreurToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionEncadreurToolStripMenuItem.Text = "Gestion Encadreur";
            this.gestionEncadreurToolStripMenuItem.Click += new System.EventHandler(this.gestionEncadreurToolStripMenuItem_Click);
            // 
            // gestionHotelToolStripMenuItem
            // 
            this.gestionHotelToolStripMenuItem.BackColor = System.Drawing.Color.Firebrick;
            this.gestionHotelToolStripMenuItem.Name = "gestionHotelToolStripMenuItem";
            this.gestionHotelToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionHotelToolStripMenuItem.Text = "Gestion Hotel";
            this.gestionHotelToolStripMenuItem.Click += new System.EventHandler(this.gestionHotelToolStripMenuItem_Click);
            // 
            // gestionJoueurToolStripMenuItem
            // 
            this.gestionJoueurToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.gestionJoueurToolStripMenuItem.Name = "gestionJoueurToolStripMenuItem";
            this.gestionJoueurToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionJoueurToolStripMenuItem.Text = "Gestion Joueur";
            this.gestionJoueurToolStripMenuItem.Click += new System.EventHandler(this.gestionJoueurToolStripMenuItem_Click);
            // 
            // gestionNationToolStripMenuItem
            // 
            this.gestionNationToolStripMenuItem.BackColor = System.Drawing.Color.Brown;
            this.gestionNationToolStripMenuItem.Name = "gestionNationToolStripMenuItem";
            this.gestionNationToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionNationToolStripMenuItem.Text = "Gestion Nation";
            this.gestionNationToolStripMenuItem.Click += new System.EventHandler(this.gestionNationToolStripMenuItem_Click);
            // 
            // gestionUtilisateurToolStripMenuItem
            // 
            this.gestionUtilisateurToolStripMenuItem.BackColor = System.Drawing.Color.Brown;
            this.gestionUtilisateurToolStripMenuItem.Name = "gestionUtilisateurToolStripMenuItem";
            this.gestionUtilisateurToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionUtilisateurToolStripMenuItem.Text = "Gestion Utilisateur";
            this.gestionUtilisateurToolStripMenuItem.Click += new System.EventHandler(this.gestionUtilisateurToolStripMenuItem_Click);
            // 
            // gestionSejourToolStripMenuItem
            // 
            this.gestionSejourToolStripMenuItem.BackColor = System.Drawing.Color.DarkGreen;
            this.gestionSejourToolStripMenuItem.Name = "gestionSejourToolStripMenuItem";
            this.gestionSejourToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.gestionSejourToolStripMenuItem.Text = "Gestion Sejour";
            this.gestionSejourToolStripMenuItem.Click += new System.EventHandler(this.gestionSejourToolStripMenuItem_Click);
            // 
            // FrmPrincipale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(595, 376);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmPrincipale";
            this.Text = "FrmPrincipale";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPrincipale_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem imprimerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionHotelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionJoueurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionNationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionEncadreurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionUtilisateurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sauvegarderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fermerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gestionSejourToolStripMenuItem;
    }
}