using Microsoft.EntityFrameworkCore;
using ProductManagement.Data;
using ProductManagement.Models.Abstract.Interface;

namespace ProductManagement.Models.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();
        //nesne ekleme metodu
        public void Add(T entity)
        {
            _dbSet.Add(entity);//veritabanına nesneyi ekler
            //_context.SaveChanges();eklenen nesneden sonra veritabanını(belgeyi) yeni(son) haliyle günceller
        }
        public void Save()
        {
            _context.SaveChanges();
        }
        //nesne güncelleme metodu
        public void Update(T entity)
        {
            _dbSet.Update(entity);//veritanındaki nesne üzerinde değişiklik uygular.
            _context.SaveChanges();//güncellenen nesneden sonra veritabanını(belgeyi) yeni(son) haliyle günceller.
        }
        //nesne silme metodu
        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
            }
        }
        public T GetById(int id) => _dbSet.Find(id);
    }
}
