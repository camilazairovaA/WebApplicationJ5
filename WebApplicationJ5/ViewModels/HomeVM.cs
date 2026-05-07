using WebApplicationJ5.Models;

namespace WebApplicationJ5.ViewModels
{
    public class HomeVM
    {
        public List<Slider> Sliders { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}