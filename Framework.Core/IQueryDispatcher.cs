using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Core
{
    public interface IQueryDispatcher
    {
        Task<TResult> DispatchAsync<TQuery, TResult>(
            TQuery query,
            CancellationToken ct = default)
            where TQuery : IQuery<TResult>;
    }
}
