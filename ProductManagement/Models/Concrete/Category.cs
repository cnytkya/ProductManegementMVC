using ProductManagement.Models.Abstract;

namespace ProductManagement.Models.Concrete
{
    public class Category : BaseEntity
    {
        public ICollection<Product> Products { get; set; }//Bir kategori birden çok ürüne sahip olabilir. bire-çok ilişki.
    }
}
