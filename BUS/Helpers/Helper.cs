using DAL.Repositories.Interfaces;

namespace BUS.Helpers
{
    /// <summary>
    /// Hỗ trợ thực thi các thao tác nghiệp vụ bất đồng bộ trong một Transaction an toàn
    /// </summary>
    internal static class TransactionHelper
    {
        public static async Task ExecuteAsync(IUnitOfWork unitOfWork, Func<Task> action)
        {
            await unitOfWork.BeginTransactionAsync();
            try
            {
                await action();
                await unitOfWork.CommitTransactionAsync();
            }
            catch (Exception original)
            {
                try
                {
                    await unitOfWork.RollbackTransactionAsync();
                }
                catch (Exception rollback)
                {
                    throw new AggregateException("Giao dịch và thao tác hoàn tác đều gặp lỗi.", original, rollback);
                }
                throw;
            }
        }

        public static async Task<T> ExecuteAsync<T>(IUnitOfWork unitOfWork, Func<Task<T>> action)
        {
            await unitOfWork.BeginTransactionAsync();
            try
            {
                var result = await action();
                await unitOfWork.CommitTransactionAsync();
                return result;
            }
            catch (Exception original)
            {
                try
                {
                    await unitOfWork.RollbackTransactionAsync();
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
