using HPlusSport.api.Models;

namespace HPlusSport.api.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;   // ✅ FIX

        public virtual List<Product> Products { get; set; } = new List<Product>();
    }
}