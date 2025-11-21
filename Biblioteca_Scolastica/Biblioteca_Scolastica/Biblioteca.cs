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
        public string Nome { get; set; }
        public string Indirizzo { get; set; }
        public int OrarioDiApertura { get; set; }
        public int OrarioDiChiusura { get; set; }
        public List<Libro> Libri { get; set; }

        public Biblioteca(string nome, string indirizzo, int orarioDiApertura, int orarioDiChiusura) 
        {
            Nome = nome;
            Indirizzo = indirizzo;
            OrarioDiApertura = orarioDiApertura;
            OrarioDiChiusura = orarioDiChiusura;
        }
           
        public void AggiungiLibro(Libro libro)
        {
            Libri.Add(libro);
        }

        public void RimuoviLibro(Libro libro)
        {
            Libri.Remove(libro);
        }
    }
}
