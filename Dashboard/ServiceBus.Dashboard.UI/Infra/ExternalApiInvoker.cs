using RestSharp.Authenticators;
using RestSharp;
using Microsoft.JSInterop;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands;

namespace ServiceBus.Dashboard.UI.Infra
{
    public class ExternalApiInvoker : IApiInvoker
    {
        private Dictionary<string, RestClient> client = new();
        private readonly IConfiguration configuration;
        private readonly UITools uITools;
        private readonly IJSRuntime jsRuntime;
        private readonly ILogger<ExternalApiInvoker> logger;
        private IJSObjectReference module;

        public ExternalApiInvoker(IConfiguration configuration,
                          UITools uITools,
                          IJSRuntime jsRuntime,
                          ILogger<ExternalApiInvoker> logger)
        {
            this.configuration = configuration;
            this.uITools = uITools;
            this.jsRuntime = jsRuntime;
            this.logger = logger;


            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, certificate, chain, sslPolicyErrors) => true;

            //ResolveAthentication();
            // module = jsRuntime.InvokeAsync<IJSObjectReference>("import", "./Shared/Partials/Features/Account/_UserList.razor.js").Result;
        }

        public string InvokerType { get { return "ExternalApiInvoker"; } }

        private async Task ResolveAthentication(string token, string externalKey, string htmlElement = null)
        {
            if (token == null || string.IsNullOrWhiteSpace(token))
                token = await ExternalApiLogin(externalKey, htmlElement);

            if (token is not null)
            {
                var options = new RestClientOptions(externalKey)
                {
                    Authenticator = new JwtAuthenticator(token),
                    MaxTimeout = int.MaxValue
                };
                client.Remove(externalKey);
                client.TryAdd(externalKey, new RestClient(options));
            }
        }

        public async Task<ApiResult<T>> ExecuteAsync<T>(RestMethod httpMethod, string path, object? body = null, string htmlElement = null , string[] maskProperties = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                var restRequest = await MakeRequest(externalKey, httpMethod, path, body, htmlElement);

                var data = await client[externalKey].ExecuteAsync<T>(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                var response = await MakeResponse<T>(data);

                var dur = stopwatch.Elapsed.TotalMilliseconds;
                stopwatch.Stop();

                var bodyJson = maskProperties != null && maskProperties.Length > 0
                    ? body.ToSafeJson(maskProperties)
                    : body.ToSafeJson();

                logger.LogInformation($"{httpMethod} {path} \r\nbody:\r\n{bodyJson}\r\nresponse:\r\n{response.ToSafeJson()}\r\nduration: {dur}ms");
                return response;
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");

                var maskedBody = maskProperties != null && maskProperties.Length > 0
                     ? body.MaskSensitiveData(maskProperties)
                     : (object)body;

                logger.LogError(ex,
                    "error in exec, method:{method} path:{path} body:{@body}",
                    httpMethod.ToString(),
                    path,
                    maskedBody);

                return ApiResult<T>.Build(default, false);
            }
        }

        public async Task<bool> ExecuteAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                var restRequest = await MakeRequest(externalKey, httpMethod, path, body, htmlElement);

