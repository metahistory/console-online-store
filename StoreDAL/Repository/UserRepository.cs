using Microsoft.EntityFrameworkCore;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

namespace StoreDAL.Repository
{
    public class UserRepository : AbstractRepository, IUserRepository
    {
        private readonly DbSet<User> dbSet;

        public UserRepository(StoreDbContext context)
            : base(context)
        {
            ArgumentNullException.ThrowIfNull(context);
            this.dbSet = context.Set<User>();
        }

        public void Add(User entity)
        {
            this.dbSet.Add(entity);
            this.context.SaveChanges();
        }

        public void Delete(User entity)
        {
            this.dbSet.Remove(entity);
            this.context.SaveChanges();
        }

        public void DeleteById(int id)
        {
            var entity = this.dbSet.Find(id);
            if (entity != null)
            {
                this.dbSet.Remove(entity);
                this.context.SaveChanges();
            }
        }

        public IEnumerable<User> GetAll()
        {
            return this.dbSet.ToList();
        }

        public IEnumerable<User> GetAll(int pageNumber, int rowCount)
        {
            int offset = CalculateOffset(pageNumber, rowCount);
            return this.dbSet.Skip(offset).Take(rowCount);
        }

        public User GetById(int id)
        {
            return this.dbSet.Find(id);
        }

        public User? GetByLogin(string login)
        {
            return this.context.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == login);
        }

        public void Update(User entity)
        {
            this.dbSet.Update(entity);
        }
    }
}
