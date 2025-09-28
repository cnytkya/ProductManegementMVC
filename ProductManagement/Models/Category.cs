namespace ProductManagement.Models
{
    public class Category : BaseEntity
    {
        public ICollection<Product> Products { get; set; }//Bir kategori birden çok ürüne sahip olabilir. bire-çok ilişki.
    }
}
