using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _02_TomA_KlasseMinigolf
{
    public class MijnDB
    {
        // Velden
        static String _mijnPad = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\tomad\Desktop\6AD_Dec_Opg\minigolf.accdb";
        OleDbConnection _mijnConnectie = new OleDbConnection(_mijnPad);

        // Methode
        /// <summary>
        /// Stuurt een list door met objecten van alle spelers uit de databank
        /// </summary>
        /// <returns></returns>
        public List<Speler> GetSpelers()
        {
            List<Speler> antwoord = new List<Speler>();

            // maak de sql aan 
            String sql = "SELECT SpelerID, Voornaam, Familienaam, TotaalSlagen" +
                " FROM Speler";

            // Maak het commando
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            // Maak een datareader aan zonder initialisatie
            OleDbDataReader mijnReader;

            // Open connectie
            _mijnConnectie.Open();

            // Ik initialiseer mijn reader
            mijnReader = mijnComm.ExecuteReader();

            // Kijk of de reader nog of al bezig is
            while(mijnReader.Read())
            {
                // Vang de gegevens uit de database op
                // Converteer ze naar het juiste datatype 
                // Sla ze op in een variabele
                int ontvId = Convert.ToInt32(mijnReader["SpelerID"]);
                String ontvVn = Convert.ToString(mijnReader["Voornaam"]);
                String ontvFn = Convert.ToString(mijnReader["Familienaam"]);
                int ontvSlg = Convert.ToInt32(mijnReader["TotaalSlagen"]);

                // Maak een object van type speler
                Speler nieuweSpeler = new Speler(ontvId, ontvVn, ontvFn, ontvSlg);

                // toevoegen aan lijst
                antwoord.Add(nieuweSpeler);
            }

            // sluit de connectie  
            _mijnConnectie.Close();

            return antwoord;
        }

        /// <summary>
        /// Voegt een speler toe in de databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void DbToevoegenSpeler(Speler ontvSpeler)
        {
            // haal de gegevens object 
            string voornaam = ontvSpeler._voornaam;
            string familienaam = ontvSpeler._familienaam;

            // Maak je de sql
            String sql = $"INSERT INTO Speler (Voornaam, Familienaam) VALUES ('{voornaam}', '{familienaam}')";
            
            // maak een commando dat deze sql uitvoerd in onze database
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            // Open connectie met de DB
            _mijnConnectie.Open();

            // Het commando haalt niets uit de database en 
            // moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            // Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        /// <summary>
        /// Update een speler in de databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void DbAanpassenSpeler(Speler ontvSpeler)
        {
            // haal de gegevens object 
            int id = ontvSpeler._spelerID;
            string voornaam = ontvSpeler._voornaam;
            string familienaam = ontvSpeler._familienaam;
            int aantalSlagen = ontvSpeler._totaalSlagen;

            // Maak je de sql
            String sql = $"UPDATE Speler SET Voornaam = '{voornaam}', " +
                $"Familienaam = '{familienaam}', TotaalSlagen = {aantalSlagen}" +
                $"WHERE SpelerID = {id}";

            // maak een commando dat deze sql uitvoerd in onze database
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            // Open connectie met de DB
            _mijnConnectie.Open();

            // Het commando haalt niets uit de database en 
            // moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            // Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        /// <summary>
        /// Verwijdert een speler uit de databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void DbVerwijderSpeler(Speler ontvSpeler)
        {
            // haal de gegevens object 
            int id = ontvSpeler._spelerID; 

            // Maak je de sql
            String sql = $"DELETE FROM Speler WHERE SpelerID = {id}";

            // maak een commando dat deze sql uitvoerd in onze database
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            // Open connectie met de DB
            _mijnConnectie.Open();

            // Het commando haalt niets uit de database en 
            // moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            // Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        public void DbReset()
        {
            
            // Maak je de sql
            String sql = $"DELETE FROM Speler";

            // maak een commando dat deze sql uitvoerd in onze database
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            // Open connectie met de DB
            _mijnConnectie.Open();

            // Het commando haalt niets uit de database en 
            // moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            // Sluit connectie met de DB
            _mijnConnectie.Close();
        }


    }
}
