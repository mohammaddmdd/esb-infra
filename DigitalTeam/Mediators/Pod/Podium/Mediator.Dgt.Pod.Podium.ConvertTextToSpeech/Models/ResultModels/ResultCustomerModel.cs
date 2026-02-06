using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

public class ResultCustomer
{
    public string BusinessName { get; set; }

    public long? DailyLimit { get; set; }

    public static ResultCustomer Create(ResponseCustomer data)
    {
        if (data == null)
            return null;

        return new ResultCustomer
        {
            BusinessName = data.BusinessName,
            DailyLimit = data.DailyLimit
        };
    }
}