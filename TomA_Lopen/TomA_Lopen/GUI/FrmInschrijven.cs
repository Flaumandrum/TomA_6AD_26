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
    public partial class FrmInschrijven : Form
    {
        public FrmInschrijven()
        {
            InitializeComponent();
        }

        private void btnAnnuleren_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnInschrijven_Click(object sender, EventArgs e)
        {
            // kijken of alles werd ingevuld
            if(txtNaam.Text != "" && cmbAfstand.SelectedIndex != -1)
            {
                // Sla alle ontvangen gegevens op in een variabele
                String ontvNm = txtNaam.Text;
                int ontvAfs = 0;
                if(cmbAfstand.SelectedIndex == 0)
                {
                    ontvAfs = 5;
                }
                else if (cmbAfstand.SelectedIndex == 1)
                {
                    ontvAfs = 10;
                }
                else if (cmbAfstand.SelectedIndex == 2)
                {
                    ontvAfs = 20;
                }

                bool ontvBet = false;
                if(rbBetaald.Checked)
                { 
                    ontvBet = true; 
                }

                // Stuur door naar de business om op te slaan
                Program.Inschrijven(ontvNm, ontvAfs, ontvBet);

                // Bevestig bij de gebruiker
                MessageBox.Show("Deze persoon is ingeschreven", "succes!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // reset form
                txtNaam.Text = "";
                cmbAfstand.SelectedIndex = -1;
                cmbAfstand.Text = "";
                rbNietBetaald.Checked = true;
            }

            else
            {
                // Foutmelding 
                MessageBox.Show("U heeft niet alles ingevuld!", "Fout!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmInschrijven_Load(object sender, EventArgs e)
        {
            rbNietBetaald.Checked = true;
        }
    }
}
