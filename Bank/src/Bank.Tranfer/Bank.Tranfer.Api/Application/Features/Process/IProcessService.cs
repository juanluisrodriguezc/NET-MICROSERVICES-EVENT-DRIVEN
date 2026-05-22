namespace Bank.Tranfer.Api.Application.Features.Process
{
    public interface IProcessService
    {
        Task Execute(string message);
    }
}