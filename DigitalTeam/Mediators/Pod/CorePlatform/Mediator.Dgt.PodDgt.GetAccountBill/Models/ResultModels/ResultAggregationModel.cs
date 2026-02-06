using Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResultModels;

public class ResultAggregation
{
    public long? TotalCreditor { get; set; }

    public long? TotalDebtor { get; set; }

    public static ResultAggregation Create(ResponseAggregation data)
    {
        if (data == null)
            return null;

        return new ResultAggregation
        {
            TotalCreditor = data.TotalCreditor,
            TotalDebtor = data.TotalDebtor,
        };

    }
}
