using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using _02_TomA_KlasseMinigolf;

namespace _03_TomA_Minigolf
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
            Application.Run(new SpelFormulier());
        }

        // Velden
        static List<Speler> _spelers = new List<Speler>();
        static MijnDB _database = new MijnDB();
       

        // Functies 
        /// <summary>
        /// Het spel wordt gereset, de gegevens in de database worden verwijderd
        /// </summary>
        static public void ResetSpel()
        {
            // Roep de reset functie op uit onze persistent laag
            _database.DbReset();

            // vul de lijst opnieuw zodat de spelers uit de lijst zijn
            VulLijst();
        }

        /// <summary>
        /// Haalt de gegevens uit de databank 
        /// </summary>
        static public void VulLijst()
        {
            _spelers = _database.GetSpelers();

        }

        /// <summary>
        /// ontvangt de gegevens van de gebruiker 
        /// maakt er een object van 
        /// stuut dit door naar de database
        /// </summary>
        /// <param name="ontvVoorn">voornaam van de speler</param>
        /// <param name="ontvFamiln">familienaam van de speler</param>
        static public void ToevoegenSpeler(String ontvVoorn, String ontvFamiln)
        {
            // nieuw object maken 
            Speler nieuweSpeler = new Speler(ontvVoorn, ontvFamiln);

            // stuur dit door naar de persistent
            _database.DbToevoegenSpeler(nieuweSpeler);

            // pas de lijst met spelers aan 
            VulLijst();

        }

        /// <summary>
        /// stuurt een lijst door met de volledige naam van alle gebruikers
        /// </summary>
        /// <returns></returns>
        static public List<String> StuurSpelersDoor()
        {
            List<string> antwoord = new List<string>();

            // zorg dat de lijst gevuld is met de nieuwste gegevens uit de database
            VulLijst();

            // overloop de lijst met spelers en voeg hun naam toe aan de nieuwe lijst 
            foreach(Speler s in _spelers)
            {
                // neem de naam van de speler en voeg hem toe aan de lijst
                antwoord.Add(s.VolledigeNaam());
            }

            // stuur het antwoord door
            return antwoord;
        }

        /// <summary>
        /// ontvangt de gegevens van de gebruiker 
        /// maakt er een juist object van
        /// stuurt dit door naar de database
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <param name="ontvVoorn"></param>
        /// <param name="ontvFamiln"></param>
        static public void AanpassenSpeler(int ontvIndex, String ontvVoorn, String ontvFamiln)
        {
            // maak een nieuw object aan 
            Speler nieuweSpeler = new Speler(_spelers[ontvIndex]._spelerID,ontvVoorn, ontvFamiln, _spelers[ontvIndex]._totaalSlagen);

            // doorsturen naar database
            _database.DbAanpassenSpeler(nieuweSpeler);

            // Zorg dat de lijst met spelers aangepast wordt
            VulLijst();

            /*
                // andere methode
                _spelers[ontvIndex]._voornaam = ontvVoorn;
                _spelers[ontvIndex]._familienaam = ontvFamiln;

                // andere methode doorsturen
                _database.DbAanpassenSpeler(_spelers[ontvIndex]);
            */

        }

        /// <summary>
        /// Verwijderd de gekozen speler uit de database
        /// update de lijst met spelers
        /// </summary>
        /// <param name="ontvIndex"></param>
        static public void Verwijderen(int ontvIndex)
        {
            // verwijderen uit database
            _database.DbVerwijderSpeler(_spelers[ontvIndex]);

            // update de lijst met spelers 
            VulLijst();
        }

        /// <summary>
        /// ontvangt de extra slagen voor de gebruiker en past dit aan in de database
        /// 
        /// </summary>
        /// <param name="aantalSlagen"></param>
        static public void VoegSlagenToe(int ontvIndex, int aantalSlagen)
        {
            // voeg de slagen toe bij de juiste speler 
            _spelers[ontvIndex].SlagenToevoegen(aantalSlagen);

            // update deze speler in de database 
            _database.DbAanpassenSpeler(_spelers[ontvIndex]);
        }

        /// <summary>
        ///  overloop de lijst met spelers en voor hun volledige gegevens toe aan de string
        /// </summary>
        /// <returns></returns>
        static public String ToonGegevens()
        {
            // maak de return value
            String antwoord = "";

            // overloop de lijst
            foreach(Speler s in _spelers)
            {
                // neem alle gegevens van de speler en voeg ze toe aan de 
                // antwoordstring zonder hem volledig te overschrijven


                antwoord += s.AlleGegevens();
            }

            // stuur het antwoord door
            return antwoord;
        }


    }
}
