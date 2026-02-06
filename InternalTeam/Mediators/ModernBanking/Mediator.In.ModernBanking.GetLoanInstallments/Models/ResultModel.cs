using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetLoanInstallments.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string SetFailed(Message message, string providerMessage)
        {
            return new ResultModel()
            {
                IsSuccess = false,
                Message = string.IsNullOrEmpty(providerMessage) ? message.FaMessage : providerMessage,
                RsCode = message.RsCode,
            }.ToJson();
        }
        public static string SetSuccess(ResponseModelSuccess modelSuccess, Message message)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Set(modelSuccess)
            }.ToJson();
        }
    }
    public class ResultDataModel
    {

        public List<InstallmentResult> Installments { get; set; }
        public string InstallmentsCount { get; set; }
        public string InstallmentsPageSize { get; set; }
        public string IsPaid { get; set; }




        public static ResultDataModel Set(ResponseModelSuccess responseModel)
        {
            return new ResultDataModel()
            {
                InstallmentsCount = responseModel?.InstallmentsCount.ToSafeString(),
                InstallmentsPageSize = responseModel?.InstallmentsPageSize.ToSafeString(),
                IsPaid = responseModel.IsPaid.ToString(),
                Installments = new List<InstallmentResult>(responseModel?.Installments?.Select(x => new InstallmentResult()
                {
                    Amount = x?.Amount.ToSafeString(),
                    DateOfInstallment = x?.DateOfInstallment,
                    DateOfInstallmentObject = x?.DateOfInstallmentObject,
                    InstallmentPayments = new List<InstallmentPaymentsResult>(x.InstallmentPayments?.Select(payment => new InstallmentPaymentsResult()
                    {
                        Amount = payment?.Amount.ToSafeString(),
                        Date = payment?.Date,
                        Interest = payment?.Interest.ToSafeString(),
                        PaymentForType = payment?.PaymentForType,
                        Penalty = payment?.Penalty.ToSafeString()
                    })),
                    InterestAmount = x?.InterestAmount.ToSafeString(),
                    IsDelayedPayment = x?.IsDelayedPayment.ToString(),
                    MainAmount = x?.MainAmount.ToSafeString(),
                    MainPenalty = x?.MainPenalty.ToSafeString(),
                    PayAmount = x?.PayAmount.ToSafeString(),
                    RemainInstallmentAmount = x?.RemainInstallmentAmount.ToSafeString(),
                    RemainPenalty = x?.RemainPenalty.ToSafeString(),
                    RowNum = x?.RowNum.ToSafeString(),
                    Status = x?.Status.ToSafeString(),
                    TotalRemain = x?.TotalRemain.ToSafeString()
                }).ToList())
            };
        }
    }
}
