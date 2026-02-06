using Digital.Test.Unit.Infrastructure;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelBlockCustomerAccount.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = new ResultInnerResult()
                {
                    Amount = response.Result?.Amount,
                    BlockedUser = CreateResultBlockedUser(response.Result?.BlockedUser),
                    BranchCode = response.Result?.BranchCode,
                    CauseType = response.Result?.CauseType,
                    CreationDate = response.Result?.CreationDate.ToSafeStringDateTimeWithoutDefault("yyyy/MM/dd HH:mm:ss.fff"),
                    Currency = CreateResultCurrency(response.Result?.Currency),
                    Id = response.Result?.Id,
                    LetterInfo = CreateResultLetterInfo(response.Result?.LetterInfo),
                    SrcWallet = response.Result?.SrcWallet,
                    Status = response.Result?.Status,
                    Type = response.Result?.Type,
                    UnblockAmount = response.Result?.UnblockAmount,
                    WillBeBlockAmount = response.Result?.WillBeBlockAmount,
                    Deadline = response.Result?.BlockEndDate.ToSafeStringDateTimeWithoutDefault("yyyy/MM/dd HH:mm:ss.fff"),
                    Context = response.Result?.Description,
                    Wallet = CreateResultWallet(response.Result?.Wallet),
                    Issuer = CreateResultIssuer(response.Result?.Issuer),
                    TransactionId = response.Result?.UniqueId,
                    CancelDate = response.Result?.CancelDate.ToSafeStringDateTimeWithoutDefault("yyyy/MM/dd HH:mm:ss.fff"),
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
                ProfileImage = data.ProfileImage,
            };
        }

        private ResultCurrency CreateResultCurrency(ResponseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCurrency()
            {
                Name = data.Name,
                Code = data.Code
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
                Date = data.LetterDate.ToSafeStringDateTimeWithoutDefault("yyyy/MM/dd HH:mm:ss.fff"),
                ReceiptDate = data.ReceiptDate.ToSafeStringDateTimeWithoutDefault("yyyy/MM/dd HH:mm:ss.fff"),
                Context = data.Description,
                CauseValue = data.Cause,
                Organization = data.Organization,
                FileAddress = data.FileAddress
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

        private ResultIssuer CreateResultIssuer(ResponseIssuer data)
        {
            if (data == null)
                return null;

            return new ResultIssuer()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                ProfileImage = data.ProfileImage
            };
        }
    }
}
