using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;

namespace ServiceBus.Dashboard.UI.Infra;

public class AccessManager
{
    private readonly AuthenticationStateProvider authenticationStateProvider;
    private readonly IAuthorizationService authorizationService;

    public AccessManager(AuthenticationStateProvider AuthenticationStateProvider, IAuthorizationService AuthorizationService)
    {
        authenticationStateProvider = AuthenticationStateProvider;
        authorizationService = AuthorizationService;
    }

    public async Task<bool> IsAccess(string accessKey)
    {
        if (string.IsNullOrWhiteSpace(accessKey)) return true;

        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        if (user.Identity is not null && user.Identity.IsAuthenticated)
        {
            return (await authorizationService.AuthorizeAsync(user, accessKey)).Succeeded;
            //return user.Claims.Any(c => c.Type == accessKey);
        }

        return false;
    }

    public async Task<bool> IsAuthenticate()
    {
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        return user.Identity is not null && user.Identity.IsAuthenticated;
    }
}
