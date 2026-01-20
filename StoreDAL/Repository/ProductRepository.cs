using Microsoft.EntityFrameworkCore;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

namespace StoreDAL.Repository;

public class ProductRepository : AbstractRepository, IProductRepository
{
    private readonly DbSet<Product> dbSet;

    public ProductRepository(StoreDbContext context)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<Product>();
    }

    public void Add(Product entity)
    {
        this.dbSet.Add(entity);
        this.context.SaveChanges();
    }

    public void Delete(Product entity)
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

    public IEnumerable<Product> GetAll()
    {
        return this
            .context
            .Products
            .Include(p => p.Title)
            .Include(p => p.Manufacturer)
            .ToList();
    }

    public IEnumerable<Product> GetAll(int pageNumber, int rowCount)
    {
        int offset = CalculateOffset(pageNumber, rowCount);
        return this.dbSet
            .Skip(offset)
            .Take(rowCount)
            .Include(p => p.Title)
            .Include(p => p.Manufacturer)
            .ToList();
    }

    public Product GetById(int id)
    {
        return this.dbSet.Find(id);
    }

    public void Update(Product entity)
    {
        this.dbSet.Update(entity);
    }

    public int Count()
    {
        return this.dbSet.Count();
    }
}