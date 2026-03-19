namespace DevNest.Models
{
    public class Certificate
    {
       public int Id { get; set; }
       public string ShortDescription { get; set; }
       public string Title { get; set; }
       public DateTime Year { get; set; }
       public string ImageUrl {get; set;}
        public string FileUrl { get; set; }
    }
}