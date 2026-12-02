using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashCodeOnline
{
    class Problem
    {
        public int N;
       

        public Photo[] photos;

        public List<Tag> tags;

        public List<Slide> slides;
        private List<Slide> orderedSlides;

        public Problem()
        {
            
        }

        public void Solve(string outFileName)
        {
            //CreateSlidesByTags();
            CreateSlidesByPhoto();
            Output(outFileName);
        }

        //private void CreateSlidesByTags()
        //{
        //    var SortedTags = tags.OrderByDescending(t => t.pc);
        //    Photo vert1 = null, vert2 = null;

        //    foreach (Tag t in SortedTags)
        //    {
                

        //        foreach(int p in t.photos)
        //        {
        //            var ph = photos[p];

                    

        //            if(ph.H_V == "H" && !ph.taken)
        //            {
        //                ph.taken = true;

        //                var slide = new Slide();

        //                slide.photos.Add(p);

        //                slides.Add(slide);
        //            }
        //            else
        //            {
        //                if (vert1 == null && !ph.taken)
        //                {
        //                    vert1 = ph;
        //                    vert1.taken = true;
        //                }
        //                else if (vert2 == null && !ph.taken)
        //                {
        //                    vert2 = ph;

        //                    var slide = new Slide();

        //                    slide.photos.Add(vert1.i);
        //                    slide.photos.Add(vert2.i);

        //                    slides.Add(slide);

        //                    vert2.taken = true;

        //                    vert1 = null;
        //                    vert2 = null;
        //                }
        //            }
        //        }
                
        //    }
        //}

        private void CreateSlidesByPhoto()
        {
            List<Photo> photosList;

            Photo vert1 = null, vert2 = null;


            foreach (Photo p in photos)
            {
                var orderedTags = p.tags.OrderBy(t => t);

                foreach (string t in orderedTags)
                {
                    p.concatTags += t + " ";
                }
            }

            photosList = photos.ToList();

            var orderedPhotos = photosList.OrderBy(p => p.H_V).ThenByDescending(p => p.tags.Count).ThenBy(p => p.concatTags);

            foreach(Photo ph in orderedPhotos)
            {
                if (ph.H_V == "H" && !ph.taken)
                {
                    ph.taken = true;

                    var slide = new Slide();

                    slide.photos.Add(ph);

                    slides.Add(slide);
                }
                else
                {
                    if (vert1 == null && !ph.taken)
                    {
                        vert1 = ph;
                        vert1.taken = true;
                    }
                    else if (vert2 == null && !ph.taken)
                    {
                        vert2 = ph;

                        var slide = new Slide();

                        slide.photos.Add(vert1);
                        slide.photos.Add(vert2);

                        slides.Add(slide);

                        vert2.taken = true;

                        vert1 = null;
                        vert2 = null;
                    }
                }
            }

            var unsortedSlides = slides;

            orderedSlides = new List<Slide>();

            int maxScore = 0;
            int maxIndex = 0;

            if (slides.Count == 0) return;

            int sn = 0;
            Slide currSlide = slides[sn];
            orderedSlides.Add(currSlide);
            int slideCount = slides.Count;
            slides.Remove(currSlide);

            int slidePass = 0;

            if (slideCount >= 1000) slidePass = 1000;
            else slidePass = slideCount;

            while (orderedSlides.Count < slideCount)
            {
                maxScore = 0;
                maxIndex = 0;

                int i = 0;

                if (slidePass > slides.Count) slidePass = slides.Count;

                while ( i < slidePass)
                {
                    int score = currSlide.CalcScore(slides[i]);
                    if(score > maxScore)
                    {
                        maxScore = score;
                        maxIndex = i;
                    }
                    i++;
                }

                currSlide = slides[maxIndex];
                orderedSlides.Add(currSlide);
                slides.Remove(currSlide);
                sn = maxIndex;

            }


        }
        
        private void Output(string outFileName)
        {
            // overwrite: appending to an old file from a previous run made the output invalid
            var sb = new StringBuilder();
            sb.AppendLine(orderedSlides.Count.ToString());
            foreach (Slide s in orderedSlides)
                sb.AppendLine(string.Join(" ", s.photos.Select(p => p.i)));
            File.WriteAllText(outFileName, sb.ToString());
        }
    }

    class Slide
    {
        public Slide()
        {
            photos = new List<Photo>();
        }

        public int CalcScore(Slide s)
        {
            int common = Tags.Count(t => s.Tags.Contains(t));
            return Math.Min(common, Math.Min(Tags.Count - common, s.Tags.Count - common));
        }

        private HashSet<string> tagSet;

        // union of the tags of the slide's one or two photos
        public HashSet<string> Tags
        {
            get { return tagSet ?? (tagSet = new HashSet<string>(photos.SelectMany(p => p.tags))); }
        }

        //public List<int> photos;
        public List<Photo> photos;
    }

    class Tag
    {
        public string tagString;
        public int pc;
        public List<int> photos;
    }

    class Photo
    {
        public int i;
        public bool taken;
        public string H_V;
        public int M;
        public List<string> tags;
        public string concatTags; 
        
          
    }



}
