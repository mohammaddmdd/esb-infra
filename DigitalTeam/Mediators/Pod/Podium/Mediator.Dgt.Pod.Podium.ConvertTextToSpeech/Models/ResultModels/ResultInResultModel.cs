using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

public class ResultInResult
{
    public string RequestId { get; set; }

    public long? WordCount { get; set; }

    public ResultCustomer Customer { get; set; }

    public ResultPodSpace PodSpace { get; set; }

    public ResultInvoice Invoice { get; set; }

    public List<ResultProcessDetail> ProcessDetail { get; set; }

    public string RequestDate { get; set; }


    public static ResultInResult Create(ResponseInnerResult data)
    {
        if (data == null)
            return null;

        return new ResultInResult
        {
            RequestDate = data.Date.ToPersianDate(),
            RequestId = data.RequestId,
            WordCount = data.WordCount,
            ProcessDetail = data.ProcessDetail?.Select(ResultProcessDetail.Create).ToList(),
            Invoice = ResultInvoice.Create(data.Invoice),
            Customer = ResultCustomer.Create(data.Customer),
            PodSpace = ResultPodSpace.Create(data.PodSpace)
        };
    }
}
