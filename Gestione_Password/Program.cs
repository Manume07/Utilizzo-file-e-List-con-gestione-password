using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.Marshalling;

namespace Gestione_Password
{
    internal class Program
    {
        static string filePath = "credenziali.txt";
        static List<string> listaStudenti = new List<string>();
        static Studenti Studenti = new Studenti(_nome: "");
        static void Main(string[] args)
        {
            
            
            Console.WriteLine("Benvenuto nel Gestore di Credenziali!");
            CaricaUtente();

            int scelta;
            do
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1) Visualizza lista");
                Console.WriteLine("2) Inserisci nuovo studente");
                Console.WriteLine("3) Cancella studente");
                Console.WriteLine("4) Cerca studente");
                Console.WriteLine("0) Esci");
                Console.Write("Scelta: ");
                scelta = int.Parse(Console.ReadLine());

                switch (scelta)
                {
                    case 1:
                        Studenti.VisualizzaLista(listaStudenti);
                        break;

                    case 2:
                        Studenti.InserisciStudente(listaStudenti);
                        break;

                    case 3:
                        Studenti.CancellaStudente(listaStudenti);
                        break;

                    case 4:
                        Studenti.CercaStudente(listaStudenti);
                        break;
                }

            } while (scelta != 0);
        }

        // --- FUNZIONI ---

        static void CaricaUtente()
        {
            string NomeUtente, Password;
            bool accessoRiuscito = false;
            Console.WriteLine("Inserisci il nome utente");
            NomeUtente = Console.ReadLine();
            Console.WriteLine("Inserisci la password");
            Password = Console.ReadLine();
            if (string.IsNullOrEmpty(NomeUtente) || string.IsNullOrEmpty(Password))
            {
                Console.WriteLine("Nome utente o password non possono essere vuoti.");
                return;
            }
            using (StreamReader sr = new StreamReader(filePath, true))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    if (parts[0] == NomeUtente && parts[1] == "SECRET_" + Password)
                    {
                        Console.WriteLine("Accesso riuscito!");
                        accessoRiuscito = true;
                        return;
                    }
                }
            }
            if (!accessoRiuscito)
            {
                Console.WriteLine("Accesso negato. Credenziali non valide, procedo con la registrazione");
                string passwordSegreta = "SECRET_" + Password;

                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine($"{NomeUtente};{passwordSegreta}");
                }

                Console.WriteLine("Credenziali salvate correttamente!");
                
            }
            
        }

        

        

        

        

        
    }
}
