
using MaiMohamedTrialAW2.Data;

namespace MaiMohamedTrialAW2.Repo
{
    public class GenRepo<T> : IGenRepo<T> where T : class
    {
        private readonly AppDbContext _dp;
        public GenRepo(AppDbContext dp)
        {
            _dp = dp;
        }

        public void Add(T entity)
        {
           _dp.Add(entity);
            _dp.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _dp.Set<T>().Find(id);
            _dp.Remove(entity);
            _dp.SaveChanges();

        }

        public void Edit(T entity)
        {
            _dp.Update(entity);
            _dp.SaveChanges();
        }

        public List<T> GetAll()
        {
            return _dp.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _dp.Set<T>().Find(id);
        }
        public void Save()
        {
            _dp.SaveChanges();
        }
    }
}
