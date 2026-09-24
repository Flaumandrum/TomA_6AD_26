using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TomA_Lopen
{
    public partial class FrmStart : Form
    {
        public FrmStart()
        {
            InitializeComponent();
        }

        private void btnAfsluiten_Click(object sender, EventArgs e)
        {
            // afsluiten
            Close();
        }

        private void btnInschrijven_Click(object sender, EventArgs e)
        {
            // object aanmaken van form
            FrmInschrijven nieuwFrm = new FrmInschrijven();

            // dit form hiden
            Hide();

            // object tonen
            nieuwFrm.ShowDialog();

            // dit form tonen
            Show();
        }

        private void btnBewerken_Click(object sender, EventArgs e)
        {
            // object aanmaken van form
            FrmBewerken nieuwFrm = new FrmBewerken();

            // dit form hiden
            Hide();

            // object tonen
            nieuwFrm.ShowDialog();

            // dit form tonen
            Show();
        }

        private void btnOpzoeken_Click(object sender, EventArgs e)
        {
            // object aanmaken van form
            FrmOpzoeken nieuwFrm = new FrmOpzoeken();

            // dit form hiden
            Hide();

            // object tonen
            nieuwFrm.ShowDialog();

            // dit form tonen
            Show();
        }

    }
}
