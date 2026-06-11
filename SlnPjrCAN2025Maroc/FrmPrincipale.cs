using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SlnPjrCAN2025Maroc
{
    public partial class FrmPrincipale : Form
    {
        public FrmPrincipale()
        {
            InitializeComponent();
        }

        private void gestionHotelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHotelListe frm = new FrmHotelListe();
            frm.ShowDialog();
        }

        private void gestionJoueurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmJoueurListe frm = new FrmJoueurListe();
            frm.ShowDialog();
        }

        private void gestionNationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmNationListe frm = new FrmNationListe();
            frm.ShowDialog();
        }

        private void gestionEncadreurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEncadreurListe frm = new FrmEncadreurListe();
            frm.ShowDialog();
        }

        private void gestionUtilisateurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUtilisateurListe frm = new FrmUtilisateurListe();
            frm.ShowDialog();
        }

        private void FrmPrincipale_Load(object sender, EventArgs e)
        {

        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gestionSejourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSejourListe frm = new FrmSejourListe();
            frm.ShowDialog();
        }
    }
}
