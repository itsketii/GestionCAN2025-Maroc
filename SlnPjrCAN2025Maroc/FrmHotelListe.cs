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
    public partial class FrmHotelListe : Form
    {
        private SqlConnection SqlConX = new SqlConnection(mUtilities.SqlDBConnectionString());

        public FrmHotelListe()
        {
            InitializeComponent();
            rafraichirListHotel(txtRechNom.Text);
        }

        private void rafraichirListHotel(string pValeurFiltre)
        {
            lvResultat.Items.Clear();

            SqlConX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Hotel_SelectAll", SqlConX);
            cmd.CommandType = CommandType.StoredProcedure;

            // Ajout du paramètre de recherche
            SqlParameter prm = new SqlParameter("@Recherche", SqlDbType.VarChar, 50);
            prm.Value = pValeurFiltre;
            cmd.Parameters.Add(prm);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            SqlConX.Close();

            // Remplissage de la ListView avec les données des hôtels
            foreach (DataRow row in dt.Rows)
            {
                string vCode = "";
                string vNom = "";
                string vStanding = "";
                string vVille = "";
                string vTel = "";
                string vEmail = "";
                string vAdresse = "";


                if (!DBNull.Value.Equals(row["HotelCode"])) vCode = (string)row["HotelCode"];
                if (!DBNull.Value.Equals(row["HotelNom"])) vNom = (string)row["HotelNom"];
                if (!DBNull.Value.Equals(row["HotelStanding"])) vStanding = (string)row["HotelStanding"];
                if (!DBNull.Value.Equals(row["HotelVille"])) vVille = (string)row["HotelVille"];
                if (!DBNull.Value.Equals(row["HotelTel"])) vTel = (string)row["HotelTel"];
                if (!DBNull.Value.Equals(row["HotelEmail"])) vEmail = (string)row["HotelEmail"];
                if (!DBNull.Value.Equals(row["HotelAdresse"])) vAdresse = (string)row["HotelAdresse"];


                ListViewItem itm = lvResultat.Items.Add(vCode);
                itm.SubItems.Add(vNom);
                itm.SubItems.Add(vStanding);
                itm.SubItems.Add(vVille);
                itm.SubItems.Add(vTel);
                itm.SubItems.Add(vEmail);
                itm.SubItems.Add(vAdresse);
                itm.Tag = vCode;
            }
            lblNbre.Text = lvResultat.Items.Count.ToString() + " hotels";
        }


        private void BtnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            FrmHotelDetails frm = new FrmHotelDetails();
            frm.ShowDialog();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            FrmHotelDetails frm = new FrmHotelDetails();
            frm.ShowDialog();
        }

        private void BtnConsulter_Click(object sender, EventArgs e)
        {
            FrmHotelDetails frm = new FrmHotelDetails();
            frm.ShowDialog();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            FrmHotelDetails frm = new FrmHotelDetails();
            frm.ShowDialog();
        }

        private void FrmHotelListe_Load(object sender, EventArgs e)
        {

        }
    }
}
