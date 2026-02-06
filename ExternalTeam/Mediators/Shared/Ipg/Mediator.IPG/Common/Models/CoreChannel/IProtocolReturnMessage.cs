namespace Fanap.IPG.Common.Models.CoreChannel
{
    public interface IProtocolReturnMessage
    {
        bool IsSuccessful { get; set; }

        string Message { get; set; }

        int ResultCode { get; set; }
        string ProviderResponseCode { get; set; }

        object GetOutputData();
    }
}
