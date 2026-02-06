using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResultModels;

public class ResultConscriptStatus
{
    public string Result { get; set; }

    public string Description { get; set; }

    public string ExpirationDate { get; set; }

    //public string ErrorCode { get; set; }

    //public string Message { get; set; }

    public static ResultConscriptStatus Create(ResponseConscriptStatus data)
    {
        if (data == null)
            return null;

        return new ResultConscriptStatus
        {
            Result = data.Result,
            Description = data.Description,
            ExpirationDate = data.ExpirationDate.ToSafeString(),
            //ErrorCode = data.ErrorCode.ToSafeString(),
            //Message = data.Message.ToSafeString()
            

        };
    }
}

