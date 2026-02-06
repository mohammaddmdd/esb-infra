namespace ServiceBus.Dashboard.UI.Pages.Auth
{
    public interface IAccountManagerService
    {
        Task<string> Login(string username, string password);
        Task Logout();
    }
}
