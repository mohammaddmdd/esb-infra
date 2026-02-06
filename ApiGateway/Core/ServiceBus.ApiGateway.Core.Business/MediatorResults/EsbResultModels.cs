namespace ServiceBus.ApiGateway.Core.Business.MediatorResults
{
    public class BaseEsbResultModel
    {      
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
    }
    public class EsbResultModel<T> : BaseEsbResultModel
    {
        public T ResultData { get; set; }
    }

    public class EsbOldResultModel<T> : BaseEsbResultModel
    {
        public T OldResultData { get; set; }
    }
}
