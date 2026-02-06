using ResultData = Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result.Models.SubModels.ResultData;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }
        
        public ResultData ResultData { get; set; }            
    }
}
