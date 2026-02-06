using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands;
using ServiceBus.Dashboard.UI.Infra;
using System.IdentityModel.Tokens.Jwt;

namespace ServiceBus.Dashboard.UI.Pages.Auth
{
    public class AccountManagerService : IAccountManagerService
    {
        private readonly ApiInvoker _apiInvoker;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ProtectedLocalStorage _localStorage;
        private readonly IJSRuntime jSRuntime;
        private readonly ISessionStorageService sessionStorage;
        public AccountManagerService(ApiInvoker apiInvoker, AuthenticationStateProvider authStateProvider, ProtectedLocalStorage localStorage, IJSRuntime jSRuntime, ISessionStorageService sessionStorage)
        {
            this._apiInvoker = apiInvoker;
            this._authStateProvider = authStateProvider;
            this._localStorage = localStorage;
            this.jSRuntime = jSRuntime;
            this.sessionStorage = sessionStorage;
        }

        public async Task<string> Login(string username, string password)
        {
            await sessionStorage.RemoveItemAsync("permissionToken");
            await sessionStorage.RemoveItemAsync("accessToken");

            var model = new LoginCommand
            {
                UserName = username,
                Password = password
            };

            var loginResult = await _apiInvoker.ExecuteAsync<string>(
                RestMethod.POST, 
                $"/api/Accounts/login", 
                model, htmlElement: ".form-container" , 
                maskProperties: new[] { nameof(model.Password) });

            if (loginResult.IsSuccess && loginResult.Data != null)
            {
                await sessionStorage.SetItemAsStringAsync("accessToken", loginResult.Data);

                var permissionResult = await _apiInvoker.ExecuteAsync<string>(RestMethod.GET, $"/api/Accounts/permissionstoken", htmlElement: ".form-container");
                if (permissionResult.IsSuccess && permissionResult.Data != null)
                {
                    await sessionStorage.SetItemAsStringAsync("permissionToken", permissionResult.Data);
                    ((AuthProvider)_authStateProvider).NotifyUserAuthentication(permissionResult.Data);
                    return loginResult.Data;
                }

                //_localStorage.SetAsync("accessToken", loginResult.Data);
                //jSRuntime.InvokeVoidAsync("sessionStorage.setItem", "jwt", loginResult.Data);
            }

            return null;
        }

        public async Task Logout()
        {
            await sessionStorage.RemoveItemAsync("permissionToken");
            await sessionStorage.RemoveItemAsync("accessToken");
            //await _localStorage.DeleteAsync("accessToken");
            ((AuthProvider)_authStateProvider).NotifyUserLogout();
        }

    }
}
