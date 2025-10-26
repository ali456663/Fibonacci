using System;
using System;
using System.Collections.Generic;

namespace FibonacciApp
{
    public class Fibonacci
    {
        public static void Main(string[] args)
        {
            Fibonacci fibonacci = new Fibonacci();

            // Anropa första metoden här
            List<int> sequence = fibonacci.GenerateSequence(10);
            Console.WriteLine("Fibonacci-sekvens (första 10 talen):");
            Console.WriteLine(string.Join(", ", sequence));

            // Anropa andra metoden här
            int nthNumber = fibonacci.GetNthNumber(4);
            Console.WriteLine($"\nDet 4:e Fibonacci-talet är: {nthNumber}");

            // Ytterligare test för att visa att det fungerar
            nthNumber = fibonacci.GetNthNumber(7);
            Console.WriteLine($"Det 7:e Fibonacci-talet är: {nthNumber}");
        }

        // Första metoden: Genererar Fibonacci-sekvens
        public List<int> GenerateSequence(int count)
        {
            List<int> sequence = new List<int>();

            if (count <= 0)
                return sequence;

            if (count >= 1)
                sequence.Add(0);
            if (count >= 2)
                sequence.Add(1);

            for (int i = 2; i < count; i++)
            {
                int nextNumber = sequence[i - 1] + sequence[i - 2];
                sequence.Add(nextNumber);
            }

            return sequence;
        }

        // Andra metoden: Beräknar det n-te Fibonacci-talet
        public int GetNthNumber(int n)
        {
            if (n <= 0)
                return 0;
            if (n == 1)
                return 0;
            if (n == 2)
                return 1;

            int a = 0;
            int b = 1;
            int result = 0;

            for (int i = 3; i <= n; i++)
            {
                result = a + b;
                a = b;
                b = result;
            }

            return result;
        }
    }
}