                var data = await client[externalKey].ExecuteAsync(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                return await MakeResponse(data);
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");
                logger.LogError(ex, "خطا در فراخوانی", httpMethod.ToString(), path, body);
                return false;
            }
        }

        public async Task<ApiResult<Stream?>> DownloadStreamAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                var restRequest = await MakeRequest(externalKey, httpMethod, path, body, htmlElement);

                var data = await client[externalKey].DownloadStreamAsync(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                return ApiResult<Stream?>.Build(data, true);
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");
                logger.LogError(ex, "خطا در فراخوانی", httpMethod.ToString(), path, body);
                return ApiResult<Stream>.Build(default, false);
            }
        }

        public async Task<ApiResult<byte[]?>> DownloadBytesAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                var restRequest = await MakeRequest(externalKey, httpMethod, path, body, htmlElement);

                var data = await client[externalKey].DownloadDataAsync(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                return ApiResult<byte[]?>.Build(data, true);
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");
                logger.LogError(ex, "خطا در فراخوانی", httpMethod.ToString(), path, body);
                return ApiResult<byte[]>.Build(default, false);
            }
        }

        public async Task<bool> UploadVoidAsync(RestMethod httpMethod, string path, string fieldName, string filename, byte[] file, Dictionary<string, object> formDataItems = null, string htmlElement = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.BlockUI(htmlElement);

                if ((!client.ContainsKey(externalKey) || client[externalKey].Options.Authenticator is null))
                {
                    var token = await uITools.GetFromStorageAsync<string>($"accessToken_{externalKey}");
                    await ResolveAthentication(token, externalKey, htmlElement);
                }

                Method method = Method.Post;
                switch (httpMethod)
                {
                    case RestMethod.POST:
                        method = Method.Post; break;
                    case RestMethod.PUT:
                        method = Method.Put; break;
                    case RestMethod.GET:
                        method = Method.Get; break;
                    case RestMethod.DELETE:
                        method = Method.Delete; break;
                    case RestMethod.PATCH:
                        method = Method.Patch; break;
                    default:
                        break;
                }

                var restRequest = new RestRequest(path, method);
                restRequest.AddHeader("dashboardVersion", "2");

                restRequest.AddFile(fieldName, file, filename);

                if (formDataItems is not null)
                    foreach (var item in formDataItems)
                        restRequest.AddParameter(item.Key, item.Value, ParameterType.RequestBody);

                restRequest.AddHeader("Content-Type", "multipart/form-data");

                var data = await client[externalKey].ExecuteAsync(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                return await MakeResponse(data);
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");
                logger.LogError(ex, "خطا در فراخوانی");
                return false;
            }
        }

        public async Task<ApiResult<T>> UploadAsync<T>(RestMethod httpMethod, string path, string fieldName, string filename, byte[] file, Dictionary<string, object> formDataItems = null, string htmlElement = null)
        {
            try
            {
                string externalKey = await uITools.GetDashboardApiBaseAddress();
                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.BlockUI(htmlElement);

                if ((!client.ContainsKey(externalKey) || client[externalKey].Options.Authenticator is null))
                {
                    var token = await uITools.GetFromStorageAsync<string>($"accessToken_{externalKey}");
                    await ResolveAthentication(token, externalKey, htmlElement);
                }

                Method method = Method.Post;
                switch (httpMethod)
                {
                    case RestMethod.POST:
                        method = Method.Post; break;
                    case RestMethod.PUT:
                        method = Method.Put; break;
                    case RestMethod.GET:
                        method = Method.Get; break;
                    case RestMethod.DELETE:
                        method = Method.Delete; break;
                    case RestMethod.PATCH:
                        method = Method.Patch; break;
                    default:
                        break;
                }

                var restRequest = new RestRequest(path, method);
                restRequest.AddHeader("dashboardVersion", "2");

                restRequest.AddFile(fieldName, file, filename);

                if (formDataItems is not null)
                    foreach (var item in formDataItems)
                        restRequest.AddParameter(item.Key, item.Value, ParameterType.RequestBody);

                restRequest.AddHeader("Content-Type", "multipart/form-data");

                var data = await client[externalKey].ExecuteAsync<T>(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                return await MakeResponse<T>(data);
            }
            catch (Exception ex)
            {
                await uITools.Notification(UITools.MessageType.Error, "خطا در فراخوانی", "خطای داشبورد");
                logger.LogError(ex, "خطا در فراخوانی");
                return ApiResult<T>.Build(default, false);
            }
        }

        private async Task<RestRequest> MakeRequest(string externalKey, RestMethod httpMethod, string path, object? body = null, string htmlElement = null)
        {
            if (!string.IsNullOrEmpty(htmlElement))
                uITools.BlockUI(htmlElement);

            if ((!client.ContainsKey(externalKey) || client[externalKey].Options.Authenticator is null) && !path.Contains("api/Accounts/login"))
            {
                var token = await uITools.GetFromStorageAsync<string>($"accessToken_{externalKey}");
                await ResolveAthentication(token, externalKey, htmlElement);
            }

            Method method = Method.Get;
            switch (httpMethod)
            {
                case RestMethod.POST:
                    method = Method.Post; break;
                case RestMethod.PUT:
                    method = Method.Put; break;
                case RestMethod.GET:
                    method = Method.Get; break;
                case RestMethod.DELETE:
                    method = Method.Delete; break;
                case RestMethod.PATCH:
                    method = Method.Patch; break;
                default:
                    break;
            }

            var restRequest = new RestRequest(path, method);
            restRequest.AddHeader("dashboardVersion", "2");

            if (body is not null)
                restRequest.AddBody(body, ContentType.Json);

            restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);

            return restRequest;
        }

        private async Task<bool> MakeResponse(RestResponse restResponse)
        {
            if (restResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                //uITools.RedirectToLogin();
                return false;
            }
            else if (restResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                await uITools.Notification(UITools.MessageType.Warning, "سرویس مورد نظر یافت نشد");
                return false;
            }
            else if (restResponse.StatusCode == System.Net.HttpStatusCode.OK || restResponse.StatusCode == System.Net.HttpStatusCode.Created || restResponse.StatusCode == System.Net.HttpStatusCode.Accepted || restResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                //if (method == Method.Post || method == Method.Put || method == Method.Delete || method == Method.Patch)
                //    await uITools.Notification(UITools.MessageType.Success, "عملیات با موفقیت انجام شد");
                return true;
            }
            else
            {
                try
                {
                JObject json = JObject.Parse(restResponse.Content);
                await uITools.Notification(UITools.MessageType.Error, json["detail"].Value<string>(), json["title"].Value<string>());
                }
                catch (Exception ex)
                {
                    await uITools.Notification(UITools.MessageType.Error, $"{restResponse.StatusCode} {restResponse.Content}");
                }
                return false;
            }
        }

        private async Task<ApiResult<T>> MakeResponse<T>(RestResponse<T> restResponse)
        {
            if (restResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                //uITools.RedirectToLogin();
                return ApiResult<T>.Build(default, false);
            }
            else if (restResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                await uITools.Notification(UITools.MessageType.Warning, "سرویس مورد نظر یافت نشد");
                return ApiResult<T>.Build(default, false);
            }
            else if (restResponse.StatusCode == System.Net.HttpStatusCode.OK || restResponse.StatusCode == System.Net.HttpStatusCode.Created || restResponse.StatusCode == System.Net.HttpStatusCode.Accepted || restResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                //if (method == Method.Post || method == Method.Put || method == Method.Delete || method == Method.Patch)
                //    await uITools.Notification(UITools.MessageType.Success, "عملیات با موفقیت انجام شد");
                return ApiResult<T>.Build(restResponse.Data ?? default, true);
            }
            else
            {
                try
                {
                JObject json = JObject.Parse(restResponse.Content);
                await uITools.Notification(UITools.MessageType.Error, json["detail"].Value<string>(), json["title"].Value<string>());
                }
                catch (Exception ex)
                {
                    await uITools.Notification(UITools.MessageType.Error, $"{restResponse.StatusCode} {restResponse.Content}");
                }
                return ApiResult<T>.Build(default, false);
            }
        }

        public void LogOut()
        {
            client.Clear();
            //var options = new RestClientOptions(configuration["DashboardApi:BaseUrl"])
            //{
            //    MaxTimeout = int.MaxValue
            //};
            //client = new RestClient(options);
            //isAthenticate = false;
        }

        private async Task<string> ExternalApiLogin(string externalKey, string htmlElement = null)
        {
            var options = new RestClientOptions(externalKey)
            {
                MaxTimeout = int.MaxValue
            };
            client.Remove(externalKey);
            client.TryAdd(externalKey, new RestClient(options));

            var login = await ExecuteAsync<string>(
                RestMethod.POST,
                "/api/Accounts/login",
                body: new LoginCommand
                {
                    UserName = configuration["BanksDashboardApis:Global_Username"],
                    Password = configuration["BanksDashboardApis:Global_Password"]
                },
                htmlElement);

            if (login.IsSuccess)
            {
                await uITools.SetToStorage($"accessToken_{externalKey}", login.Data);

                var options2 = new RestClientOptions(externalKey);
                options2.MaxTimeout = int.MaxValue;
                options2.Authenticator = new JwtAuthenticator(login.Data);
                options2.RemoteCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) => true;

                client.Remove(externalKey);
                client.TryAdd(externalKey, new RestClient(options2));
                return login.Data;
            }
            else
            {
                uITools.Notification(UITools.MessageType.Error, $"خطا در لاگین به {externalKey}");
            }

            return null;
        }
    }
}
