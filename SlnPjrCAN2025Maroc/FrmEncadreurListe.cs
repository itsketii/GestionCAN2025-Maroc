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
    public partial class FrmEncadreurListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());

        public FrmEncadreurListe()
        {
            InitializeComponent();
            rafraichirListEncadreur(txtRechNom.Text);
        }

        private void rafraichirListEncadreur(string pValeurFiltre)
        {
            lvResultat.Items.Clear();

            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Encadreur_SelectAll", SqlConX);
            cmd.CommandType = CommandType.StoredProcedure;

            // Ajout du paramètre de recherche
            SqlParameter prm = new SqlParameter("@Recherche", SqlDbType.VarChar, 50);
            prm.Value = pValeurFiltre;
            cmd.Parameters.Add(prm);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            SqlConX.Close();

            // Remplissage de la ListView avec les données des encadreurs
            foreach (DataRow row in dt.Rows)
            {
                string vCode = "";
                string vNom = "";
                string vPrenom = "";
                string vNationalite = "";
                string vRole = "";
                string vNationCode = "";

                // Gestion des valeurs NULL pour chaque colonne
                if (!DBNull.Value.Equals(row["EncadreurCode"])) vCode = (string)row["EncadreurCode"];
                if (!DBNull.Value.Equals(row["EncadreurNom"])) vNom = (string)row["EncadreurNom"];
                if (!DBNull.Value.Equals(row["EncadreurPrenom"])) vPrenom = (string)row["EncadreurPrenom"];
                if (!DBNull.Value.Equals(row["EncadreurNationalite"])) vNationalite = (string)row["EncadreurNationalite"];
                if (!DBNull.Value.Equals(row["EncadreurRole"])) vRole = (string)row["EncadreurRole"];
                if (!DBNull.Value.Equals(row["NationCode"])) vNationCode = (string)row["NationCode"];

                // Ajout à la ListView
                ListViewItem itm = lvResultat.Items.Add(vCode);
                itm.SubItems.Add(vNom);
                itm.SubItems.Add(vPrenom);
                itm.SubItems.Add(vNationalite);
                itm.SubItems.Add(vRole);
                itm.SubItems.Add(vNationCode);

                // Stocke le code dans le Tag pour référence ultérieure
                itm.Tag = vCode;
            }

            lblNbre.Text = lvResultat.Items.Count.ToString() + " encadreurs";
        }

        private void BtnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            FrmEncadreurDetails frm = new FrmEncadreurDetails();
            frm.ShowDialog();
        }

        private void FrmEncadreurListe_Load(object sender, EventArgs e)
        {

        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            FrmEncadreurDetails frm = new FrmEncadreurDetails();
            frm.ShowDialog();
        }

        private void BtnConsulter_Click(object sender, EventArgs e)
        {
            FrmEncadreurDetails frm = new FrmEncadreurDetails();
            frm.ShowDialog();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            FrmEncadreurDetails frm = new FrmEncadreurDetails();
            frm.ShowDialog();
        }

        private void txtRechNom_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
