namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models.SubModels;

public class ResultData
{
    public int? MarriageRelation { get; set; }

    public static ResultData Create(Response response)
    {
        if(response is null)
            return null;

        if(response?.Result?.Data?.Payload is null)
            return null;

        return new ResultData
        {
            MarriageRelation = response.Result.Data.Payload
        };
    }
}
