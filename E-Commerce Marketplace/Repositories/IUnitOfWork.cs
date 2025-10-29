namespace E_Commerce_Marketplace.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IShopRepository Shops { get; }
        // Có thể thêm các repository khác ở đây
        // IProductRepository Products { get; }
        // IOrderRepository Orders { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}