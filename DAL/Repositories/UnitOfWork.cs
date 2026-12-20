using DAL.Data;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BoardGameContext _context;
        private IDbContextTransaction? _currentTransaction;

        public IGameCategoryRepository GameCategories { get; }
        public IBoardGameRepository BoardGames { get; }
        public IGameBoxRepository GameBoxes { get; }
        public IMemberRepository Members { get; }
        public IStaffRepository Staffs { get; }
        public IImportTicketRepository ImportTickets { get; }
        public IRentalTicketRepository RentalTickets { get; }

        public UnitOfWork(
            BoardGameContext context,
            IGameCategoryRepository gameCategories,
            IBoardGameRepository boardGames,
            IGameBoxRepository gameBoxes,
            IMemberRepository members,
            IStaffRepository staffs,
            IImportTicketRepository importTickets,
            IRentalTicketRepository rentalTickets)
        {
            _context = context;
            GameCategories = gameCategories;
            BoardGames = boardGames;
            GameBoxes = gameBoxes;
            Members = members;
            Staffs = staffs;
            ImportTickets = importTickets;
            RentalTickets = rentalTickets;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_currentTransaction == null)
            {
                _currentTransaction = await _context.Database.BeginTransactionAsync();
            }
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.RollbackAsync();
                }
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
        }
    }
}
