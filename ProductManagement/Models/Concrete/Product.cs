using ProductManagement.Models.Abstract;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models.Concrete
{
    public class Product : BaseEntity
    {
        public decimal Price { get; set; }//finansal değerler için decimal
        [Required(ErrorMessage = "Stok alanı doldurulması zorunlu bir alandır.")]
        public int Stock { get; set; }
        
        //foreign key(navigation property)
        public int CategoryId { get; set; }//hangi ürün hangi kategoriye ait
        public Category Category { get; set; }//Her ürünün bir kategorisi vardır. Bire-bir ilişki
    }
}
//sql server veriabanı için: sqlserver paketi 
//add-migration için: tools paketi 
//update-database için: tools paketi 
//DbContext için: ...core paketi 
