using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_Scolastica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca("Biblioteca Malatestiana", "Via della Repubblica");

            biblioteca.Libri = new List<Libro>();
            Libro libro1 = new Libro("Novecento", "Francesco Sassi", "1234567890");
            Libro libro2 = new Libro("La fattoria degli animali", "George Orwell", "0987654321");
            biblioteca.AggiungiLibro(libro1);
            biblioteca.AggiungiLibro(libro2);
            Console.WriteLine("Libri nella biblioteca:");

            foreach (var libro in biblioteca.Libri)
            {
                Console.WriteLine($"{libro.Titolo} di {libro.Autore}");
            }

            biblioteca.RimuoviLibro(libro1);
            Console.WriteLine("\nDopo la rimozione di un libro:");

            foreach (var libro in biblioteca.Libri)
            {
                Console.WriteLine($"{libro.Titolo} di {libro.Autore}");
            }
        }
    }
}
