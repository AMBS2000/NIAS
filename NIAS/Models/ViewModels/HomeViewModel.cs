using NIAS.Models;

namespace NIAS.ViewModels
{
    public class HomeViewModel
    {
        public List<Banner> Banners { get; set; } = new();
        public List<NewsEvent> NewsEvents { get; set; } = new();
        public Statistic Statistics { get; set; } = new();
    }
}
