using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Models
{
    public interface IResult
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }

    public class FailedResultTest : IResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public FailedResultDataTest ResultData { get; set; }

        public static IResult CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;
            return new FailedResultTest
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = FailedResultDataTest.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponseTest failedValidationResponseModel, string requestTraceId)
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

            return new FailedResultTest
            {
                IsSuccess = false,
                RsCode = rootMessage.RsCode,
                Message = rootMessage.FaMessage,
                ResultData = FailedResultDataTest.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }

    public class FailedResultDataTest
    {
        public string RequestTraceId { get; set; }
        public static FailedResultDataTest Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new FailedResultDataTest
            {
                RequestTraceId = requestTraceId
            };
        }
    }

    public class ResultTest : IResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataTest ResultData { get; set; }

        public static IResult CreateSuccess(Message message, ResponseTest pichakResponse, string requestTraceId)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(pichakResponse, requestTraceId)
            };
        }
    }

    public class ResultDataTest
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

        public static ResultDataTest Set(ResponseTest pichakResponse, string requestTraceId)
        {
            if (pichakResponse == null)
                return null;

            return new ResultDataTest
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
                ToIban = pichakResponse.toIban,
            };
        }

        public static ResultDataTest Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultDataTest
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
