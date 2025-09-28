namespace ProductManagement.Models
{
    //bu sınıf birden çok sınıf tarafından kalıtım(inheritance) alınabilir.
    public abstract class BaseEntity //abstract(soyut) sınıf: abstract sınıflardan nesne üretilemez.
    {
        public int Id { get; set; }//benzersiz(uniq) kimlik(identity)
        public string Name { get; set; }
        public DateTime CraetedDate { get; set; } = DateTime.Now;
    }
}
