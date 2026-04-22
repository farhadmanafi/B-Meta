using Autofac;

namespace Framework.Core
{
    public sealed class CommandDispatcher : ICommandDispatcher
    {
        private readonly ILifetimeScope _scope;

        public CommandDispatcher(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public Task<TResult> DispatchAsync<TCommand, TResult>(
            TCommand command,
            CancellationToken cancellationToken = default)
            where TCommand : ICommand<TResult>
        {
            var handler = _scope.Resolve<ICommandHandler<TCommand, TResult>>();
            return handler.HandleAsync(command, cancellationToken);
        }
    }
}
