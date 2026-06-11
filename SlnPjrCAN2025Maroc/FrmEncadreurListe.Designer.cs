namespace SlnPjrCAN2025Maroc
{
    partial class FrmEncadreurListe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEncadreurListe));
            this.lvResultat = new System.Windows.Forms.ListView();
            this.EncadreurCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NomEncadreur = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PrenomEncadreur = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationalitéEncadreur = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RoleEncadreur = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtRechNom = new System.Windows.Forms.TextBox();
            this.TxtResearchIn = new System.Windows.Forms.Label();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.BtnQuitter = new System.Windows.Forms.Button();
            this.BtnSupprimer = new System.Windows.Forms.Button();
            this.BtnConsulter = new System.Windows.Forms.Button();
            this.BtnModifier = new System.Windows.Forms.Button();
            this.BtnAjouter = new System.Windows.Forms.Button();
            this.lblNbre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvResultat
            // 
            this.lvResultat.BackColor = System.Drawing.Color.DarkGreen;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EncadreurCode,
            this.NomEncadreur,
            this.PrenomEncadreur,
            this.NationalitéEncadreur,
            this.RoleEncadreur,
            this.NationCode});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(74, 78);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(884, 388);
            this.lvResultat.TabIndex = 44;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            // 
            // EncadreurCode
            // 
            this.EncadreurCode.Text = "Encadreur ID";
            this.EncadreurCode.Width = 110;
            // 
            // NomEncadreur
            // 
            this.NomEncadreur.Text = "Nom de l\'encadreur";
            this.NomEncadreur.Width = 150;
            // 
            // PrenomEncadreur
            // 
            this.PrenomEncadreur.Text = "Prenom de l\'encadreur";
            this.PrenomEncadreur.Width = 175;
            // 
            // NationalitéEncadreur
            // 
            this.NationalitéEncadreur.Text = "Nationalité de l\'encadreur";
            this.NationalitéEncadreur.Width = 195;
            // 
            // RoleEncadreur
            // 
            this.RoleEncadreur.Text = "Role de l\'encadreur";
            this.RoleEncadreur.Width = 150;
            // 
            // NationCode
            // 
            this.NationCode.Text = "Nation code";
            this.NationCode.Width = 100;
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(746, 26);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(271, 26);
            this.txtRechNom.TabIndex = 43;
            this.txtRechNom.TextChanged += new System.EventHandler(this.txtRechNom_TextChanged);
            // 
            // TxtResearchIn
            // 
            this.TxtResearchIn.AutoSize = true;
            this.TxtResearchIn.BackColor = System.Drawing.Color.White;
            this.TxtResearchIn.Location = new System.Drawing.Point(601, 32);
            this.TxtResearchIn.Name = "TxtResearchIn";
            this.TxtResearchIn.Size = new System.Drawing.Size(139, 20);
            this.TxtResearchIn.TabIndex = 42;
            this.TxtResearchIn.Text = "Rechercher dans :";
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(12, 26);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 29);
            this.BtnRefresh.TabIndex = 41;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // BtnQuitter
            // 
            this.BtnQuitter.Location = new System.Drawing.Point(915, 493);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(102, 29);
            this.BtnQuitter.TabIndex = 49;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = true;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitter_Click);
            // 
            // BtnSupprimer
            // 
            this.BtnSupprimer.Location = new System.Drawing.Point(805, 493);
            this.BtnSupprimer.Name = "BtnSupprimer";
            this.BtnSupprimer.Size = new System.Drawing.Size(104, 29);
            this.BtnSupprimer.TabIndex = 48;
            this.BtnSupprimer.Text = "Supprimer";
            this.BtnSupprimer.UseVisualStyleBackColor = true;
            this.BtnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // BtnConsulter
            // 
            this.BtnConsulter.Location = new System.Drawing.Point(686, 493);
            this.BtnConsulter.Name = "BtnConsulter";
            this.BtnConsulter.Size = new System.Drawing.Size(113, 29);
            this.BtnConsulter.TabIndex = 47;
            this.BtnConsulter.Text = "Consulter";
            this.BtnConsulter.UseVisualStyleBackColor = true;
            this.BtnConsulter.Click += new System.EventHandler(this.BtnConsulter_Click);
            // 
            // BtnModifier
            // 
            this.BtnModifier.Location = new System.Drawing.Point(594, 493);
            this.BtnModifier.Name = "BtnModifier";
            this.BtnModifier.Size = new System.Drawing.Size(86, 29);
            this.BtnModifier.TabIndex = 46;
            this.BtnModifier.Text = "Modifier";
            this.BtnModifier.UseVisualStyleBackColor = true;
            this.BtnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // BtnAjouter
            // 
            this.BtnAjouter.Location = new System.Drawing.Point(501, 493);
            this.BtnAjouter.Name = "BtnAjouter";
            this.BtnAjouter.Size = new System.Drawing.Size(87, 29);
            this.BtnAjouter.TabIndex = 45;
            this.BtnAjouter.Text = "Ajouter";
            this.BtnAjouter.UseVisualStyleBackColor = true;
            this.BtnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // lblNbre
            // 
            this.lblNbre.BackColor = System.Drawing.Color.White;
            this.lblNbre.Location = new System.Drawing.Point(8, 494);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(271, 28);
            this.lblNbre.TabIndex = 50;
            this.lblNbre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmEncadreurListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGreen;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1029, 534);
            this.Controls.Add(this.lblNbre);
            this.Controls.Add(this.lvResultat);
            this.Controls.Add(this.txtRechNom);
            this.Controls.Add(this.TxtResearchIn);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.BtnQuitter);
            this.Controls.Add(this.BtnSupprimer);
            this.Controls.Add(this.BtnConsulter);
            this.Controls.Add(this.BtnModifier);
            this.Controls.Add(this.BtnAjouter);
            this.Name = "FrmEncadreurListe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmEncadreurListe";
            this.Load += new System.EventHandler(this.FrmEncadreurListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader EncadreurCode;
        private System.Windows.Forms.ColumnHeader NomEncadreur;
        private System.Windows.Forms.ColumnHeader PrenomEncadreur;
        private System.Windows.Forms.ColumnHeader RoleEncadreur;
        private System.Windows.Forms.ColumnHeader NationalitéEncadreur;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.Label TxtResearchIn;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnSupprimer;
        private System.Windows.Forms.Button BtnConsulter;
        private System.Windows.Forms.Button BtnModifier;
        private System.Windows.Forms.Button BtnAjouter;
        private System.Windows.Forms.ColumnHeader NationCode;
        private System.Windows.Forms.Label lblNbre;
    }
}