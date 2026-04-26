namespace MaiMohamedTrialAW2.Repo
{
    public interface IGenRepo<T> where T : class
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Edit(T entity);
        void Delete(int id);
        void Save();
    }
}
