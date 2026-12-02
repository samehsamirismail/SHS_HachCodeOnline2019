using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HashCodeOnline
{
    // Checks an output file against the Hash Code 2019 rules and returns its score.
    static class Scorer
    {
        public static long Score(Problem input, string outFileName)
        {
            string[] lines = File.ReadAllLines(outFileName);
            int count = int.Parse(lines[0].Trim());
            if (lines.Length - 1 < count) throw new InvalidDataException("Fewer slide lines than the slide count");

            var used = new HashSet<int>();
            var slides = new List<HashSet<string>>();
            for (int k = 1; k <= count; k++)
            {
                int[] ids = lines[k].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
                bool ok = (ids.Length == 1 && input.photos[ids[0]].H_V == "H")
                       || (ids.Length == 2 && ids.All(i => input.photos[i].H_V == "V"));
                if (!ok) throw new InvalidDataException("Invalid slide on line " + (k + 1));
                foreach (int i in ids)
                    if (!used.Add(i)) throw new InvalidDataException("Photo " + i + " used twice");
                slides.Add(new HashSet<string>(ids.SelectMany(i => input.photos[i].tags)));
            }

            long score = 0;
            for (int k = 0; k + 1 < slides.Count; k++)
            {
                int common = slides[k].Count(t => slides[k + 1].Contains(t));
                score += Math.Min(common, Math.Min(slides[k].Count - common, slides[k + 1].Count - common));
            }
            return score;
        }
    }
}
