using System;
namespace Es1
{
    class Program
    {
        static void Main(string[] args)
        {
            float a, b, c, d, s1, s2;
            s1 = 0;
            Console.WriteLine("Con questo codice si calcola, dove possibile, il risultato di un'equazione di secondo grado");
            Console.WriteLine("Inserisci il valore della a");
            a = float.Parse(Console.ReadLine());
            Console.WriteLine("Inserisci il valore della b");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Inserisci il valore della c");
            c = float.Parse(Console.ReadLine());
            d = b * b - 4 * a * c;
            if(a == 0)
            {
                if (b == 0)
                {
                    Console.WriteLine("Equazione impossibile");
                }
                else
                {
                    Console.WriteLine("L'equazione è di primo grado");
                    s1 = -c / b;
                    Console.WriteLine("La soluzione è:" + s1);
                }
            }
            else if (b == 0)
            {
                if (a > 0 && c < 0 || a < 0 && c > 0)
                {
                    
                    s1 = (float)Math.Sqrt(-c / a);
                    Console.WriteLine("La prima soluzione è:  " + s1);
                    Console.WriteLine("La seconda soluzione è:  " + -s1);
                }
                else
                {
                    
                    Console.WriteLine("L'equazione è impossibile");
                }


            }
            else if(c == 0)
            {
                Console.WriteLine("La prima soluzione è 0");
                s2 = -b / a;
                Console.WriteLine("La seconda soluzione è:" + s2);
            }
            else if (d > 0)
            {
                Console.WriteLine("L'equazione ha due soluzioni reali distinte");
                s1 = (float)(-b + Math.Sqrt(d)) / (2 * a);
                Console.WriteLine("Prima soluzione:" + s1);
                s2 = (float)(-b - Math.Sqrt(d)) / (2 * a);
                Console.WriteLine("Seconda soluzione:" + s2);
            }
            else if (d == 0)
            {
                Console.WriteLine("L'equazione ha due soluzioni coincidenti");
                s1 = -b / (2 * a);
                Console.WriteLine("Le due soluzioni coincidenti sono:" + s1);
            }
            else
            {
                Console.WriteLine("Non ci sono soluzioni possibili");
            }


        }
    }
}
