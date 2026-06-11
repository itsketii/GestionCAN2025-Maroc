namespace SlnPjrCAN2025Maroc
{
    partial class FrmSejourListe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSejourListe));
            this.lvResultat = new System.Windows.Forms.ListView();
            this.SejourCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HotelCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SejourDateArrivée = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SejourDateDepart = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblNbre = new System.Windows.Forms.Label();
            this.txtRechNom = new System.Windows.Forms.TextBox();
            this.TxtResearchIn = new System.Windows.Forms.Label();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.BtnQuitter = new System.Windows.Forms.Button();
            this.BtnSupprimer = new System.Windows.Forms.Button();
            this.BtnConsulter = new System.Windows.Forms.Button();
            this.BtnModifier = new System.Windows.Forms.Button();
            this.BtnAjouter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lvResultat
            // 
            this.lvResultat.BackColor = System.Drawing.Color.RosyBrown;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.SejourCode,
            this.HotelCode,
            this.NationCode,
            this.SejourDateArrivée,
            this.SejourDateDepart});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(12, 67);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(828, 388);
            this.lvResultat.TabIndex = 54;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            // 
            // SejourCode
            // 
            this.SejourCode.Text = "Sejour ID";
            this.SejourCode.Width = 80;
            // 
            // HotelCode
            // 
            this.HotelCode.Text = "Hotel ID";
            this.HotelCode.Width = 80;
            // 
            // NationCode
            // 
            this.NationCode.Text = "Nation ID";
            this.NationCode.Width = 80;
            // 
            // SejourDateArrivée
            // 
            this.SejourDateArrivée.Text = "Date d\'arrivée";
            this.SejourDateArrivée.Width = 150;
            // 
            // SejourDateDepart
            // 
            this.SejourDateDepart.Text = "Date de depart";
            this.SejourDateDepart.Width = 150;
            // 
            // lblNbre
            // 
            this.lblNbre.BackColor = System.Drawing.Color.RosyBrown;
            this.lblNbre.Location = new System.Drawing.Point(8, 488);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(250, 26);
            this.lblNbre.TabIndex = 60;
            this.lblNbre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(153, 12);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(250, 26);
            this.txtRechNom.TabIndex = 53;
            // 
            // TxtResearchIn
            // 
            this.TxtResearchIn.AutoSize = true;
            this.TxtResearchIn.BackColor = System.Drawing.Color.White;
            this.TxtResearchIn.Location = new System.Drawing.Point(8, 18);
            this.TxtResearchIn.Name = "TxtResearchIn";
            this.TxtResearchIn.Size = new System.Drawing.Size(139, 20);
            this.TxtResearchIn.TabIndex = 52;
            this.TxtResearchIn.Text = "Rechercher dans :";
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(735, 12);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 26);
            this.BtnRefresh.TabIndex = 51;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // BtnQuitter
            // 
            this.BtnQuitter.Location = new System.Drawing.Point(735, 487);
            this.BtnQuitter.Name = "BtnQuitter";
            this.BtnQuitter.Size = new System.Drawing.Size(102, 29);
            this.BtnQuitter.TabIndex = 59;
            this.BtnQuitter.Text = "Quitter";
            this.BtnQuitter.UseVisualStyleBackColor = true;
            this.BtnQuitter.Click += new System.EventHandler(this.BtnQuitter_Click);
            // 
            // BtnSupprimer
            // 
            this.BtnSupprimer.Location = new System.Drawing.Point(628, 491);
            this.BtnSupprimer.Name = "BtnSupprimer";
            this.BtnSupprimer.Size = new System.Drawing.Size(104, 26);
            this.BtnSupprimer.TabIndex = 58;
            this.BtnSupprimer.Text = "Supprimer";
            this.BtnSupprimer.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnSupprimer.UseVisualStyleBackColor = true;
            this.BtnSupprimer.Click += new System.EventHandler(this.BtnSupprimer_Click);
            // 
            // BtnConsulter
            // 
            this.BtnConsulter.Location = new System.Drawing.Point(509, 488);
            this.BtnConsulter.Name = "BtnConsulter";
            this.BtnConsulter.Size = new System.Drawing.Size(113, 29);
            this.BtnConsulter.TabIndex = 57;
            this.BtnConsulter.Text = "Consulter";
            this.BtnConsulter.UseVisualStyleBackColor = true;
            this.BtnConsulter.Click += new System.EventHandler(this.BtnConsulter_Click);
            // 
            // BtnModifier
            // 
            this.BtnModifier.Location = new System.Drawing.Point(417, 488);
            this.BtnModifier.Name = "BtnModifier";
            this.BtnModifier.Size = new System.Drawing.Size(86, 29);
            this.BtnModifier.TabIndex = 56;
            this.BtnModifier.Text = "Modifier";
            this.BtnModifier.UseVisualStyleBackColor = true;
            this.BtnModifier.Click += new System.EventHandler(this.BtnModifier_Click);
            // 
            // BtnAjouter
            // 
            this.BtnAjouter.Location = new System.Drawing.Point(324, 491);
            this.BtnAjouter.Name = "BtnAjouter";
            this.BtnAjouter.Size = new System.Drawing.Size(87, 26);
            this.BtnAjouter.TabIndex = 55;
            this.BtnAjouter.Text = "Ajouter";
            this.BtnAjouter.UseVisualStyleBackColor = true;
            this.BtnAjouter.Click += new System.EventHandler(this.BtnAjouter_Click);
            // 
            // FrmSejourListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(854, 534);
            this.Controls.Add(this.lvResultat);
            this.Controls.Add(this.lblNbre);
            this.Controls.Add(this.txtRechNom);
            this.Controls.Add(this.TxtResearchIn);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.BtnQuitter);
            this.Controls.Add(this.BtnSupprimer);
            this.Controls.Add(this.BtnConsulter);
            this.Controls.Add(this.BtnModifier);
            this.Controls.Add(this.BtnAjouter);
            this.Name = "FrmSejourListe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmSejourListe";
            this.Load += new System.EventHandler(this.FrmSejourListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader SejourCode;
        private System.Windows.Forms.ColumnHeader HotelCode;
        private System.Windows.Forms.ColumnHeader SejourDateArrivée;
        private System.Windows.Forms.ColumnHeader NationCode;
        private System.Windows.Forms.Label lblNbre;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.Label TxtResearchIn;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnQuitter;
        private System.Windows.Forms.Button BtnSupprimer;
        private System.Windows.Forms.Button BtnConsulter;
        private System.Windows.Forms.Button BtnModifier;
        private System.Windows.Forms.Button BtnAjouter;
        private System.Windows.Forms.ColumnHeader SejourDateDepart;
    }
}