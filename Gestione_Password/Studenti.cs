using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestione_Password
{
    internal class Studenti
    {
        public string Nome { get; set; }
        public Studenti(string _nome)
        {
            Nome = _nome;
        }
        

        public void VisualizzaLista(List<string> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("La lista è vuota.");
                return;
            }

            Console.WriteLine("\n--- LISTA STUDENTI ---");
            foreach (string elemento in lista)
            {
                Console.WriteLine(elemento);
            }
        }



        public void InserisciStudente(List<string> lista)
        {
            Console.Write("Inserisci nome studente: ");
            string nome = Console.ReadLine();

            lista.Add(nome);
            Console.WriteLine("Studente aggiunto alla lista!");
        }
        public void CancellaStudente(List<string> lista)
        {
            Console.Write("Inserisci nome studente da cancellare: ");
            string nome = Console.ReadLine();

            if (lista.Remove(nome))
                Console.WriteLine("Studente rimosso!");
            else
                Console.WriteLine("Studente non trovato.");
        }



        public void CercaStudente(List<string> lista)
        {
            Console.Write("Inserisci nome da cercare: ");
            string nome = Console.ReadLine();

            bool trovato = false;

            foreach (string elemento in lista)
            {
                if (elemento.Contains(nome))
                {
                    Console.WriteLine("Trovato: " + elemento);
                    trovato = true;
                }
            }

            if (!trovato)
                Console.WriteLine("Nessun risultato trovato.");
        }
    }
}
