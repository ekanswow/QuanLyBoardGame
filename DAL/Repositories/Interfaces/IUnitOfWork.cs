namespace DAL.Repositories.Interfaces
{
    /// <summary>
    /// Unit of Work quản lý toàn bộ Repository và giao dịch (Transaction Async) trên cùng 1 DbContext
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IGameCategoryRepository GameCategories { get; }
        IBoardGameRepository BoardGames { get; }
        IGameBoxRepository GameBoxes { get; }
        IMemberRepository Members { get; }
        IStaffRepository Staffs { get; }
        IImportTicketRepository ImportTickets { get; }
        IRentalTicketRepository RentalTickets { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
