using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SlnPjrCAN2025Maroc
{
    public partial class FrmUtilisateurListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());

        public FrmUtilisateurListe()
        {
            InitializeComponent();
            rafraichirList(txtRechNom.Text);
        }

        private void rafraichirList(string pValeurFiltre)
        {
            lvResultat.Items.Clear();
            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Utilisateur_SelectAll", SqlConX);
            cmd.CommandType = CommandType.StoredProcedure;

            // Ajout des paramètres
            SqlParameter prm;
            prm = new SqlParameter("@UserName", SqlDbType.VarChar, 50);
            prm.Value = pValeurFiltre;
            cmd.Parameters.Add(prm);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            SqlConX.Close();

            foreach (DataRow row in dt.Rows)
            {
                string vCode = "";
                string vRole = "";
                string vEmail = "";
                string vNom = "";
                string vPrenom = "";
                string vPreference = "";

                if (!DBNull.Value.Equals(row["UserCode"])) vCode = (string)row["UserCode"];
                if (!DBNull.Value.Equals(row["UserRole"])) vRole = (string)row["UserRole"];
                if (!DBNull.Value.Equals(row["UserEmail"])) vEmail = (string)row["UserEmail"];
                if (!DBNull.Value.Equals(row["UserNom"])) vNom = (string)row["UserNom"];
                if (!DBNull.Value.Equals(row["UserPrenom"])) vPrenom = (string)row["UserPrenom"];
                if (!DBNull.Value.Equals(row["UserPreference"])) vPreference = (string)row["UserPreference"];

                ListViewItem itm = lvResultat.Items.Add(vCode);
                itm.SubItems.Add(vRole);
                itm.SubItems.Add(vEmail);
                itm.SubItems.Add(vNom);
                itm.SubItems.Add(vPrenom);
                itm.SubItems.Add(vPreference);
                itm.SubItems.Add("********");
                itm.Tag = vCode;
            }
            lblNbre.Text = lvResultat.Items.Count.ToString() + " utilisateurs";
        }
        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            FrmUtilisateurDetails frm = new FrmUtilisateurDetails(null, ModeAppel.INSERTION);
            frm.ShowDialog();
            rafraichirList(txtRechNom.Text);
        }

        private void lvResultat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmUtilisateurListe_Load(object sender, EventArgs e)
        {

        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (lvResultat.SelectedItems.Count > 0)
            {
                string vid = (string)lvResultat.SelectedItems[0].Text;
                FrmUtilisateurDetails frm = new FrmUtilisateurDetails(vid, ModeAppel.MODIFICATION);
                frm.ShowDialog();
                rafraichirList(txtRechNom.Text);
            }
            else MessageBox.Show("Aucune ligne sélectionnée", "wCan2025");
        }

        private void BtnConsulter_Click(object sender, EventArgs e)
        {
            if (lvResultat.SelectedItems.Count > 0)
            {
                string vid = (string)lvResultat.SelectedItems[0].Text;
                FrmUtilisateurDetails frm = new FrmUtilisateurDetails(vid, ModeAppel.CONSULTATION);
                frm.ShowDialog();
                rafraichirList(txtRechNom.Text);
            }
            else MessageBox.Show("Aucune ligne sélectionnée", "wCan2025");
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (lvResultat.SelectedItems.Count > 0)
            {
                string vid = (string)lvResultat.SelectedItems[0].Text;
                FrmUtilisateurDetails frm = new FrmUtilisateurDetails(vid, ModeAppel.SUPPRESSION);
                frm.ShowDialog();
                rafraichirList(txtRechNom.Text);
            }
            else MessageBox.Show("Aucune ligne sélectionnée", "wCan2025");
        }

        private void BtnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            rafraichirList(txtRechNom.Text);
        }

        private void txtRechNom_TextChanged(object sender, EventArgs e)
        {
            rafraichirList(txtRechNom.Text.Trim());
        }

    }
}
