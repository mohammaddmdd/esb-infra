using Mediator.Ex.Safteh.CreatePromissory.Result.Models.SubModels;

namespace Mediator.Ex.Safteh.CreatePromissory.Result.Models
{
    public class UnsignedIssuePdfInputRequest
    {
        public bool IsSuccess { get; set; }

        public UnsignedIssuePdfResultData ResultData { get; set; }        
    }
    public class CreatePromissoryInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public CreatePromissoryResultData ResultData { get; set; }
    }
}
