using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Movie
{
    public string Title { get; private set; }
    public string Rating { get; private set; }
    public int DurationMinutes { get; private set; }
    public List<string> Tags { get; private set; }
    public double RatingScore { get; private set; }

    private static readonly HashSet<string> AllowedRatings = new HashSet<string>
    {
        "G", "PG", "PG-13", "R"
    };

    public Movie(string title, string rating, int duration, IEnumerable<string> tags, double ratingScore)
    {
        if (!AllowedRatings.Contains(rating.ToUpper()))
            throw new ArgumentException($"Invalid rating '{rating}'. Allowed: {string.Join(", ", AllowedRatings)}");

        Title = title;
        Rating = rating.ToUpper();
        DurationMinutes = duration;
        Tags = tags.Select(t => t.Trim().ToLower()).ToList();
        RatingScore = ratingScore;
    }

    public bool MatchesPreferences(int maxDuration, HashSet<string> allowedRatings, string mood)
    {
        if (!allowedRatings.Contains(Rating)) return false;
        if (DurationMinutes > maxDuration) return false;
        if (!Tags.Contains(mood.ToLower())) return false;
        return true;
    }
}


namespace _16__Movie_Night_Recommender__Rules_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var catalog = new List<Movie>
        {
            new Movie("The Lion King", "G", 88, new[] { "family", "adventure", "happy" }, 8.5),
            new Movie("Inception", "PG-13", 148, new[] { "thriller", "mind-bending", "serious" }, 8.😎,
            new Movie("Finding Nemo", "G", 100, new[] { "family", "adventure", "happy" }, 8.1),
            new Movie("The Dark Knight", "PG-13", 152, new[] { "action", "serious", "dark" }, 9.0),
            new Movie("Inside Out", "PG", 95, new[] { "family", "emotional", "happy" }, 8.2)

            }
            int maxDuration = 100;
            var allowedRatings = new HashSet<string> { "G", "PG" }; 
            string mood = "happy";

            var recommendations = catalog
                .Where(m => m.MatchesPreferences(maxDuration, allowedRatings, mood))
                .OrderByDescending(m => m.RatingScore)
                .ToList();

  
            Console.WriteLine($"Recommended movies for mood '{mood}' (max duration {maxDuration} mins):\n");
            if (recommendations.Count == 0)
            {
                Console.WriteLine("No movies match your preferences.");
            }
            else
            {
                foreach (var movie in recommendations)
                {
                    Console.WriteLine($"{movie.Title} ({movie.Rating}) - {movie.DurationMinutes} mins - Score {movie.RatingScore}");
                }
            }
        }
    }
}




