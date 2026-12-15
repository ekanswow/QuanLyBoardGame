using System.Linq.Expressions;

namespace DAL.Repositories.Interfaces
{
    /// <summary>
    /// Generic Repository Interface chuẩn cho toàn bộ tầng DAL
    /// </summary>
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        T? GetById(object id);
        List<T> Find(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate);
        int Count(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }
}
