using Mediator.Dgt.Esb.Ach.UpdateContractSettlement.Helpers;
using Microsoft.Extensions.Logging;
using System;

namespace Mediator.Dgt.Esb.Ach.UpdateContractSettlement.Models.OutputRequestModels
{
    public class OutputData
    {
        public string MerchantId { get; set; }

        public string TerminalId { get; set; }

        public string Iban { get; set; }

        public string PspCodes { get; set; }

        public bool Enable { get; set; }

        public string DocItemCommentFormat { get; set; }

        public string BillNumberFormat { get; set; }

        public DateTime ApplyDateFrom { get; set; }

        public DateTime? ApplyDateTo { get; set; }

        public static OutputData Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputData()
            {
                BillNumberFormat = inputRequest.BillNumberFormat,
                DocItemCommentFormat = inputRequest.DocItemCommentFormat,
                Enable = inputRequest.Enable ?? false,
                Iban = inputRequest.Iban,
                MerchantId = inputRequest.MerchantId,
                PspCodes = inputRequest.PspCodes,
                TerminalId = inputRequest.TerminalId,
                ApplyDateFrom = inputRequest.ApplyDateFrom.ToDateTime("ApplyDateFrom", logger).Value,
                ApplyDateTo = inputRequest.ApplyDateTo.ToDateTime("ApplyDateTo", logger)
            };
        }
    }
}