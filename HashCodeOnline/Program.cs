using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashCodeOnline
{
    class Program
    {
        static void Main(string[] args)
        {
            // pass input files as arguments, or run all five data sets
            string[] inputs = args.Length > 0 ? args : new[]
            {
                "a_example.txt", "b_lovely_landscapes.txt", "c_memorable_moments.txt",
                "d_pet_pictures.txt", "e_shiny_selfies.txt"
            };

            long total = 0;
            foreach (string input in inputs)
            {
                string output = Path.ChangeExtension(input, ".out");
                new InputReader(input).ReadInput().Solve(output);
                long score = Scorer.Score(new InputReader(input).ReadInput(), output);
                total += score;
                Console.WriteLine(output + " score: " + score);
            }
            Console.WriteLine("Total score: " + total);
        }
    }
}
