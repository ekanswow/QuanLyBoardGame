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

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void BeginTransaction()
        {
            if (_currentTransaction == null)
            {
                _currentTransaction = _context.Database.BeginTransaction();
            }
        }

        public void CommitTransaction()
        {
            try
            {
                _context.SaveChanges();
                _currentTransaction?.Commit();
            }
            catch
            {
                RollbackTransaction();
                throw;
            }
            finally
            {
                _currentTransaction?.Dispose();
                _currentTransaction = null;
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                _currentTransaction?.Rollback();
            }
            finally
            {
                _currentTransaction?.Dispose();
                _currentTransaction = null;
            }
        }

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
        }
    }
}
