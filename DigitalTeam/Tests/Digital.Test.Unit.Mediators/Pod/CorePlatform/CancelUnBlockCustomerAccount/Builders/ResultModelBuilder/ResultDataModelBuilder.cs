using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Shared;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelUnBlockCustomerAccount.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response)
        {
            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = new ResultBlockInfo()
                {
                    Amount = response.Result?.Amount,
                    BlockedUser = CreateResultBlockedUser(response.Result?.BlockedUser),
                    BranchCode = response.Result?.BranchCode,
                    CauseType = response.Result?.CauseType,
                    CreationDate = response.Result?.CreationDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                    Currency = CreateResultCurrency(response.Result?.Currency),
                    Id = response.Result?.Id,
                    LetterInfo = CreateResultLetterInfo(response.Result?.LetterInfo),
                    SrcWallet = response.Result?.SrcWallet,
                    Status = response.Result?.Status,
                    Type = response.Result?.Type,
                    UnblockAmount = response.Result?.UnblockAmount,
                    WillBeBlockAmount = response.Result?.WillBeBlockAmount,
                    Deadline = response.Result?.BlockEndDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                    Context = response.Result?.Description,
                    Wallet = CreateResultWallet(response.Result?.Wallet),
                    Issuer = CreateResultBlockedUser(response.Result?.Issuer),
                    TransactionId = response.Result?.UniqueId,
                    UnblockInfoList = CreateResultUnblockInfoList(response.Result?.UnblockInfoSrvList),
                    CancelDate = response.Result?.CancelDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat)
                }
            };
        }

        private ResultBlockedUser CreateResultBlockedUser(ResponseBlockedUser data)
        {
            if (data == null)
                return null;

            return new ResultBlockedUser()

            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                ProfileImage = data.ProfileImage
            };
        }

        private ResultCurrency CreateResultCurrency(ResponseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCurrency()
            {
                Code = data.Code,
                Name = data.Name
            };
        }

        private ResultLetterInfo CreateResultLetterInfo(ResponseLetterInfo data)
        {
            if (data == null)
                return null;

            return new ResultLetterInfo()
            {
                LetterIdentifier = data.Id,
                Title = data.Title,
                Number = data.Number,
                Date = data.LetterDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                ReceiptDate = data.ReceiptDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                Context = data.Description,
                CauseValue = data.Cause,
                FileAddress = data.FileAddress,
                Organization = data.Organization
            };
        }

        private ResultWallet CreateResultWallet(ResponseWallet data)
        {
            if (data == null)
                return null;

            return new ResultWallet()
            {
                Code = data.Code,
                Name = data.Name
            };
        }

        private List<ResultUnblockInfoList> CreateResultUnblockInfoList(List<ResponseUnblockInfoSrvList> data)
        {
            if (data == null)
                return null;

            return data.Select(e => new ResultUnblockInfoList()
            {
                Id = e.Id,
                CreationDate = e.CreationDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                Issuer = CreateResultBlockedUser(e.Issuer),
                UnblockInfoLetter = CreateResultUnblockInfoLetter(e.UnblockInfoLetterSrv),
                Context = e.Description
            }).ToList();
        }

        private ResultUnblockInfoLetter CreateResultUnblockInfoLetter(ResponseUnblockInfoLetter data)
        {
            if (data == null)
                return null;

            return new ResultUnblockInfoLetter()
            {
                LetterIdentifier = data.Id,
                Title = data.Title,
                Number = data.Number,
                Date = data.LetterDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                ReceiptDate = data.ReceiptDate.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                Context = data.Description,
                CauseValue = data.Cause,
                FileAddress = data.FileAddress,
                Organization = data.Organization
            };
        }
    }
}
