using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Core
{
    public class UnitOfWorkCommandDispatcher : ICommandDispatcher
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IUnitOfWork _unitOfWork;

        public UnitOfWorkCommandDispatcher(
            ICommandDispatcher commandDispatcher,
            IUnitOfWork unitOfWork)
        {
            _commandDispatcher = commandDispatcher;
            _unitOfWork = unitOfWork;
        }

        public async Task<TResult> DispatchAsync<TCommand, TResult>(
            TCommand command,
            CancellationToken ct = default)
            where TCommand : ICommand<TResult>
        {
            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                // اجرای CommandHandler واقعی
                var result = await _commandDispatcher.DispatchAsync<TCommand, TResult>(command, ct);

                // SaveChanges + Commit
                await _unitOfWork.CommitAsync(ct);

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }
        }
    }
}
