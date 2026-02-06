using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Helpers;
using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels;
using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels
{
    public class ResultCheque
    {
        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public string MaturityDate { get; set; }

        public string Status { get; set; }

        public string ChequeType { get; set; }

        public ResultUser Issuer { get; set; }

        public string SayadId { get; set; }

        public static ResultCheque Create(ResponseCheque data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCheque()
            {
                Amount = data.Amount,
                ChequeType = data.ChequeType,
                SayadId = data.SayadId,
                Status = data.Status,
                Issuer = ResultUser.Create(data.Issuer),
                MaturityDate = data.MaturityDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}