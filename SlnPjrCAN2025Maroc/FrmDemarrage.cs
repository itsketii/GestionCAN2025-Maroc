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
    public partial class FrmDemarrage : Form
    {
        public FrmDemarrage()
        {
            InitializeComponent();
        }

        private void BtnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (textLogin.Text=="Ketsia" && textPassword.Text=="10-02")
            {
                FrmPrincipale frm = new FrmPrincipale();
                frm.ShowDialog();
            }
            else MessageBox.Show("Login ou mot de passe incorecte");
        }

        private void FrmDemarrage_Load(object sender, EventArgs e)
        {

        }
    }
}
