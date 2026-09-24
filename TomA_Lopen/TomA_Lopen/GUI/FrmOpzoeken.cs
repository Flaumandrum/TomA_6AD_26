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
    public partial class FrmOpzoeken : Form
    {
        public FrmOpzoeken()
        {
            InitializeComponent();
        }

        private void btnAnnuleren_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmOpzoeken_Load(object sender, EventArgs e)
        {
            VulCmb();
            PasUitzichtAan(1);
        }

        void VulCmb()
        {
            // haal lijst op 
            List<String> namen = Program.Deelnemers();

            // maak cmb leeg
            cmbKiesDeelnemer.Items.Clear();

            // overloop de lijst met namen en steek ze 1 voor 1 in de cmb
            foreach (String s in namen)
            {
                cmbKiesDeelnemer.Items.Add(s);
            }


        }
        /// <summary>
        /// Deze functie past het uitzicht aan afhankelijk van de gekozen optie
        /// </summary>
        /// <param name="versie"></param>
        void PasUitzichtAan(int versie)
        {
            // Reset de tekstbox waarin de gegevens worden getoond
            txtToon.Text = "";

            if(versie == 1) // Alle deelnemers
            {
                lblKiesDeelnemer.Visible = false;
                cmbKiesDeelnemer.Visible = false;

                lblToon.Location = new Point(17, 98);
                txtToon.Location = new Point(12, 134);
                Size = new Size(536, 435);
            }
            else // 1 deelnemer
            {
                lblKiesDeelnemer.Visible = true;
                cmbKiesDeelnemer.Visible = true;

                lblToon.Location = new Point(17, 160);
                txtToon.Location = new Point(12, 196);
                Size = new Size(536, 497);
            }
        }

        private void btnAlleDeelnemers_Click(object sender, EventArgs e)
        {
            PasUitzichtAan(1);

            // Haal de gegevens uit de business
            txtToon.Text= Program.AlleGegevens();

        }

        private void btn1Deelnemer_Click(object sender, EventArgs e)
        {
            PasUitzichtAan(2);

        }

        private void cmbKiesDeelnemer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Toon de gegevens van de juiste persoon
            txtToon.Text = Program.Geg1Deeln(cmbKiesDeelnemer.SelectedIndex);
        }
    }
}
