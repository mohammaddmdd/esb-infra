using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.JSInterop;
using Quartz.Util;
using System;
using System.Security.Policy;
using Telerik.SvgIcons;
using static Microsoft.AspNetCore.Razor.Language.TagHelperMetadata;
using static ServiceBus.Dashboard.UI.Infra.UITools;

namespace ServiceBus.Dashboard.UI.Infra
{
    public class UITools
    {
        public enum MessageType
        {
            Success,
            Error,
            Info,
            Warning
        }

        public enum ModalState
        {
            Show,
            Hide
        }

        private readonly IJSRuntime jSRuntime;
        private readonly NavigationManager navigationManager;
        private readonly ProtectedLocalStorage localStorage;
        private readonly ISessionStorageService sessionStorage;
        private readonly IConfiguration configuration;

        public UITools(IJSRuntime jSRuntime,
                       NavigationManager navigationManager,
                       ProtectedLocalStorage localStorage,
                       ISessionStorageService sessionStorage,
                       IConfiguration configuration)
        {
            this.jSRuntime = jSRuntime;
            this.navigationManager = navigationManager;
            this.localStorage = localStorage;
            this.sessionStorage = sessionStorage;
            this.configuration = configuration;
        }

        public async Task Notification(MessageType messageType, string content, string? title = null)
        {
            if (string.IsNullOrEmpty(title))
                await jSRuntime.InvokeVoidAsync($"toastr.{messageType.ToString().ToLower()}", content);
            else
                await jSRuntime.InvokeVoidAsync($"toastr.{messageType.ToString().ToLower()}", content, title);
        }

        public async Task Alert(MessageType messageType, string content, string? title = null, string? htmlContent = null)
        {
            await jSRuntime.InvokeVoidAsync($"CommonTools.SweetAlert", title, content, messageType.ToString().ToLower(), "متوجه شدم");
        }

        public async Task Question(MessageType messageType, string content, string? title = null, string? htmlContent = null, string confirmMethodName = null, string cancelMethodName = null)
        {
            await jSRuntime.InvokeVoidAsync($"CommonTools.SweetAlert", title, content, messageType.ToString().ToLower(), "بله", "خیر", $"ServiceBus.Dashboard.UI#{confirmMethodName}", cancelMethodName);
        }

        public async void RefreshKT()
        {
            try
            {
                Task.Run(async () =>
                {
                    await Task.Delay(300);
                    await jSRuntime.InvokeVoidAsync("KTComponents.init");
                });
            }
            catch { }

        }

        public async void RedirectToLogin(string returnUri = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(returnUri))
                    await SetToStorage("returnUri", returnUri);

                navigationManager.NavigateTo("/signin");
            }
            catch { }
        }

        public async void ReturnBackToUri()
        {
            try
            {
                var uri = await GetFromStorageAsync<string>("returnUri");
                RemoveFromStorage("returnUri");
                if (!string.IsNullOrEmpty(uri))
                    RedirectTo(uri);
                else
                    RedirectTo("/");
            }
            catch
            {
                RedirectTo("/");
            }
        }

        public async void Signout(bool isRedirectToSignin = true)
        {
            try
            {
                RemoveFromStorage("accessToken");
                if (isRedirectToSignin)
                    navigationManager.NavigateTo("/signin");
            }
            catch { }
        }

        public void RedirectTo(string path, bool forceLoad = false)
        {
            navigationManager.NavigateTo(path, forceLoad);
        }

        public T GetQueryStringByKey<T>(string key)
        {
            var uri = navigationManager.ToAbsoluteUri(navigationManager.Uri);
            QueryHelpers.ParseQuery(uri.Query).TryGetValue(key, out var queryValue);
            if (typeof(T).Equals(typeof(int)))
            {
                int.TryParse(queryValue, out int result);
                return (T)(object)result;
            }
            if (typeof(T).Equals(typeof(string)))
                return (T)(object)queryValue.ToString();
            return default;
        }

        public async void BlockUI(string htmlElement)
        {
            await jSRuntime.InvokeVoidAsync("CommonTools.BlockUI", htmlElement);
        }

        public async void UnBlockUI(string htmlElement)
        {
            await jSRuntime.InvokeVoidAsync("CommonTools.UnBlockUI", htmlElement);
        }

        public async void ModalHandler(string selector, ModalState modalState)
        {
            await jSRuntime.InvokeVoidAsync("CommonTools.ModalHandle", $"{selector}", modalState.ToString().ToLower());
        }

        public async Task<T> GetFromStorageAsync<T>(string key)
        {
            try
            {
                var data = await sessionStorage.GetItemAsync<T>(key);
                return data;

                //var data = await localStorage.GetAsync<T>(key);
                //if (data.Success)
                //    return data.Value;

                //return default;
            }
            catch { return default; }
        }

        public async Task SetToStorage(string key, object value)
        {
            try
            {
                await sessionStorage.SetItemAsync(key, value);
                //await localStorage.SetAsync(key, value);
            }
            catch { }
        }

        public async void RemoveFromStorage(string key)
        {
            try
            {
                await sessionStorage.RemoveItemAsync(key);
                //await localStorage.DeleteAsync(key);
            }
            catch { }
        }

        public async Task<bool> HasKeyInStorage(string key)
        {
            try
            {
                return await sessionStorage.ContainKeyAsync(key);

                //var data = await localStorage.GetAsync<object>(key);
                //if (data.Success && data.Value is not null)
                //    return true;
                //return false;
            }
            catch
            {
                return false;
            }
        }

        public async void DownloadFile(string destinationFileName, Stream fileStream)
        {
            using var streamRef = new DotNetStreamReference(stream: fileStream);
            await jSRuntime.InvokeVoidAsync("CommonTools.DownloadFileFromStream", destinationFileName, streamRef);
        }

        public async void DownloadFile(string destinationFileName, string url)
        {
            await jSRuntime.InvokeVoidAsync("CommonTools.TriggerFileDownload", destinationFileName, url);
        }

        public async Task<string> InsertValueAtCursorByElementId(string elementId, string val)
        {
            return await jSRuntime.InvokeAsync<string>("CommonTools.InsertValueAtCursorByElementId", elementId, val);
        }

        public string GetConfigValue(string key)
        {
            return configuration[key];
        }

        public async void ScrolToEnd(string elementId)
        {
            await jSRuntime.InvokeVoidAsync("CommonTools.ScrolToEnd", elementId);
        }

        public string GetBankPartFileName()
        {
            var bankName = configuration["BankName"];
            if (string.IsNullOrEmpty(bankName))
                throw new Exception("BankName is Null!");

            return bankName.Substring(bankName.Length - 3);
        }

        public async void SetDashboardApiBaseAddress(string address)
        {
            await SetToStorage("CurrentDashboardApi", address);
        }
        public async Task<string> GetDashboardApiBaseAddress()
        {
            //SetToStorage("");
            var currentDashboard = await GetFromStorageAsync<string>("CurrentDashboardApi");
            return currentDashboard;// configuration["DashboardApi:BaseUrl"];
        }
    }
}
