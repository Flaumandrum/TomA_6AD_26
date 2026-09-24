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
    public partial class FrmBewerken : Form
    {
        public FrmBewerken()
        {
            InitializeComponent();
        }

        private void btnAnnuleren_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmBewerken_Load(object sender, EventArgs e)
        {
            rbNietBetaald.Checked = true;
            VulCmb();
        }

        void VulCmb()
        {
            // haal lijst op 
            List<String> namen = Program.Deelnemers();

            // maak cmb leeg
            cmbKiesDeelnemer.Items.Clear();

            // overloop de lijst met namen en steek ze 1 voor 1 in de cmb
            foreach(String s in namen)
            {
                cmbKiesDeelnemer.Items.Add(s);
            }


        }

        private void cmbKiesDeelnemer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Sla de geselecteerde index op
            int index = cmbKiesDeelnemer.SelectedIndex;

            // Kijken of er een deelnemer geselecteerd is of het de
            // reset is van de form
            if (index!= -1)
            {
                // Haal de deelnemer op die bij deze index hoort
                Deelnemer ontvDeelnemer = Program.GegDeelnemer(index);

                // vul de gegevens in
                txtNaam.Text = ontvDeelnemer._naam;
                if (ontvDeelnemer._afstand == 5)
                {
                    cmbAfstand.SelectedIndex = 0;
                }
                else if (ontvDeelnemer._afstand == 10)
                {
                    cmbAfstand.SelectedIndex = 1;
                }
                else if (ontvDeelnemer._afstand == 20)
                {
                    cmbAfstand.SelectedIndex = 2;
                }

                if (ontvDeelnemer._betaald)
                {
                    rbBetaald.Checked = true;
                }
                else
                {
                    rbNietBetaald.Checked = true;
                }
            }
                

        }

        private void btnAanpassen_Click(object sender, EventArgs e)
        {
            // kijken of alles werd ingevuld
            if (cmbKiesDeelnemer.SelectedIndex != -1 && txtNaam.Text != "" && cmbAfstand.SelectedIndex != -1)
            {
                // Sla alle ontvangen gegevens op in een variabele
                int ontvInd = cmbKiesDeelnemer.SelectedIndex;
                String ontvNm = txtNaam.Text;
                int ontvAfs = 0;
                if (cmbAfstand.SelectedIndex == 0)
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
                if (rbBetaald.Checked)
                {
                    ontvBet = true;
                }

                // Stuur door naar de business om aan te passen
                Program.Aanpassen( ontvInd,  ontvNm, ontvAfs, ontvBet);

                // Bevestig bij de gebruiker
                MessageBox.Show("Deze persoon is aangepast", "succes!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // reset form
                cmbKiesDeelnemer.SelectedIndex = -1;
                cmbKiesDeelnemer.Text = "";
                txtNaam.Text = "";
                cmbAfstand.SelectedIndex = -1;
                cmbAfstand.Text = "";
                rbNietBetaald.Checked = true;
                VulCmb();
            }

            else
            {
                // Foutmelding 
                MessageBox.Show("U heeft niet alles ingevuld!", "Fout!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerwijderen_Click(object sender, EventArgs e)
        {
            // kijken of alles werd ingevuld
            if(cmbKiesDeelnemer.SelectedIndex != -1)
            {
                // sla de ontvangen gegevens op in een variabele
                int ontvInd = cmbKiesDeelnemer.SelectedIndex;

                // Geef de gegevens door naar de business
                Program.Verwijderen(ontvInd);

                // bevestig aan de gebruiker
                MessageBox.Show("Deze persoon is verwijderd", "succes!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // reset form
                cmbKiesDeelnemer.SelectedIndex = -1;
                cmbKiesDeelnemer.Text = "";
                txtNaam.Text = "";
                cmbAfstand.SelectedIndex = -1;
                cmbAfstand.Text = "";
                rbNietBetaald.Checked = true;
                VulCmb();
            }
            else
            {
                // Foutmelding 
                MessageBox.Show("U heeft geen deelnemer geselecteerd", "Fout!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
