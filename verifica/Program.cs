using System.Security.Cryptography;

namespace verifica
{
    internal class Program
    {
        // funzione esercizio 1
        static bool verifica(string parola)
        {
            for (int i = 0; i < parola.Length; i++)
            {
                for (int j = 0; j < parola.Length; j++)
                {
                    if (i != j)
                    { 
                        if (parola[i] == parola[j])
                        {
                            return false;
                        }
                    }
                }             
            }
            return true;
        }

        //funzione esercizio 2
        static string genera(string frase)
        {
            frase = frase.Trim();
            string risultato = "";
            for (int i = 0; i < frase.Length; i++)
            {
                for (int j = 0; j < frase.Length; j++) 
                {
                    if (i != j)
                    {
                        if (frase[i] == frase[j])
                        {
                            
                        }
                    }
                }

            }
            return frase;
        }



        
        static void Main(string[] args)
        {
            //esercizio 1
            string parola = "vangogh";
            verifica(parola);

            if (verifica(parola) == false) 
            {
                Console.WriteLine("false");
            }
            else
            {
                Console.WriteLine("true");
            }

            //esercizio 2
            string frase = "CIO CHE E FATTO CON AMORE E BEN FATTO";
            genera(frase);
            Console.WriteLine(frase);
        }
    }
}
