namespace SlnPjrCAN2025Maroc
{
    partial class FrmJoueurListe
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
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.TxtResearchIn = new System.Windows.Forms.Label();
            this.txtRechNom = new System.Windows.Forms.TextBox();
            this.lvResultat = new System.Windows.Forms.ListView();
            this.JoueurCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JoueurNom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JoueurPrenom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JoueurDateNais = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JoueurPoste = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.JoueurClubActu = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NumMaillotJoueur = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BtnQuitter = new System.Windows.Forms.Button();
            this.BtnSupprimer = new System.Windows.Forms.Button();
            this.BtnConsulter = new System.Windows.Forms.Button();
            this.BtnModifier = new System.Windows.Forms.Button();
            this.BtnAjouter = new System.Windows.Forms.Button();
            this.lblNbre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(21, 14);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 29);
            this.BtnRefresh.TabIndex = 0;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // TxtResearchIn
            // 
            this.TxtResearchIn.AutoSize = true;
            this.TxtResearchIn.BackColor = System.Drawing.Color.White;
            this.TxtResearchIn.Location = new System.Drawing.Point(580, 20);
            this.TxtResearchIn.Name = "TxtResearchIn";
            this.TxtResearchIn.Size = new System.Drawing.Size(139, 20);
            this.TxtResearchIn.TabIndex = 24;
            this.TxtResearchIn.Text = "Rechercher dans :";
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(725, 17);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(271, 26);
            this.txtRechNom.TabIndex = 25;
            // 
            // lvResultat
            // 
            this.lvResultat.BackColor = System.Drawing.Color.SandyBrown;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.JoueurCode,
            this.JoueurNom,
            this.JoueurPrenom,
            this.JoueurDateNais,
            this.JoueurPoste,
            this.JoueurClubActu,
            this.NumMaillotJoueur,
            this.NationCode});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(21, 64);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(975, 388);
            this.lvResultat.TabIndex = 26;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            // 
            // JoueurCode
            // 
            this.JoueurCode.Text = "Joueur ID";
            this.JoueurCode.Width = 85;
            // 
            // JoueurNom
            // 
            this.JoueurNom.Text = "Nom du joueur";
            this.JoueurNom.Width = 120;
            // 
            // JoueurPrenom
            // 
            this.JoueurPrenom.Text = "Prenom du joueur";
            this.JoueurPrenom.Width = 145;
            // 
            // JoueurDateNais
            // 
            this.JoueurDateNais.Text = "Date de naissance";
            this.JoueurDateNais.Width = 150;
            // 
            // JoueurPoste
            // 
            this.JoueurPoste.Text = "Poste du joueur";
            this.JoueurPoste.Width = 125;
            // 
            // JoueurClubActu
            // 
            this.JoueurClubActu.Text = "Club actuel";
            this.JoueurClubActu.Width = 100;
            // 
            // NumMaillotJoueur
            // 
            this.NumMaillotJoueur.Text = "Numero de maillot";
            this.NumMaillotJoueur.Width = 145;
            // 
            // NationCode
            // 
            this.NationCode.Text = "Nation code";
            this.NationCode.Width = 100;
            // 
            // BtnQuitter
            // 
            this.BtnQuitter.Location = new System.Drawing.Point(894, 473);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(102, 29);
            this.BtnQuitter.TabIndex = 31;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = true;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitter_Click);
            // 
            // BtnSupprimer
            // 
            this.BtnSupprimer.Location = new System.Drawing.Point(784, 473);
            this.BtnSupprimer.Name = "BtnSupprimer";
            this.BtnSupprimer.Size = new System.Drawing.Size(104, 29);
            this.BtnSupprimer.TabIndex = 30;
            this.BtnSupprimer.Text = "Supprimer";
            this.BtnSupprimer.UseVisualStyleBackColor = true;
            this.BtnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // BtnConsulter
            // 
            this.BtnConsulter.Location = new System.Drawing.Point(665, 473);
            this.BtnConsulter.Name = "BtnConsulter";
            this.BtnConsulter.Size = new System.Drawing.Size(113, 29);
            this.BtnConsulter.TabIndex = 29;
            this.BtnConsulter.Text = "Consulter";
            this.BtnConsulter.UseVisualStyleBackColor = true;
            this.BtnConsulter.Click += new System.EventHandler(this.BtnConsulter_Click);
            // 
            // BtnModifier
            // 
            this.BtnModifier.Location = new System.Drawing.Point(573, 473);
            this.BtnModifier.Name = "BtnModifier";
            this.BtnModifier.Size = new System.Drawing.Size(86, 29);
            this.BtnModifier.TabIndex = 28;
            this.BtnModifier.Text = "Modifier";
            this.BtnModifier.UseVisualStyleBackColor = true;
            this.BtnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // BtnAjouter
            // 
            this.BtnAjouter.Location = new System.Drawing.Point(480, 473);
            this.BtnAjouter.Name = "BtnAjouter";
            this.BtnAjouter.Size = new System.Drawing.Size(87, 29);
            this.BtnAjouter.TabIndex = 27;
            this.BtnAjouter.Text = "Ajouter";
            this.BtnAjouter.UseVisualStyleBackColor = true;
            this.BtnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // lblNbre
            // 
            this.lblNbre.BackColor = System.Drawing.Color.SandyBrown;
            this.lblNbre.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblNbre.Location = new System.Drawing.Point(21, 473);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(210, 29);
            this.lblNbre.TabIndex = 32;
            this.lblNbre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmJoueurListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.ClientSize = new System.Drawing.Size(1021, 512);
            this.Controls.Add(this.lblNbre);
            this.Controls.Add(this.BtnQuitter);
            this.Controls.Add(this.BtnSupprimer);
            this.Controls.Add(this.BtnConsulter);
            this.Controls.Add(this.BtnModifier);
            this.Controls.Add(this.BtnAjouter);
            this.Controls.Add(this.lvResultat);
            this.Controls.Add(this.txtRechNom);
            this.Controls.Add(this.TxtResearchIn);
            this.Controls.Add(this.BtnRefresh);
            this.Name = "FrmJoueurListe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmJoueurListe";
            this.Load += new System.EventHandler(this.FrmJoueurListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Label TxtResearchIn;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader JoueurCode;
        private System.Windows.Forms.ColumnHeader JoueurNom;
        private System.Windows.Forms.ColumnHeader JoueurPrenom;
        private System.Windows.Forms.ColumnHeader JoueurDateNais;
        private System.Windows.Forms.ColumnHeader JoueurPoste;
        private System.Windows.Forms.ColumnHeader NumMaillotJoueur;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnSupprimer;
        private System.Windows.Forms.Button BtnConsulter;
        private System.Windows.Forms.Button BtnModifier;
        private System.Windows.Forms.Button BtnAjouter;
        private System.Windows.Forms.ColumnHeader JoueurClubActu;
        private System.Windows.Forms.ColumnHeader NationCode;
        private System.Windows.Forms.Label lblNbre;
    }
}