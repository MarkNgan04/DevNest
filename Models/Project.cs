namespace DevNest.Models
{
    public class Project
    {
        public int Id {get; set;}
        public string Title {get; set;}
        public string ShortDescription {get; set;}
        public string Description {get; set;}
        public DateTime DateCreated {get; set;}
        public string TechStack {get; set;}
        public string ImageUrl {get; set;}
        public string Link {get; set;}
    }
}