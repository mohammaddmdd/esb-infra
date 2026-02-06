
namespace ServiceBus.Dashboard.UI.Infra
{
    public enum RestMethod
    {
        GET,
        POST,
        PUT,
        DELETE,
        PATCH
    }

    public interface IApiInvoker
    {
        string InvokerType { get; }
        Task<ApiResult<byte[]?>> DownloadBytesAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null);
        Task<ApiResult<Stream?>> DownloadStreamAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null);
        Task<bool> ExecuteAsync(RestMethod httpMethod, string path, object? body = null, string htmlElement = null);
        Task<ApiResult<T>> ExecuteAsync<T>(RestMethod httpMethod, string path, object? body = null, string htmlElement = null , string[] maskProperties = null);
        void LogOut();
        Task<ApiResult<T>> UploadAsync<T>(RestMethod httpMethod, string path, string fieldName, string filename, byte[] file, Dictionary<string, object> formDataItems = null, string htmlElement = null);
        Task<bool> UploadVoidAsync(RestMethod httpMethod, string path, string fieldName, string filename, byte[] file, Dictionary<string, object> formDataItems = null, string htmlElement = null);
    }
}