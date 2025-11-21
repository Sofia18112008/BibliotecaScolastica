using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_Scolastica
{
    internal class Libro
    {
        // Attribuiti della classe Libro
        public string Titolo { get; set; }  // Titolo del libro
        public string Autore { get; set; }  // Autore del libro
        public string AnnoDiPubblicazione { get; set; }  // Anno di pubblicazione del libro
        public string Editore { get; set; }  // Editore del libro
        public int NumeroDiPagine { get; set; }  // Numero di pagine del libro

        public Libro(string titolo, string autore, string annoDiPubblicazione, string editore, int numeroDiPagine)
        {
            Titolo = titolo;
            Autore = autore;
            AnnoDiPubblicazione = annoDiPubblicazione;
            Editore = editore;
            NumeroDiPagine = numeroDiPagine;
        }

        public string readingTime()
        {
            string tempoLettura;

            if (NumeroDiPagine <= 100)
            {
                tempoLettura = "Tempo di lettura stimato: 1 ora";
            }
            else if (100 <= NumeroDiPagine && 200 >= NumeroDiPagine)
            {
                tempoLettura = "Tempo di lettura stimato è superiore di 2 ore";
            }
            else
            {
                tempoLettura = "Tempo di lettura stimato: 5 ore o più";
            }
            return tempoLettura;
        }

    }
}
