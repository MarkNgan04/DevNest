using DevNest.Models; 

namespace DevNest.ViewModels 
{
    public class ProfileViewModel
    {
        public List<Certificate> Certifications { get; set; }
        public List<Achievement> Achievements { get; set; }
    }
}