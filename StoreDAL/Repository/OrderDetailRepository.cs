using Microsoft.EntityFrameworkCore;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

namespace StoreDAL.Repository;

public class OrderDetailRepository : AbstractRepository, IOrderDetailRepository
{
    private readonly DbSet<OrderDetail> dbSet;

    public OrderDetailRepository(StoreDbContext context)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<OrderDetail>();
    }

    public void Add(OrderDetail entity)
    {
        this.dbSet.Add(entity);
        this.context.SaveChanges();
    }

    public void Delete(OrderDetail entity)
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

    public IEnumerable<OrderDetail> GetAll()
    {
        return this.dbSet
            .Include(od => od.Order)
                .ThenInclude(o => o.State)
            .Include(od => od.Product)
                .ThenInclude(p => p.Title)
            .Include(od => od.Product)
                .ThenInclude(p => p.Manufacturer)
            .ToList();
    }

    public IEnumerable<OrderDetail> GetAll(int pageNumber, int rowCount)
    {
        int offset = CalculateOffset(pageNumber, rowCount);
        return this.dbSet.Skip(offset).Take(rowCount);
    }

    public OrderDetail GetById(int id)
    {
        return this.dbSet
            .Include(od => od.Order)
                .ThenInclude(o => o.State)
            .Include(od => od.Product)
                .ThenInclude(p => p.Title)
            .Include(od => od.Product)
                .ThenInclude(p => p.Manufacturer)
            .FirstOrDefault(od => od.Id == id);
    }

    public void Update(OrderDetail entity)
    {
        this.dbSet.Update(entity);
    }
}
