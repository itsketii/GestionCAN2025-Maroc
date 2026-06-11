namespace SlnPjrCAN2025Maroc
{
    partial class FrmHotelListe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHotelListe));
            this.lvResultat = new System.Windows.Forms.ListView();
            this.HotelCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelNom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelStanding = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelVille = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelTel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.AdresseHotel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelEmail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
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
            this.lvResultat.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.HotelCode,
            this.HotelNom,
            this.HotelStanding,
            this.HotelVille,
            this.HotelTel,
            this.AdresseHotel,
            this.HotelEmail});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(12, 76);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(1205, 388);
            this.lvResultat.TabIndex = 35;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            // 
            // HotelCode
            // 
            this.HotelCode.Text = "Hotel ID";
            this.HotelCode.Width = 90;
            // 
            // HotelNom
            // 
            this.HotelNom.Text = "Nom de l\'hotel";
            this.HotelNom.Width = 180;
            // 
            // HotelStanding
            // 
            this.HotelStanding.Text = "Standing de l\'hotel";
            this.HotelStanding.Width = 145;
            // 
            // HotelVille
            // 
            this.HotelVille.Text = "Ville";
            this.HotelVille.Width = 150;
            // 
            // HotelTel
            // 
            this.HotelTel.Text = "Numero de telephone";
            this.HotelTel.Width = 170;
            // 
            // AdresseHotel
            // 
            this.AdresseHotel.DisplayIndex = 6;
            this.AdresseHotel.Text = "Adresse de l\'hotel";
            this.AdresseHotel.Width = 315;
            // 
            // HotelEmail
            // 
            this.HotelEmail.DisplayIndex = 5;
            this.HotelEmail.Text = "Email";
            this.HotelEmail.Width = 150;
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(946, 29);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(271, 26);
            this.txtRechNom.TabIndex = 34;
            // 
            // TxtResearchIn
            // 
            this.TxtResearchIn.AutoSize = true;
            this.TxtResearchIn.BackColor = System.Drawing.Color.White;
            this.TxtResearchIn.Location = new System.Drawing.Point(801, 32);
            this.TxtResearchIn.Name = "TxtResearchIn";
            this.TxtResearchIn.Size = new System.Drawing.Size(139, 20);
            this.TxtResearchIn.TabIndex = 33;
            this.TxtResearchIn.Text = "Rechercher dans :";
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(12, 26);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 29);
            this.BtnRefresh.TabIndex = 32;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // BtnQuitter
            // 
            this.BtnQuitter.Location = new System.Drawing.Point(1115, 483);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(102, 29);
            this.BtnQuitter.TabIndex = 40;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = true;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitter_Click);
            // 
            // BtnSupprimer
            // 
            this.BtnSupprimer.Location = new System.Drawing.Point(1005, 483);
            this.BtnSupprimer.Name = "BtnSupprimer";
            this.BtnSupprimer.Size = new System.Drawing.Size(104, 29);
            this.BtnSupprimer.TabIndex = 39;
            this.BtnSupprimer.Text = "Supprimer";
            this.BtnSupprimer.UseVisualStyleBackColor = true;
            this.BtnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // BtnConsulter
            // 
            this.BtnConsulter.Location = new System.Drawing.Point(886, 483);
            this.BtnConsulter.Name = "BtnConsulter";
            this.BtnConsulter.Size = new System.Drawing.Size(113, 29);
            this.BtnConsulter.TabIndex = 38;
            this.BtnConsulter.Text = "Consulter";
            this.BtnConsulter.UseVisualStyleBackColor = true;
            this.BtnConsulter.Click += new System.EventHandler(this.BtnConsulter_Click);
            // 
            // BtnModifier
            // 
            this.BtnModifier.Location = new System.Drawing.Point(794, 483);
            this.BtnModifier.Name = "BtnModifier";
            this.BtnModifier.Size = new System.Drawing.Size(86, 29);
            this.BtnModifier.TabIndex = 37;
            this.BtnModifier.Text = "Modifier";
            this.BtnModifier.UseVisualStyleBackColor = true;
            this.BtnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // BtnAjouter
            // 
            this.BtnAjouter.Location = new System.Drawing.Point(701, 483);
            this.BtnAjouter.Name = "BtnAjouter";
            this.BtnAjouter.Size = new System.Drawing.Size(87, 29);
            this.BtnAjouter.TabIndex = 36;
            this.BtnAjouter.Text = "Ajouter";
            this.BtnAjouter.UseVisualStyleBackColor = true;
            this.BtnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // lblNbre
            // 
            this.lblNbre.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lblNbre.Location = new System.Drawing.Point(8, 483);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(271, 29);
            this.lblNbre.TabIndex = 41;
            // 
            // FrmHotelListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1232, 524);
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
            this.Name = "FrmHotelListe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmHotelListe";
            this.Load += new System.EventHandler(this.FrmHotelListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader HotelCode;
        private System.Windows.Forms.ColumnHeader HotelNom;
        private System.Windows.Forms.ColumnHeader HotelStanding;
        private System.Windows.Forms.ColumnHeader HotelTel;
        private System.Windows.Forms.ColumnHeader AdresseHotel;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.Label TxtResearchIn;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnSupprimer;
        private System.Windows.Forms.Button BtnConsulter;
        private System.Windows.Forms.Button BtnModifier;
        private System.Windows.Forms.Button BtnAjouter;
        private System.Windows.Forms.ColumnHeader HotelVille;
        private System.Windows.Forms.ColumnHeader HotelEmail;
        private System.Windows.Forms.Label lblNbre;
    }
}