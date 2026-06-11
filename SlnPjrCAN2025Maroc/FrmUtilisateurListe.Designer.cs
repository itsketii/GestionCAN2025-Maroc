namespace SlnPjrCAN2025Maroc
{
    partial class FrmUtilisateurListe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUtilisateurListe));
            this.lvResultat = new System.Windows.Forms.ListView();
            this.UserCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserRole = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserEmail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserNom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserPrenom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserPreference = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UserMotDePasse = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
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
            this.lvResultat.BackColor = System.Drawing.Color.Brown;
            this.lvResultat.BackgroundImageTiled = true;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.UserCode,
            this.UserRole,
            this.UserEmail,
            this.UserNom,
            this.UserPrenom,
            this.UserPreference,
            this.UserMotDePasse});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(22, 44);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(1053, 388);
            this.lvResultat.TabIndex = 35;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            this.lvResultat.SelectedIndexChanged += new System.EventHandler(this.lvResultat_SelectedIndexChanged);
            // 
            // UserCode
            // 
            this.UserCode.Text = "User ID";
            this.UserCode.Width = 70;
            // 
            // UserRole
            // 
            this.UserRole.Text = "User role";
            this.UserRole.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.UserRole.Width = 150;
            // 
            // UserEmail
            // 
            this.UserEmail.Text = "User E-mail";
            this.UserEmail.Width = 245;
            // 
            // UserNom
            // 
            this.UserNom.Text = "User Nom";
            this.UserNom.Width = 150;
            // 
            // UserPrenom
            // 
            this.UserPrenom.Text = "User Prenom";
            this.UserPrenom.Width = 150;
            // 
            // UserPreference
            // 
            this.UserPreference.Text = "User preference";
            this.UserPreference.Width = 130;
            // 
            // UserMotDePasse
            // 
            this.UserMotDePasse.Text = "User mot de passe";
            this.UserMotDePasse.Width = 150;
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(804, 9);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(271, 26);
            this.txtRechNom.TabIndex = 34;
            // 
            // TxtResearchIn
            // 
            this.TxtResearchIn.AutoSize = true;
            this.TxtResearchIn.BackColor = System.Drawing.Color.White;
            this.TxtResearchIn.Location = new System.Drawing.Point(659, 12);
            this.TxtResearchIn.Name = "TxtResearchIn";
            this.TxtResearchIn.Size = new System.Drawing.Size(139, 20);
            this.TxtResearchIn.TabIndex = 33;
            this.TxtResearchIn.Text = "Rechercher dans :";
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(22, 9);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 29);
            this.BtnRefresh.TabIndex = 32;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            this.BtnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // BtnQuitter
            // 
            this.BtnQuitter.Location = new System.Drawing.Point(973, 451);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(102, 29);
            this.BtnQuitter.TabIndex = 40;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = true;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitter_Click);
            // 
            // BtnSupprimer
            // 
            this.BtnSupprimer.Location = new System.Drawing.Point(863, 451);
            this.BtnSupprimer.Name = "BtnSupprimer";
            this.BtnSupprimer.Size = new System.Drawing.Size(104, 29);
            this.BtnSupprimer.TabIndex = 39;
            this.BtnSupprimer.Text = "Supprimer";
            this.BtnSupprimer.UseVisualStyleBackColor = true;
            this.BtnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // BtnConsulter
            // 
            this.BtnConsulter.Location = new System.Drawing.Point(744, 451);
            this.BtnConsulter.Name = "BtnConsulter";
            this.BtnConsulter.Size = new System.Drawing.Size(113, 29);
            this.BtnConsulter.TabIndex = 38;
            this.BtnConsulter.Text = "Consulter";
            this.BtnConsulter.UseVisualStyleBackColor = true;
            this.BtnConsulter.Click += new System.EventHandler(this.BtnConsulter_Click);
            // 
            // BtnModifier
            // 
            this.BtnModifier.Location = new System.Drawing.Point(652, 451);
            this.BtnModifier.Name = "BtnModifier";
            this.BtnModifier.Size = new System.Drawing.Size(86, 29);
            this.BtnModifier.TabIndex = 37;
            this.BtnModifier.Text = "Modifier";
            this.BtnModifier.UseVisualStyleBackColor = true;
            this.BtnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // BtnAjouter
            // 
            this.BtnAjouter.Location = new System.Drawing.Point(559, 451);
            this.BtnAjouter.Name = "BtnAjouter";
            this.BtnAjouter.Size = new System.Drawing.Size(87, 29);
            this.BtnAjouter.TabIndex = 36;
            this.BtnAjouter.Text = "Ajouter";
            this.BtnAjouter.UseVisualStyleBackColor = true;
            this.BtnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // lblNbre
            // 
            this.lblNbre.BackColor = System.Drawing.Color.White;
            this.lblNbre.Location = new System.Drawing.Point(18, 451);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(226, 29);
            this.lblNbre.TabIndex = 41;
            this.lblNbre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmUtilisateurListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1096, 492);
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
            this.Name = "FrmUtilisateurListe";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmUtilisateurListe";
            this.Load += new System.EventHandler(this.FrmUtilisateurListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader UserCode;
        private System.Windows.Forms.ColumnHeader UserRole;
        private System.Windows.Forms.ColumnHeader UserEmail;
        private System.Windows.Forms.ColumnHeader UserPreference;
        private System.Windows.Forms.ColumnHeader UserNom;
        private System.Windows.Forms.ColumnHeader UserMotDePasse;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.Label TxtResearchIn;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnSupprimer;
        private System.Windows.Forms.Button BtnConsulter;
        private System.Windows.Forms.Button BtnModifier;
        private System.Windows.Forms.Button BtnAjouter;
        private System.Windows.Forms.ColumnHeader UserPrenom;
        private System.Windows.Forms.Label lblNbre;
    }
}