using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.BlockDepositWithoutAmountPhoenix.Start.Models
{
    public class DigitalRequestModel
    {
        public string Iban { get; set; }

        public int? Organization { get; set; }

        public string Currency { get; set; }

        public string Type { get; set; }

        public string TransactionId { get; set; }

        public string LetterTitle { get; set; }

        public string Number { get; set; }

        public string LetterDate { get; set; }

        public string LetterDescription { get; set; }

        public string BlockLetterCause { get; set; }

        public string LetterFileAddress { get; set; }

        public string DueDate { get; set; }

        public string Port { get; set; }

        public static DigitalRequestModel CreateRequestModel(InputRequestModel inputRequestModel)
        {
            string type = "";
            switch (inputRequestModel.BlockTypeCode?.ToUpper())
            {
                case "FULLDEPOSITBLOCKTYPE":
                    {
                        type = "BLOCKINFO_TYPE_FOR_COMPLETE_CUSTOMER_ACCOUNT";
                        break;
                    }
                case "WITHDRAWBLOCKTYPE":
                    {
                        type = "BLOCKINFO_TYPE_FOR_WITHDRAW_CUSTOMER_ACCOUNT";
                        break;
                    }
                default:
                    throw new ApplicationException("Invalid BlockTypeCode");
            }
            var iban = inputRequestModel.Iban.ToLower().Contains("ir") ? inputRequestModel.Iban.ToLower().Replace("ir", "") : inputRequestModel.Iban;
            return new DigitalRequestModel
            {
                TransactionId = inputRequestModel.TransactionId,
                Iban = iban,
                Organization = inputRequestModel.OrganizationCode.ToSafeInt(),
                Currency = inputRequestModel.SwiftCode,
                Type = type,
                LetterTitle = inputRequestModel.LetterTitle,
                Number = inputRequestModel.LetterNumber,
                LetterDate = inputRequestModel.LetterDate,
                LetterDescription = inputRequestModel.LetterContext,
                BlockLetterCause = inputRequestModel.LetterCauseCode,
                LetterFileAddress = inputRequestModel.LetterFileAddress,
                DueDate = inputRequestModel.DueDate,
                Port = inputRequestModel.Port,
            };
        }
    }
}
