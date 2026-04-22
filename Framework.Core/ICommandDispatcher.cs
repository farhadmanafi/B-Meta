using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Core
{
    public interface ICommandDispatcher
    {
        Task<TResult> DispatchAsync<TCommand, TResult>(
            TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ICommand<TResult>;
    }
}
