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
    public partial class FrmSejourListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());

        public FrmSejourListe()
        {
            InitializeComponent();
            rafraichirListSejour(txtRechNom.Text);
        }

        private void rafraichirListSejour(string pValeurFiltre)
        {
            lvResultat.Items.Clear();

            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Sejour_SelectAll", SqlConX);
            cmd.CommandType = CommandType.StoredProcedure;

            // Ajout du paramètre de recherche
            SqlParameter prm = new SqlParameter("@Recherche", SqlDbType.VarChar, 50);
            prm.Value = pValeurFiltre;
            cmd.Parameters.Add(prm);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            SqlConX.Close();

            // Remplissage de la ListView avec les données des séjours
            foreach (DataRow row in dt.Rows)
            {
                string vSejourCode = "";
                string vHotelCode = "";
                string vNationCode = "";
                string vDateArrive = "";
                string vDateDepart = "";


                if (!DBNull.Value.Equals(row["SejourCode"])) vSejourCode = (string)row["SejourCode"];
                if (!DBNull.Value.Equals(row["HotelCode"])) vHotelCode = (string)row["HotelCode"];
                if (!DBNull.Value.Equals(row["NationCode"])) vNationCode = (string)row["NationCode"];
                if (!DBNull.Value.Equals(row["SejourDateArrive"]))
                {
                    DateTime dateArrive = (DateTime)row["SejourDateArrive"];
                    vDateArrive = dateArrive.ToString("dd/MM/yyyy");
                }
                if (!DBNull.Value.Equals(row["SejourDateDepart"]))
                {
                    DateTime dateDepart = (DateTime)row["SejourDateDepart"];
                    vDateDepart = dateDepart.ToString("dd/MM/yyyy");
                }


                ListViewItem itm = lvResultat.Items.Add(vSejourCode);
                itm.SubItems.Add(vHotelCode);
                itm.SubItems.Add(vNationCode);
                itm.SubItems.Add(vDateArrive);
                itm.SubItems.Add(vDateDepart);

                // Stocke le code dans le Tag pour référence ultérieure
                itm.Tag = vSejourCode;
            }

            lblNbre.Text = lvResultat.Items.Count.ToString() + " séjours";
        }

        private void FrmSejourListe_Load(object sender, EventArgs e)
        {

        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            FrmSejourDetails frm = new FrmSejourDetails();
            frm.ShowDialog();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            FrmSejourDetails frm = new FrmSejourDetails();
            frm.ShowDialog();
        }

        private void BtnConsulter_Click(object sender, EventArgs e)
        {
            FrmSejourDetails frm = new FrmSejourDetails();
            frm.ShowDialog();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            FrmSejourDetails frm = new FrmSejourDetails();
            frm.ShowDialog();
        }

        private void BtnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
