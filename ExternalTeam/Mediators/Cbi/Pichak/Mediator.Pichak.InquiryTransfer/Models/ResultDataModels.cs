using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    public class SuccessResultData
    {
        public string RequestTraceId { get; set; }
        public string SayadId { get; set; }
        public string BranchCode { get; set; }
        public string BankCode { get; set; }
        public int BlockStatus { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Reason { get; set; }
        public int Currency { get; set; }
        public int ChequeStatus { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public int GuaranteeStatus { get; set; }
        public int Locked { get; set; }
        public string GiveBack { get; set; }
        public string CurTransferDescription { get; set; }
        public string CurTransferReason { get; set; }
        public List<ResultHolder> Holders { get; set; }
        public List<ResultReceiver> Receivers { get; set; }

        internal static SuccessResultData Set(SuccessResponse responseModel, string traceId)
        {
            if (responseModel == null)
                return null;

            var successResultData = new SuccessResultData
            {
                Amount = responseModel.Amount,
                BankCode = responseModel.BankCode,
                BlockStatus = responseModel.BlockStatus,
                BranchCode = responseModel.BranchCode,
                ChequeMedia = responseModel.ChequeMedia,
                ChequeStatus = responseModel.ChequeStatus,
                ChequeType = responseModel.ChequeType,
                Currency = responseModel.Currency,
                CurTransferDescription = responseModel.CurTransferDescription,
                CurTransferReason = responseModel.CurTransferReason,
                Description = responseModel.Description,
                DueDate = responseModel.DueDate,
                FromIban = responseModel.FromIban,
                GiveBack = responseModel.GiveBack,
                GuaranteeStatus = responseModel.GuaranteeStatus,
                Locked = responseModel.Locked,
                Reason = responseModel.Reason,
                RequestTraceId = traceId,
                SayadId = responseModel.SayadId,
                SerialNo = responseModel.SerialNo,
                SeriesNo = responseModel.SeriesNo,
                Holders = GetHolders(responseModel.Holders),
                Receivers = GetReceivers(responseModel.Receivers)
            };
            return successResultData;
        }

        private static List<ResultHolder> GetHolders(List<ResponseHolder> holders)
        {
            return holders != null && holders.Any() ? holders.Select(ResultHolder.Set).ToList() : null;
        }

        private static List<ResultReceiver> GetReceivers(List<ResponseReceiver> receivers)
        {
            return receivers != null && receivers.Any() ? receivers.Select(ResultReceiver.Set).ToList() : null;
        }
    }

    public class UnSuccessResultData
    {
        public string RequestTraceId { get; set; }

        internal static UnSuccessResultData Set(string traceId)
        {
            return new UnSuccessResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
