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
    public partial class FrmNationListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());

        public FrmNationListe()
        {
            InitializeComponent();
            rafraichirListNation(txtRechNom.Text);
        }

        private void rafraichirListNation(string pValeurFiltre)
        {
            lvResultat.Items.Clear();

            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Nation_SelectAll", SqlConX);
            cmd.CommandType = CommandType.StoredProcedure;

            // Ajout du paramètre de recherche
            SqlParameter prm = new SqlParameter("@Recherche", SqlDbType.VarChar, 50);
            prm.Value = pValeurFiltre;
            cmd.Parameters.Add(prm);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            SqlConX.Close();

            // Remplissage de la ListView avec les données des nations
            foreach (DataRow row in dt.Rows)
            {
                string vCode = "";
                string vIndTel = "";
                string vNom = "";
                string vSurnom = "";
                string vPoule = "";
                string vNbrEtoile = "";
                string vClassement = "";
                string vFede = "";

                if (!DBNull.Value.Equals(row["NationCode"])) vCode = (string)row["NationCode"];
                if (!DBNull.Value.Equals(row["NationIndTel"])) vIndTel = (string)row["NationIndTel"];
                if (!DBNull.Value.Equals(row["NationNom"])) vNom = (string)row["NationNom"];
                if (!DBNull.Value.Equals(row["NationSurnom"])) vSurnom = (string)row["NationSurnom"];
                if (!DBNull.Value.Equals(row["NationPoule"]))
                {
                    vPoule = row["NationPoule"].ToString().Trim();
                }
                if (!DBNull.Value.Equals(row["NationNbrEtoile"]))
                {
                    int nbrEtoile = (int)row["NationNbrEtoile"];
                    vNbrEtoile = nbrEtoile.ToString();
                }
                if (!DBNull.Value.Equals(row["NationClassement"]))
                {
                    int classement = (int)row["NationClassement"];
                    vClassement = classement.ToString();
                }
                if (!DBNull.Value.Equals(row["NationFede"])) vFede = (string)row["NationFede"];

                // Ajout à la ListView
                ListViewItem itm = lvResultat.Items.Add(vCode);
                itm.SubItems.Add(vIndTel);
                itm.SubItems.Add(vNom);
                itm.SubItems.Add(vSurnom);
                itm.SubItems.Add(vPoule);
                itm.SubItems.Add(vNbrEtoile);
                itm.SubItems.Add(vClassement);
                itm.SubItems.Add(vFede);

                // Stocke le code dans le Tag pour référence ultérieure
                itm.Tag = vCode;
            }

            lblNbre.Text = lvResultat.Items.Count.ToString() + " Nations";
        }

        private void lvResultat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            FrmNationDetails frm = new FrmNationDetails();
            frm.ShowDialog();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            FrmNationDetails frm = new FrmNationDetails();
            frm.ShowDialog();
        }

        private void btnConsulter_Click(object sender, EventArgs e)
        {
            FrmNationDetails frm = new FrmNationDetails();
            frm.ShowDialog();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            FrmNationDetails frm = new FrmNationDetails();
            frm.ShowDialog();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmNationListe_Load(object sender, EventArgs e)
        {

        }
    }
}
