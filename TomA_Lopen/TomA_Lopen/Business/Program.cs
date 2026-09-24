using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TomA_Lopen
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmStart());
        }

        // Velden
        static private List<Deelnemer> _deelnemers = new List<Deelnemer>();

        // Functies
        /// <summary>
        /// Ontvangt een naam, afstand en of er betaald is en voegt de deelnemer 
        /// toe in de lijst.
        /// </summary>
        /// <param name="ontvNaam"></param>
        /// <param name="ontvAfst"></param>
        /// <param name="ontvBetaald"></param>
        static public void Inschrijven(String ontvNaam, int ontvAfst, bool ontvBetaald)
        {
            // Maak een nieuwe object aan van de klasse met de juiste constructor
            Deelnemer nieuweInschrijving = new Deelnemer(ontvNaam, ontvAfst, ontvBetaald);

            // voeg de nieuwe deelnemer toe aan de lijst
            _deelnemers.Add(nieuweInschrijving);

        }

        /// <summary>
        /// Ontvangt nieuwe gegevens uit de GUI, maakt een nieuwe object aan en 
        /// overschrijft het juiste object in de lijst.
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <param name="ontvNaam"></param>
        /// <param name="ontvAfst"></param>
        /// <param name="ontvBetaald"></param>
        static public void Aanpassen(int ontvIndex, String ontvNaam, int ontvAfst, bool ontvBetaald)
        {
            // Maak een nieuwe object aan van de klasse met de juiste constructor
            Deelnemer aangepasteInschrijving = new Deelnemer(ontvNaam, ontvAfst, ontvBetaald);

            // Overschrijf de oude deelnemer in de lijst
            _deelnemers[ontvIndex] = aangepasteInschrijving;
        }

        /// <summary>
        /// Krijgt de index van een object en verwijdert het uit gde lijst
        /// </summary>
        /// <param name="ontvIndex"></param>
        static public void Verwijderen(int ontvIndex)
        {
            // Verwijder de inschrijving
            _deelnemers.RemoveAt(ontvIndex);
        }
        /// <summary>
        /// Geeft een lijst door met alle namen van de deelnemers
        /// </summary>
        /// <returns></returns>
        static public List<String> Deelnemers()
        {
            // Maak een nieuwe lijst aan 
            List<String> antwoord = new List<string>();

            // Overloop de lijst met deelnemers
            // niet vergeten dat d een afzonderlijk object is waarin 1 voor 1 de objecten 
            // Van de lijst deelnemers wordt in gekopieerd
            foreach (Deelnemer d in _deelnemers)
            {
                // Neem de naam van de deelnemer (object) en voeg deze toe aan 
                // de antwoordlijst.
                antwoord.Add( d._naam);
            }

            // return de antwoord lijst.
            return antwoord;
        }

        /// <summary>
        /// Stuurt een string door met alle gegevens van alle objecten 
        /// maar mooi geordend
        /// </summary>
        /// <returns></returns>
        static public String AlleGegevens()
        {
            // maak de antwoord variabele aan 
            String antwoord = null;

            // Overloop de lijst met deelnemers
            foreach (Deelnemer d in _deelnemers)
            {
                // Neem de naam van de deelnemer (object) en voeg deze toe aan 
                // de antwoordlijst.
                antwoord += d.AlleGegevens();
            }

            // return de antwoord variabele
            return antwoord;
        }

        /// <summary>
        /// Geeft van 1 specifieke deelnemer weer welke afstand hij loopt en 
        /// of hij wel of niet betaald heeft.
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <returns></returns>
        static public String Geg1Deeln(int ontvIndex)
        {
            String antwoord = null;

            antwoord = _deelnemers[ontvIndex].AfstEnBetaald();

            return antwoord;
        }

        /// <summary>
        /// stuurt de gegevens van 1 deelnemer door
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <returns></returns>
        static public Deelnemer GegDeelnemer(int ontvIndex)
        {
            return _deelnemers[ontvIndex];
        }


    }
}
