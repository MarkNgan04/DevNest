using System.ComponentModel.DataAnnotations.Schema;
namespace DevNest.Models
{
    public class Project
    {
    public int Id {get; set;}
    public string Title {get; set;}
    public string Info {get; set;}
    public string Description {get; set;}
    public string WorkType {get; set;}
    public string ProjectType {get; set;}

    public string TechStack { get; set; }  

        public DateTime StartYear{get;set;}
    public DateTime EndYear { get; set; }
    public string ImageUrl {get; set;}
    public string FileUrl {get; set;}
    }
}