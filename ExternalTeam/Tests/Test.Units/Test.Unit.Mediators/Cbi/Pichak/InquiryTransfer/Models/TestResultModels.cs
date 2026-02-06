using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models
{
    public class TestGeneralResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class TestSuccessResult : TestGeneralResult
    {
        public TestSuccessResultData ResultData { get; set; }

        internal static TestSuccessResult CreateResultData(TestSuccessResponse responseModel, Message message, string traceId)
        {
            if (message == null || !responseModel.holders.Any())
                return null;
            return new TestSuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = TestSuccessResultData.Set(responseModel, traceId)
            };
        }
    }

    public class TestUnSuccessResult : TestGeneralResult
    {
        public TestUnSuccessResultData ResultData { get; set; }

        internal static TestUnSuccessResult CreateFailedResponse(TestFailedValidationResponse failedResponse, Message validationMessage, Message message, string traceId)
        {
            List<ErrorItem> errorList = null;

            if (failedResponse != null && validationMessage != null)
            {
                errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                    .Select(e =>
                        new ErrorItem
                        {
                            Desc = validationMessage.FaMessage,
                            Code = validationMessage.RsCode,
                            ParamName = e.Key.Split('.').LastOrDefault(),
                            ParamPath = e.Key
                        }).ToList();
            }

            return new TestUnSuccessResult
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = TestUnSuccessResultData.Set(traceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class TestSuccessResultData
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
        public List<TestEsbHolder> Holders { get; set; }
        public List<TestEsbReceiver> Receivers { get; set; }

        internal static TestSuccessResultData Set(TestSuccessResponse responseModel, string traceId)
        {
            if (responseModel == null)
                return null;

            var successResultData = new TestSuccessResultData
            {
                Amount = responseModel.amount,
                BankCode = responseModel.bankCode,
                BlockStatus = responseModel.blockStatus,
                BranchCode = responseModel.branchCode,
                ChequeMedia = responseModel.chequeMedia,
                ChequeStatus = responseModel.chequeStatus,
                ChequeType = responseModel.chequeType,
                Currency = responseModel.currency,
                CurTransferDescription = responseModel.curTransferDescription,
                CurTransferReason = responseModel.curTransferReason,
                Description = responseModel.description,
                DueDate = responseModel.dueDate,
                FromIban = responseModel.fromIban,
                GiveBack = responseModel.giveBack,
                GuaranteeStatus = responseModel.guaranteeStatus,
                Locked = responseModel.locked,
                Reason = responseModel.reason,
                RequestTraceId = traceId,
                SayadId = responseModel.sayadId,
                SerialNo = responseModel.serialNo,
                SeriesNo = responseModel.seriesNo,
                Holders = GetHolders(responseModel.holders),
                Receivers = GetReceivers(responseModel.receivers)
            };
            return successResultData;
        }

        private static List<TestEsbHolder> GetHolders(List<TestHolder> holders)
        {
            return holders != null && holders.Any() ? holders.Select(TestEsbHolder.Set).ToList() : null;
        }

        private static List<TestEsbReceiver> GetReceivers(List<TestReceiver> receivers)
        {
            return receivers != null && receivers.Any() ? receivers.Select(TestEsbReceiver.Set).ToList() : null;
        }
    }

    public class TestEsbHolder
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public int AcceptTransfer { get; set; }
        public string LastActionDate { get; set; }

        internal static TestEsbHolder Set(TestHolder holder)
        {
            if (holder == null)
                return null;

            return new TestEsbHolder
            {
                Name = holder.name,
                IdCode = holder.idCode,
                IdType = holder.idType,
                AcceptTransfer = holder.acceptTransfer,
                LastActionDate = holder.lastActionDate
            };
        }
    }

    public class TestEsbReceiver
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public string ShahabId { get; set; }

        internal static TestEsbReceiver Set(TestReceiver receiver)
        {
            return new TestEsbReceiver
            {
                Name = receiver.name,
                IdCode = receiver.idCode,
                IdType = receiver.idType,
                ShahabId = receiver.shahabId
            };
        }
    }

    public class TestUnSuccessResultData
    {
        public string RequestTraceId { get; set; }

        internal static TestUnSuccessResultData Set(string traceId)
        {
            return new TestUnSuccessResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
