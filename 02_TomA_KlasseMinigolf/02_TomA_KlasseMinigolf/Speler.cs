using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_TomA_KlasseMinigolf
{
    public class Speler
    {
        // Tom Adriaens
        // 12/11/2026
        // Project minigolf

        // Velden + properties 
        public int _spelerID { get; set; } = -1;
        public String _voornaam { get; set; } = "John";
        public String _familienaam { get; set; } = "Doe";
        public int _totaalSlagen { get; set; } = 0;

        // Functies
        /// <summary>
        /// Maakt de volledige naam van de voornaam en de familienaam
        /// en stuurt deze door
        /// </summary>
        /// <returns></returns>
        public String VolledigeNaam() 
        {
            return $"{_voornaam} {_familienaam}";
        }

        /// <summary>
        /// Geeft alle gegegevens: de volledige naam + het aantalslagen van 
        /// de speler.
        /// </summary>
        /// <returns></returns>
        public String AlleGegevens()
        {
            String antwoord = $"Speler: {VolledigeNaam()} {Environment.NewLine}";
            antwoord += $"      aantal slagen : {_totaalSlagen}";

            return antwoord;
        }

        /// <summary>
        /// past het aantal slagen van de speler aan op basis van de 
        /// ontvangen gegevens
        /// </summary>
        /// <param name="ontvSlg"> het aantal slagen dat toegevoegd moet worden.</param>
        public void SlagenToevoegen(int ontvSlg)
        {
            _totaalSlagen += ontvSlg;
        }

        // Constructors
        public Speler() { }

        public Speler(string ontvVoornaam, string ontvFamilienaam)
        {
            _voornaam = ontvVoornaam;
            _familienaam = ontvFamilienaam;
        }

        public Speler (int ontvId, string ontvVoornaam, string ontvFamilienaam, int ontvAantalSlagen) 
        {
            _spelerID = ontvId;
            _voornaam = ontvVoornaam;
            _familienaam = ontvFamilienaam;
            _totaalSlagen = ontvAantalSlagen;
        }

    }
}
