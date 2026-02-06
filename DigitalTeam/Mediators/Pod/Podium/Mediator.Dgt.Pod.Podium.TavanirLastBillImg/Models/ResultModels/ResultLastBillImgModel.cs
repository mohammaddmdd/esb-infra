using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResultModels
{
    public class ResultLastBillImage
    {

        public string Date { get; set; }

        public ResultLastBillImageData LastBillImage { get; set; }

        public string SessionKey { get; set; }

        public static ResultLastBillImage Create(ResponseProviderLastBillImage data)
        {
            if (data == null)
                return null;

            return new ResultLastBillImage()
            {
                Date = data.TimeStamp.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", ConstVariables.DateFormat),
                SessionKey = data.SessionKey,
                LastBillImage = ResultLastBillImageData.Create(data.Data)

            };
        }


    }
}
