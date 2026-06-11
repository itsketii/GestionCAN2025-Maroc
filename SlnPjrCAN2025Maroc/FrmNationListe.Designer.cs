namespace SlnPjrCAN2025Maroc
{
    partial class FrmNationListe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNationListe));
            this.lvResultat = new System.Windows.Forms.ListView();
            this.NationCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationIndTel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationNom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationSurnom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationPoule = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationNbrEtoile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ClassFIFANation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NationFede = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtRechNom = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnConsulter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.lblNbre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvResultat
            // 
            this.lvResultat.BackColor = System.Drawing.Color.Maroon;
            this.lvResultat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.NationCode,
            this.NationIndTel,
            this.NationNom,
            this.NationSurnom,
            this.NationPoule,
            this.NationNbrEtoile,
            this.ClassFIFANation,
            this.NationFede});
            this.lvResultat.FullRowSelect = true;
            this.lvResultat.GridLines = true;
            this.lvResultat.HideSelection = false;
            this.lvResultat.Location = new System.Drawing.Point(26, 61);
            this.lvResultat.Name = "lvResultat";
            this.lvResultat.Size = new System.Drawing.Size(1120, 388);
            this.lvResultat.TabIndex = 44;
            this.lvResultat.UseCompatibleStateImageBehavior = false;
            this.lvResultat.View = System.Windows.Forms.View.Details;
            this.lvResultat.SelectedIndexChanged += new System.EventHandler(this.lvResultat_SelectedIndexChanged);
            // 
            // NationCode
            // 
            this.NationCode.Text = "Nation ID";
            this.NationCode.Width = 80;
            // 
            // NationIndTel
            // 
            this.NationIndTel.Text = "Indice téléphonique";
            this.NationIndTel.Width = 160;
            // 
            // NationNom
            // 
            this.NationNom.Text = "Nom de la nation";
            this.NationNom.Width = 200;
            // 
            // NationSurnom
            // 
            this.NationSurnom.Text = "Surnom de la nation";
            this.NationSurnom.Width = 170;
            // 
            // NationPoule
            // 
            this.NationPoule.Text = "Poule de la nation";
            this.NationPoule.Width = 140;
            // 
            // NationNbrEtoile
            // 
            this.NationNbrEtoile.Text = "Nombre d\'etoile";
            this.NationNbrEtoile.Width = 125;
            // 
            // ClassFIFANation
            // 
            this.ClassFIFANation.Text = "Classement FIFA";
            this.ClassFIFANation.Width = 140;
            // 
            // NationFede
            // 
            this.NationFede.Text = "Federation";
            this.NationFede.Width = 100;
            // 
            // txtRechNom
            // 
            this.txtRechNom.Location = new System.Drawing.Point(875, 27);
            this.txtRechNom.Name = "txtRechNom";
            this.txtRechNom.Size = new System.Drawing.Size(271, 26);
            this.txtRechNom.TabIndex = 43;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(730, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 20);
            this.label1.TabIndex = 42;
            this.label1.Text = "Rechercher dans :";
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Location = new System.Drawing.Point(26, 21);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(105, 29);
            this.BtnRefresh.TabIndex = 41;
            this.BtnRefresh.Text = "Actualiser";
            this.BtnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(1044, 470);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(102, 29);
            this.btnQuitter.TabIndex = 49;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(934, 470);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(104, 29);
            this.btnSupprimer.TabIndex = 48;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnConsulter
            // 
            this.btnConsulter.Location = new System.Drawing.Point(815, 470);
            this.btnConsulter.Name = "btnConsulter";
            this.btnConsulter.Size = new System.Drawing.Size(113, 29);
            this.btnConsulter.TabIndex = 47;
            this.btnConsulter.Text = "Consulter";
            this.btnConsulter.UseVisualStyleBackColor = true;
            this.btnConsulter.Click += new System.EventHandler(this.btnConsulter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Location = new System.Drawing.Point(723, 470);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(86, 29);
            this.btnModifier.TabIndex = 46;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(630, 470);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(87, 29);
            this.btnAjouter.TabIndex = 45;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // lblNbre
            // 
            this.lblNbre.Location = new System.Drawing.Point(22, 470);
            this.lblNbre.Name = "lblNbre";
            this.lblNbre.Size = new System.Drawing.Size(259, 29);
            this.lblNbre.TabIndex = 50;
            this.lblNbre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmNationListe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1159, 505);
            this.Controls.Add(this.lblNbre);
            this.Controls.Add(this.lvResultat);
            this.Controls.Add(this.txtRechNom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnConsulter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Name = "FrmNationListe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmNationListe";
            this.Load += new System.EventHandler(this.FrmNationListe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvResultat;
        private System.Windows.Forms.ColumnHeader NationCode;
        private System.Windows.Forms.ColumnHeader NationNom;
        private System.Windows.Forms.ColumnHeader NationSurnom;
        private System.Windows.Forms.ColumnHeader ClassFIFANation;
        private System.Windows.Forms.ColumnHeader NationPoule;
        private System.Windows.Forms.TextBox txtRechNom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnConsulter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.ColumnHeader NationIndTel;
        private System.Windows.Forms.ColumnHeader NationNbrEtoile;
        private System.Windows.Forms.ColumnHeader NationFede;
        private System.Windows.Forms.Label lblNbre;
    }
}