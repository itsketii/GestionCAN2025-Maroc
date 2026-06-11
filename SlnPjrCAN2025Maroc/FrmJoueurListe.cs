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
    public partial class FrmJoueurListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());
        public FrmJoueurListe()
        {
            InitializeComponent();
            rafraichirListJoueur(txtRechNom.Text);
        }

        private void rafraichirListJoueur(string pValeurFiltre)
        {
            lvResultat.Items.Clear();

            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Joueur_SelectAll", SqlConX);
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
                string vDateNais = "";
                string vFede = "";
                string vPoste = "";
                string vClubActu = "";
                string vNumMaillot = "";
                string vNationCode = "";


                // Gestion des valeurs NULL pour chaque colonne
                if (!DBNull.Value.Equals(row["JoueurCode"])) vCode = (string)row["JoueurCode"];
                if (!DBNull.Value.Equals(row["JoueurNom"])) vNom = (string)row["JoueurNom"];
                if (!DBNull.Value.Equals(row["JoueurPrenom"])) vPrenom = (string)row["JoueurPrenom"];
                if (!DBNull.Value.Equals(row["JoueurDateNais"]))
                {
                    DateTime dateNais = (DateTime)row["JoueurDateNais"];
                    vDateNais = dateNais.ToString("dd/MM/yyyy"); // Format français
                                                                 // OU
                    vDateNais = dateNais.ToShortDateString();
                }
                if (!DBNull.Value.Equals(row["JoueurFede"])) vFede = (string)row["JoueurFede"];
                if (!DBNull.Value.Equals(row["JoueurPoste"])) vPoste = (string)row["JoueurPoste"];
                if (!DBNull.Value.Equals(row["JoueurClubActu"])) vClubActu = (string)row["JoueurClubActu"];
                if (!DBNull.Value.Equals(row["JoueurNumMaillot"]))
                {
                    int num = (int)row["JoueurNumMaillot"];
                    vNumMaillot = num.ToString();
                }
                if (!DBNull.Value.Equals(row["NationCode"])) vNationCode = (string)row["NationCode"];


                // Ajout à la ListView
                ListViewItem itm = lvResultat.Items.Add(vCode);
                itm.SubItems.Add(vNom);
                itm.SubItems.Add(vPrenom);
                itm.SubItems.Add(vDateNais);
                itm.SubItems.Add(vFede);
                itm.SubItems.Add(vPoste);
                itm.SubItems.Add(vClubActu);
                itm.SubItems.Add(vNumMaillot);
                itm.SubItems.Add(vNationCode);

                // Stocke le code dans le Tag pour référence ultérieure
                itm.Tag = vCode;
            }

            lblNbre.Text = lvResultat.Items.Count.ToString() + " joueurs";
        }


        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            FrmJoueurDetails frm = new FrmJoueurDetails();
            frm.ShowDialog();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            FrmJoueurDetails frm = new FrmJoueurDetails();
            frm.ShowDialog();
        }

        private void BtnConsulter_Click(object sender, EventArgs e)
        {
            FrmJoueurDetails frm = new FrmJoueurDetails();
            frm.ShowDialog();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            FrmJoueurDetails frm = new FrmJoueurDetails();
            frm.ShowDialog();
        }

        private void BtnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmJoueurListe_Load(object sender, EventArgs e)
        {

        }
    }
}
