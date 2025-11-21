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
            while (true)
            {
                Console.WriteLine("Benvenuto/a nella Biblioteca Malatestina");
                Console.WriteLine("1. Gestisci Biblioteca");
                Console.WriteLine("2. Aggiungi un libro");
                Console.WriteLine("3. Esci");
                Console.Write("Seleziona un'opzione: ");

                string scelta = Console.ReadLine();

                switch (scelta)
                {
                    case "1":
                        GestisciBiblioteca();
                        break;

                    case "2":
                        AggiungiLibro();
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Opzione non valida. Riprova.");
                        break;
                }
            }
        }
    }
}
