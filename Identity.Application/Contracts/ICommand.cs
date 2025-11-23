namespace Identity.Application.Contracts;

public interface ICommand : IBaseCommand
{
}

public interface ICommand<in TResponse> : IBaseCommand
{
}

public interface IBaseCommand
{
}