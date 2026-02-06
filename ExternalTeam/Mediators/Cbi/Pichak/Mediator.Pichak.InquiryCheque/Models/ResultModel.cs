using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pichak.InquiryCheque.Models
{
    public interface IResponseBody { }
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }

    public class FailedResult : IResult, IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public FailedResultData ResultData { get; set; }

        public static IResult CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;
            return new FailedResult
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = FailedResultData.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponse failedValidationResponseModel, string requestTraceId)
        {
            if (failedValidationResponseModel == null)
                return null;
            var errorList = failedValidationResponseModel.errorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.Split('.').Last(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();

            return new FailedResult
            {
                IsSuccess = false,
                RsCode = rootMessage.RsCode,
                Message = rootMessage.FaMessage,
                ResultData = FailedResultData.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class FailedResultData
    {
        public string RequestTraceId { get; set; }
        public static FailedResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new FailedResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }

    public class Result : IResult, IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static IResult CreateSuccess(Message message, Response pichakResponse, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Set(pichakResponse, requestTraceId)
            };
        }
    }

    public class ResultData
    {
        public string RequestTraceId { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public string Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string Reason { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public int Currency { get; set; }
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public int ChequeStatus { get; set; }
        public int GuaranteeStatus { get; set; }
        public int BlockStatus { get; set; }
        public int Locked { get; set; }
        public List<Holder> Holders { get; set; }
        public List<Signer> Signers { get; set; }
        public string LockerBankCode { get; set; }
        public string LockerBranchCode { get; set; }
        public string IssueDate { get; set; }
        public string ToIban { get; set; }

        public static ResultData Set(Response pichakResponse, string requestTraceId)
        {
            if (pichakResponse == null)
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId,
                SayadId = pichakResponse.sayadId,
                SerialNo = pichakResponse.serialNo,
                SeriesNo = pichakResponse.seriesNo,
                FromIban = pichakResponse.fromIban,
                Amount = pichakResponse.amount,
                DueDate = pichakResponse.dueDate,
                Description = pichakResponse.description,
                Reason = pichakResponse.reason,
                BankCode = pichakResponse.bankCode,
                BranchCode = pichakResponse.branchCode,
                Currency = pichakResponse.currency,
                ChequeType = pichakResponse.chequeType,
                ChequeMedia = pichakResponse.chequeMedia,
                ChequeStatus = pichakResponse.chequeStatus,
                GuaranteeStatus = pichakResponse.guaranteeStatus,
                BlockStatus = pichakResponse.blockStatus,
                Locked = pichakResponse.locked,
                Holders = (pichakResponse.holders == null || !pichakResponse.holders.Any()) ? null : pichakResponse.holders.Select(Holder.Set).ToList(),
                Signers = (pichakResponse.signers == null || !pichakResponse.signers.Any()) ? null : pichakResponse.signers.Select(Signer.Set).ToList(),
                LockerBankCode = pichakResponse.lockerBankCode,
                LockerBranchCode = pichakResponse.lockerBranchCode,
                IssueDate = pichakResponse.issueDate,
                ToIban = pichakResponse.toIban
            };
        }

        public static ResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }

    public class Holder
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }

        public static Holder Set(PichakHolder holder)
        {
            if (holder == null)
                return null;

            return new Holder
            {
                Name = holder.name,
                IdCode = holder.idCode,
                IdType = holder.idType
            };
        }
    }

    public class Signer
    {
        public string Name { get; set; }
        public string LegalStamp { get; set; }

        public static Signer Set(PichakSigner signer)
        {
            if (signer == null)
                return null;
            return new Signer
            {
                Name = signer.name,
                LegalStamp = signer.legalStamp
            };
        }
    }
}