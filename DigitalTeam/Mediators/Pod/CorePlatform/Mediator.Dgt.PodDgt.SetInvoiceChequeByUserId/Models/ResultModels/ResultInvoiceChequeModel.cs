using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Helpers;
using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels;
using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels
{
    public class ResultInvoiceCheque
    {
        public long? Id { get; set; }

        public ResultUser Issuer { get; set; }

        public ResultUser Caller { get; set; }

        public string Status { get; set; }

        public string CreationDate { get; set; }

        public ResultInvoice Invoice { get; set; }

        public ResultCheque Cheque { get; set; }

        public static ResultInvoiceCheque Create(ResponseInvoiceCheque data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInvoiceCheque()
            {
                Id = data.Id,
                Status = data.Status,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Caller = ResultUser.Create(data.Caller),
                Issuer = ResultUser.Create(data.Issuer),
                Invoice = ResultInvoice.Create(data.Invoice),
                Cheque = ResultCheque.Create(data.Cheque, logger)
            };
        }
    }
}