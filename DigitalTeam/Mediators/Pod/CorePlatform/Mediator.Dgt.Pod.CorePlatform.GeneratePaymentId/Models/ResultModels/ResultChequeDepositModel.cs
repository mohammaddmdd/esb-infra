using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResultModels
{
    internal class ResultChequeDeposit
    {
        public string PaymentId { get; set; }

        public bool? WithDraw { get; set; }

        //public ResultIssuer Issuer { get; set; }

        public string CreationDate { get; set; }

        public string PodMidAccount { get; set; }

        public ResultAccountInfo AccountInfo { get; set; }

        public string AccountPaymentIdType { get; set; }

        public string Identifier { get; set; }

        internal static ResultChequeDeposit Create(ResponseInnerResponse data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultChequeDeposit()
            {
                PaymentId = data.PaymentId,
                WithDraw = data.WithDraw,
                //Issuer = ResultIssuer.Create(data.Issuer),
                CreationDate = data.CreationDate.ConvertMilliSecondToDateTimeString(logger, ConstVariables.DateTimeFormatInMilliSeconds),
                PodMidAccount = data.PodMidAccount,
                AccountInfo = ResultAccountInfo.Create(data.AccountInfo),
                AccountPaymentIdType = data.AccountPaymentIdType,
                Identifier = data.Identifier
            };
        }
    }
}
