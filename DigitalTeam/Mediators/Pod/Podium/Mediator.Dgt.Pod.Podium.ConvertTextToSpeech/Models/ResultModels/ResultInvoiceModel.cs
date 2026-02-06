using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

public class ResultInvoice
{
    public string Message { get; set; }

    public string InvoiceId { get; set; }

    public decimal? InvoiceAmount { get; set; }

    public string CreateDate { get; set; }


    public static ResultInvoice Create(ResponseInvoice data)
    {
        if (data == null)
            return null;

        return new ResultInvoice
        {
            Message = data.Message,
            CreateDate = data.Date.ToPersianDate(),
            InvoiceAmount = data.InvoiceAmount,
            InvoiceId = data.InvoiceId
        };
    }
}