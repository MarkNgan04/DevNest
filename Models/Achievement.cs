namespace DevNest.Models
{   
    public class Achievement
    {
       public int Id { get; set; }
       public string Title { get; set; }
       public string Company { get; set; }
       public DateTime StartYear { get; set; }
       public DateTime EndYear { get; set; }
       public string ImageUrl {get; set;}
    }

}