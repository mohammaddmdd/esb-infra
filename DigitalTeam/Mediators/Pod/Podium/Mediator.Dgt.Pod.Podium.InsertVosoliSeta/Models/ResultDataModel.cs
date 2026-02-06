using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResultModels;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public ResultBillInfo BillInfo { get; set; }

        public static ResultData Create(Response response, ResponseBillInfo responseBillInfo)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                BillInfo = ResultBillInfo.Create(responseBillInfo)
            };
        }
    }
}
