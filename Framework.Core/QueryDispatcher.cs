using Autofac;

namespace Framework.Core
{
    public class QueryDispatcher : IQueryDispatcher
    {
        private readonly ILifetimeScope _scope;

        public QueryDispatcher(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public Task<TResult> DispatchAsync<TQuery, TResult>(
            TQuery query,
            CancellationToken ct = default)
            where TQuery : IQuery<TResult>
        {
            var handler = _scope.Resolve<IQueryHandler<TQuery, TResult>>();
            return handler.HandleAsync(query, ct);
        }
    }
}
