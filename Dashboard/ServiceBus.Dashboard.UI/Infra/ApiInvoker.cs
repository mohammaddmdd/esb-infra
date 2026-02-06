using RestSharp.Authenticators;
using RestSharp;
using Microsoft.JSInterop;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.Dashboard.UI.Infra
{
    public class ApiInvoker : IApiInvoker
    {
        private RestClient client;
        private readonly IConfiguration configuration;
        private readonly UITools uITools;
        private readonly IJSRuntime jsRuntime;
        private readonly ILogger<ApiInvoker> logger;
        private IJSObjectReference module;
        private bool isAthenticate = false;

        public ApiInvoker(IConfiguration configuration,
                          UITools uITools,
                          IJSRuntime jsRuntime,
                          ILogger<ApiInvoker> logger)
        {
            this.configuration = configuration;
            this.uITools = uITools;
            this.jsRuntime = jsRuntime;
            this.logger = logger;
            var options = new RestClientOptions();
            options.MaxTimeout = int.MaxValue;
            options.RemoteCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;
            client = new RestClient(options);

            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, certificate, chain, sslPolicyErrors) => true;

            //ResolveAthentication();
            // module = jsRuntime.InvokeAsync<IJSObjectReference>("import", "./Shared/Partials/Features/Account/_UserList.razor.js").Result;
        }

        public string InvokerType { get { return "ApiInvoker"; } }

        private void ResolveAthentication(string token)
        {
            if (token is not null)
            {
                var options = new RestClientOptions(configuration["DashboardApi:BaseUrl"])
                {
                    Authenticator = new JwtAuthenticator(token),
                    MaxTimeout = int.MaxValue
                };
                client = new RestClient(options);
                isAthenticate = true;
            }
            else
            {
                var options = new RestClientOptions(configuration["DashboardApi:BaseUrl"])
                {
                    MaxTimeout = int.MaxValue
                };
                client = new RestClient(options);
                isAthenticate = false;
            }
        }

        public async Task<ApiResult<T>> ExecuteAsync<T>(RestMethod httpMethod, string path, object? body = null, string htmlElement = null, string[] maskProperties = null)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                var restRequest = await MakeRequest(httpMethod, path, body, htmlElement);

                var data = await client.ExecuteAsync<T>(restRequest);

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
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                var restRequest = await MakeRequest(httpMethod, path, body, htmlElement);

                var data = await client.ExecuteAsync(restRequest);

                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.UnBlockUI(htmlElement);

                var response = await MakeResponse(data);

                var dur = stopwatch.Elapsed.TotalMilliseconds;
                stopwatch.Stop();

                logger.LogInformation($"{httpMethod} {path} \r\nbody:\r\n{body.ToSafeJson()}\r\nresponse:\r\n{response.ToSafeJson()}\r\nduration: {dur}ms");
                return response;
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
                var restRequest = await MakeRequest(httpMethod, path, body, htmlElement);

                var data = await client.DownloadStreamAsync(restRequest);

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
                var restRequest = await MakeRequest(httpMethod, path, body, htmlElement);

                var data = await client.DownloadDataAsync(restRequest);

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
                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.BlockUI(htmlElement);

                if (client.Options.Authenticator is null)
                {
                    var token = await uITools.GetFromStorageAsync<string>("accessToken");
                    ResolveAthentication(token);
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

                var data = await client.ExecuteAsync(restRequest);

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
                if (!string.IsNullOrEmpty(htmlElement))
                    uITools.BlockUI(htmlElement);

                if (client.Options.Authenticator is null)
                {
                    var token = await uITools.GetFromStorageAsync<string>("accessToken");
                    ResolveAthentication(token);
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

                var data = await client.ExecuteAsync<T>(restRequest);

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

        private async Task<RestRequest> MakeRequest(RestMethod httpMethod, string path, object? body = null, string htmlElement = null)
        {
            if (!string.IsNullOrEmpty(htmlElement))
                uITools.BlockUI(htmlElement);

            if (client.Options.Authenticator is null)
            {
                var token = await uITools.GetFromStorageAsync<string>("accessToken");
                ResolveAthentication(token);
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

            restRequest.Timeout = TimeSpan.FromMilliseconds(int.MaxValue);

            return restRequest;
        }

        private async Task<bool> MakeResponse(RestResponse restResponse)
        {
            if (restResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                uITools.RedirectToLogin();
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
                uITools.RedirectToLogin();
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
            var options = new RestClientOptions(configuration["DashboardApi:BaseUrl"])
            {
                MaxTimeout = int.MaxValue
            };
            client = new RestClient(options);
            isAthenticate = false;
        }
    }
}
