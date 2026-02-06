using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class SmallDomainTransferCardTransaction
    {
        public bool IsSuccess { get; set; }
        public long Amount { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public TransactionKind DataKind { get; set; }
        public string MerchantId { get; set; }
        public string TermId { get; set; }
        public string TerminalType { get; set; }
        public string EncryptDestinationPAN { get; set; }
        public string EncryptSourcePAN { get; set; }

        public static SmallDomainTransferCardTransaction Set(TransferCardTransaction model)
        {
            if (model == null)
                return null;
            return new SmallDomainTransferCardTransaction
            {
                IsSuccess = model.IsSuccess,
                DataKind = model.TransactionType,
                RegistrationDate=model.RegistrationDate,
                EncryptDestinationPAN = model.EncryptDestinationPAN,
                EncryptSourcePAN = model.EncryptSourcePAN,
                Amount = model.Amount,
                MerchantId = model.MerchantId,
                TermId = model.TermId,
                TerminalType=model.TerminalType
            };
        }
    }
}
