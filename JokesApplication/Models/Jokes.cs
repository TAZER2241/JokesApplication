namespace JokesApplication.Models
{
    public class Jokes
    {
        public int Id { get; set; }
        public string JokeQuestion { get; set; }
        public string JokeAnswer { get; set; }
        public int Likes { get; set; } = 0;
        public int Dislikes { get; set; } = 0;

        public List<Comment> Comment { get; set; } = new List<Comment>();
        public Jokes ()
        {

        }
    }
}
