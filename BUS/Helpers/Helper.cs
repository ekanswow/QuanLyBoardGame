using DAL.Repositories.Interfaces;

namespace BUS.Helpers
{
    /// <summary>
    /// Hỗ trợ thực thi các thao tác nghiệp vụ trong một Transaction an toàn
    /// </summary>
    internal static class TransactionHelper
    {
        public static void Execute(IUnitOfWork unitOfWork, Action action)
        {
            unitOfWork.BeginTransaction();
            try
            {
                action();
                unitOfWork.CommitTransaction();
            }
            catch (Exception original)
            {
                try
                {
                    unitOfWork.RollbackTransaction();
                }
                catch (Exception rollback)
                {
                    throw new AggregateException("Giao dịch và thao tác hoàn tác đều gặp lỗi.", original, rollback);
                }
                throw;
            }
        }

        public static T Execute<T>(IUnitOfWork unitOfWork, Func<T> action)
        {
            unitOfWork.BeginTransaction();
            try
            {
                var result = action();
                unitOfWork.CommitTransaction();
                return result;
            }
            catch (Exception original)
            {
                try
                {
                    unitOfWork.RollbackTransaction();
                }
                catch (Exception rollback)
                {
                    throw new AggregateException("Giao dịch và thao tác hoàn tác đều gặp lỗi.", original, rollback);
                }
                throw;
            }
        }
    }
}
