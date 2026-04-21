namespace JokesApplication.Models
{
    public class Comment
    {
        public int ID { get; set; }
        public string Content { get; set; }
        public DateTime DateTime { get; set; }
        public int JokeID{ get; set; }
        public Jokes Jokes { get; set; }
    }
}