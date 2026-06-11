namespace SlnPjrCAN2025Maroc
{
    partial class FrmDemarrage
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDemarrage));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BtnOk = new System.Windows.Forms.Button();
            this.BtnFermer = new System.Windows.Forms.Button();
            this.TxtPassword = new System.Windows.Forms.Label();
            this.textPassword = new System.Windows.Forms.TextBox();
            this.TxtLogin = new System.Windows.Forms.Label();
            this.textLogin = new System.Windows.Forms.TextBox();
            this.lblSeConnecter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(622, 84);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(173, 152);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // BtnOk
            // 
            this.BtnOk.Location = new System.Drawing.Point(330, 199);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(94, 29);
            this.BtnOk.TabIndex = 5;
            this.BtnOk.Text = "Ok";
            this.BtnOk.UseVisualStyleBackColor = true;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // BtnFermer
            // 
            this.BtnFermer.Location = new System.Drawing.Point(452, 199);
            this.BtnFermer.Name = "BtnFermer";
            this.BtnFermer.Size = new System.Drawing.Size(101, 29);
            this.BtnFermer.TabIndex = 6;
            this.BtnFermer.Text = "Fermer";
            this.BtnFermer.UseVisualStyleBackColor = true;
            this.BtnFermer.Click += new System.EventHandler(this.BtnFermer_Click);
            // 
            // TxtPassword
            // 
            this.TxtPassword.AutoSize = true;
            this.TxtPassword.BackColor = System.Drawing.Color.Gold;
            this.TxtPassword.Location = new System.Drawing.Point(25, 141);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new System.Drawing.Size(105, 20);
            this.TxtPassword.TabIndex = 2;
            this.TxtPassword.Text = "Mot de passe";
            // 
            // textPassword
            // 
            this.textPassword.Location = new System.Drawing.Point(221, 138);
            this.textPassword.Name = "textPassword";
            this.textPassword.PasswordChar = '*';
            this.textPassword.Size = new System.Drawing.Size(332, 26);
            this.textPassword.TabIndex = 4;
            this.textPassword.Text = "10-02";
            // 
            // TxtLogin
            // 
            this.TxtLogin.AutoSize = true;
            this.TxtLogin.BackColor = System.Drawing.Color.Gold;
            this.TxtLogin.Location = new System.Drawing.Point(25, 87);
            this.TxtLogin.Name = "TxtLogin";
            this.TxtLogin.Size = new System.Drawing.Size(126, 20);
            this.TxtLogin.TabIndex = 1;
            this.TxtLogin.Text = "Nom d\'utilisateur";
            // 
            // textLogin
            // 
            this.textLogin.Location = new System.Drawing.Point(221, 84);
            this.textLogin.Name = "textLogin";
            this.textLogin.Size = new System.Drawing.Size(332, 26);
            this.textLogin.TabIndex = 3;
            this.textLogin.Text = "Ketsia";
            // 
            // lblSeConnecter
            // 
            this.lblSeConnecter.BackColor = System.Drawing.Color.Gold;
            this.lblSeConnecter.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblSeConnecter.Location = new System.Drawing.Point(290, 9);
            this.lblSeConnecter.Name = "lblSeConnecter";
            this.lblSeConnecter.Size = new System.Drawing.Size(263, 26);
            this.lblSeConnecter.TabIndex = 7;
            this.lblSeConnecter.Text = "SE CONNECTER";
            this.lblSeConnecter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmDemarrage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGreen;
            this.ClientSize = new System.Drawing.Size(825, 257);
            this.Controls.Add(this.lblSeConnecter);
            this.Controls.Add(this.BtnFermer);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.textLogin);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.TxtLogin);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FrmDemarrage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmDemarrage";
            this.Load += new System.EventHandler(this.FrmDemarrage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button BtnFermer;
        private System.Windows.Forms.Label TxtPassword;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.Label TxtLogin;
        private System.Windows.Forms.TextBox textLogin;
        private System.Windows.Forms.Label lblSeConnecter;
    }
}

