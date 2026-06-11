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
    public partial class FrmUtilisateurDetails : Form
    {
        ModeAppel OptionAppel = ModeAppel.INSERTION; //attribut permettant de définir le contexte d'appel
        string vTitre = "";//permet de définir le titre du formulaire en fonction du contexte d'appel
        string IdClePrim = null;
        SqlConnection conX = new SqlConnection(mUtilities.SqlDBConnectionString());


        public FrmUtilisateurDetails(string pLoginID, ModeAppel pAppel)
        {
            InitializeComponent();
            OptionAppel = pAppel;
            IdClePrim = pLoginID;
            InitForm(pAppel);
        }

        public void InitForm(ModeAppel pAppel)
        {
            switch (pAppel)
            {
                case ModeAppel.INSERTION:
                    vTitre = "-[Ajout d'un nouvel utilisateur]";
                    break;
                case ModeAppel.CONSULTATION:
                    vTitre = "-[Consultation d'un utilisateur]";
                    btnOk.Enabled = false;
                    ChargerLeUtilisateur();
                    break;
                case ModeAppel.MODIFICATION:
                    vTitre = "-[Modification d'un utilisateur]";
                    textUserID.ReadOnly = true;
                    btnOk.Text = "&Modifier";
                    ChargerLeUtilisateur();
                    break;
                case ModeAppel.SUPPRESSION:
                    textUserMotDePasse.Enabled = false;
                    textUserNom.Enabled = false;
                    textUserPrenom.Enabled = false;
                    textUserEmail.Enabled = false;
                    textUserPreference.Enabled = false;
                    cbRole.Enabled = false;

                    vTitre = "-[Suppression d'un utilisateur]";
                    btnOk.Text = "&Supprimer";
                    ChargerLeUtilisateur();
                    break;
            }
            this.Text = Application.ProductName + vTitre;

        }

        public void ChargerLeUtilisateur()
        {
            conX.Open();
            SqlCommand cmd = new SqlCommand("SPX_Utilisateur_Get", conX);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserCode", IdClePrim);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                textUserID.Text = reader["UserCode"].ToString();
                textUserMotDePasse.Text = reader["UserMotDepasse"].ToString();
                textUserNom.Text = reader["UserNom"].ToString();
                textUserPrenom.Text = reader["UserPrenom"].ToString();
                textUserEmail.Text = reader["UserEmail"].ToString();
                textUserPreference.Text = reader["UserPreference"].ToString();
                string vRole = reader["UserRole"].ToString();
                cbRole.SelectedIndex = cbRole.FindString(vRole);
            }
            else
            {
                MessageBox.Show("Utilisateur " + IdClePrim + " INEXISTANT", Application.ProductName);
            }
            conX.Close();
        }




        private void BtnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            conX.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                if (OptionAppel == ModeAppel.INSERTION)
                {
                    cmd = new SqlCommand("SPX_Utilisateur_Insert", conX);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserCode", textUserID.Text);
                    cmd.Parameters.AddWithValue("@UserMotDepasse", textUserMotDePasse.Text);
                    cmd.Parameters.AddWithValue("@UserNom", textUserNom.Text);
                    cmd.Parameters.AddWithValue("@UserPrenom", textUserPrenom.Text);
                    cmd.Parameters.AddWithValue("@UserRole", cbRole.Text);
                    cmd.Parameters.AddWithValue("@UserEmail", textUserEmail.Text);
                    cmd.Parameters.AddWithValue("@UserPreference", textUserPreference.Text);

                }
                else
                if (OptionAppel == ModeAppel.MODIFICATION)
                {
                    cmd = new SqlCommand("SPX_Utilisateur_Update", conX);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserCode", textUserID.Text);
                    cmd.Parameters.AddWithValue("@UserMotDePasse", textUserMotDePasse.Text);
                    cmd.Parameters.AddWithValue("@UserNom", textUserNom.Text);
                    cmd.Parameters.AddWithValue("@UserPrenom", textUserPrenom.Text);
                    cmd.Parameters.AddWithValue("@UserRole", cbRole.Text);
                    cmd.Parameters.AddWithValue("@UserEmail", textUserEmail.Text);
                    cmd.Parameters.AddWithValue("@UserPreference", textUserPreference.Text);
                }
                else
                if (OptionAppel == ModeAppel.SUPPRESSION)
                {
                    cmd = new SqlCommand("SPX_Utilisateur_Delete", conX);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserCode", textUserID.Text);
                }
                int res = cmd.ExecuteNonQuery();

                if (res > 0)
                {
                    MessageBox.Show("Operation réussie");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur :" + ex.Message, Application.ProductName);
            }
            conX.Close();
        }


        private void FrmUtilisateurDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
