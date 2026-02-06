using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.ModernBanking.PayInstallment.Models
{
    public class OutputRequestModel
    {
        public string respiteSerial { get; set; }
        public string depositNumber { get; set; }
        public decimal amount { get; set; }
        public static string Create(InputRequestModel inputRequest)
        {
            return new OutputRequestModel()
            {
                respiteSerial = inputRequest.RespiteSerial,
                depositNumber = inputRequest.DepositNumber,
                amount = inputRequest.Amount.ToSafeDecimal(),
            }.ToJson();
        }
    }
}
