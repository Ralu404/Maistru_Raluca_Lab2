using Maistru_Raluca_Lab2.Models;

namespace Maistru_Raluca_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}