namespace ServiceBus.Dashboard.UI.Infra
{
    public class PaginModel
    {
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageNo { get; set; } = 1;

    }

    public class ApiResult<T>
    {
        public T Data { get; set; }
        public bool IsSuccess { get; set; }

        public static ApiResult<T> Build(T data, bool isSuccess)
        {
            return new ApiResult<T>
            {
                Data = data,
                IsSuccess = isSuccess
            };
        }
    }

    public enum ComponentMode
    {
        View,
        Edit,
        New
    }
}
