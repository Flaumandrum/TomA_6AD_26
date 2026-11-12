using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _02_TomA_KlasseMinigolf
{
    public class MijnDB
    {
        // Velden
        static String _mijnPad = "";
        OleDbConnection _mijnConnectie = new OleDbConnection(_mijnPad);

        // Methode
        /// <summary>
        /// Stuurt een list door met objecten van alle spelers uit de databank
        /// </summary>
        /// <returns></returns>
        public List<Speler> GetSpelers()
        {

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
        }

        /// <summary>
        /// Update een speler in de databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void DbAanpassenSpeler(Speler ontvSpeler)
        {

        }

        /// <summary>
        /// Verwijdert een speler uit de databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void DbVerwijderSpeler(Speler ontvSpeler)
        {

        }

        public void DbReset()
        {

        }


    }
}
