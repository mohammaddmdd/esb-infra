using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IOAuthService
    {
        Task<OAuthResponseModel> GetTokenAsync();
        Task<OAuthResponseModel> AddScopeAsync(OAuthScopeCreateModel oAuthScopeCreateModel);
        Task<OAuthResponseModel> DeleteScopeAsync(OAuthScopeDeleteModel oAuthScopeDeleteModel);
        Task<OAuthResponseModel> GetAccessTokenAsync();
    }
}