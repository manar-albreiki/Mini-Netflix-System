using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project01
{
    internal class User
    {
        private List<Movie> watchedMovies = new List<Movie>();
        public string Name { get; set; }

        public int WatchCount { get; private set; }

        public User(string name)
        {
            Name = name;
            WatchCount = 0;
        }
        

        public void WatchMovie(Movie movie)
        {
            WatchCount++;
            watchedMovies.Add(movie);

            Console.WriteLine(Name + " is watching " + movie.Title);
        }
        public void RateMovie(Movie movie, int rate)
        {
            
            if (rate >= 1 && rate <= 10)
            {
                
                movie.Rate = rate;
            }
            else
            {
                Console.WriteLine("Invalid rating! Must be between 1 and 10");
            }
        }
        public List<Movie> GetWatchedMovies()
        {
            return watchedMovies;
        }

    }
}
