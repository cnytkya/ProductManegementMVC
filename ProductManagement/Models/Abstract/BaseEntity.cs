using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models.Abstract
{
    //bu sınıf birden çok sınıf tarafından kalıtım(inheritance) alınabilir.
    public abstract class BaseEntity //abstract(soyut) sınıf: abstract sınıflardan nesne üretilemez.
    {
        //[Key]
        public int Id { get; set; }//benzersiz(uniq) kimlik(identity). Primary key, yani bir bir artan.
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz")]
        public string Name { get; set; }//Yşil izgiler hata değildir,c# uyarıyor. burda Name alanı boş bırakılsın mı? diye soruyor. Eğer string? yaparsan bu alan boş bırakılabilir demiş olursun.
        public DateTime CraetedDate { get; set; } = DateTime.Now;
    }
}
