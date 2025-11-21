using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_Scolastica
{
    internal class Biblioteca
    {
        public string Nome { get; set; }    // Nome della biblioteca
        public string Indirizzo { get; set; }   // Indirizzo della biblioteca
        public int OrarioDiApertura { get; set; }   // Orario di apertura della biblioteca
        public int OrarioDiChiusura { get; set; }   // Orario di chiusura della biblioteca
        public List<Libro> Libri { get; set; }  // Elenco dei libri presenti nella biblioteca

        public Biblioteca(string nome, string indirizzo, int orarioDiApertura, int orarioDiChiusura) 
        {
            Nome = nome;    
            Indirizzo = indirizzo;
            OrarioDiApertura = orarioDiApertura;
            OrarioDiChiusura = orarioDiChiusura;
        }

        public void RimuoviLibro(Libro libro) // Rimuovi un libro
        {
            Libri.Remove(libro);
        }

        public void AggiungiLibro(Libro libro)
        {
            Libri.Add(libro);
        }
    }
}
