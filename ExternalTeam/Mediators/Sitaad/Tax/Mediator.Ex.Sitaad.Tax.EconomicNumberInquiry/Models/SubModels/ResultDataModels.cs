namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

public class ResultData
{
    public bool? IsValid { get; set; }

    public string GamId { get; set; }

    public static ResultData Create(ApiGatewayDataResponse apiGatewayData)
    {
        if (apiGatewayData is null)
            return null;

        return new ResultData
        {
            GamId = apiGatewayData.GamId,
            IsValid = apiGatewayData.IsValid
        };
    }
}
