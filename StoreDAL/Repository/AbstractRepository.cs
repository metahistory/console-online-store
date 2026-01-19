using StoreDAL.Data;

namespace StoreDAL.Repository
{
    public abstract class AbstractRepository
    {
        protected readonly StoreDbContext context;

        protected AbstractRepository(StoreDbContext context)
        {
            this.context = context;
        }

        protected static int CalculateOffset(int page, int perPage) => page <= 1 ? 0 : (page * perPage) - perPage;
    }
}
