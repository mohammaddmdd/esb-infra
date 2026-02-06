using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.StartInstance.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            var data = new Dictionary<string, object>();

            switch (inputRequestModel.TransactionTypeCode)
            {
                default:
                case "1":
                    data.Add("amount", inputRequestModel.Data.Amount.ToSafeDecimal());
                    data.Add("sourceComment", inputRequestModel.Data.SourceComment);
                    data.Add("destinationDeposit", inputRequestModel.Data.DestinationDeposit);
                    data.Add("destinationComment", inputRequestModel.Data.DestinationComment);
                    data.Add("paymentId", inputRequestModel.Data.PaymentId);
                    break;
                case "2":
                    data.Add("amount", inputRequestModel.Data.Amount.ToSafeDecimal());
                    data.Add("sourceComment", inputRequestModel.Data.SourceComment);
                    data.Add("destinationIban", inputRequestModel.Data.DestinationDeposit);
                    data.Add("destinationComment", inputRequestModel.Data.DestinationComment);
                    data.Add("paymentId", inputRequestModel.Data.PaymentId);
                    data.Add("destinationFirstName", inputRequestModel.Data.DestinationFirstName);
                    data.Add("destinationLastName", inputRequestModel.Data.DestinationLastName);
                    data.Add("centralBankTransferDetailType", inputRequestModel.Data.CentralBankTransferDetailType);
                    break;
                case "3":
                    data.Add("amount", inputRequestModel.Data.Amount.ToSafeDecimal());
                    data.Add("comment", inputRequestModel.Data.SourceComment);
                    data.Add("destinationIban", inputRequestModel.Data.DestinationDeposit);
                    data.Add("instructionId", inputRequestModel.Data.PaymentId);
                    data.Add("destinationFirstName", inputRequestModel.Data.DestinationFirstName);
                    data.Add("destinationLastName", inputRequestModel.Data.DestinationLastName);
                    data.Add("centralBankTransferDetailType", inputRequestModel.Data.CentralBankTransferDetailType);
                    break;
                case "4":
                    data.Add("totalAmount", inputRequestModel.Data.Amount.ToSafeDecimal());
                    data.Add("sourceComment", inputRequestModel.Data.SourceComment);
                    data.Add("fileUniqueIdentifier", inputRequestModel.Data.TransactionId);
                    data.Add("comment", inputRequestModel.Data.DestinationComment);
                    data.Add("centralBankTransferDetailType", inputRequestModel.Data.CentralBankTransferDetailType);

                    var batchPayaInfos = new List<object>();
                    foreach (var item in inputRequestModel.Data.BatchPayaInfos)
                    {
                        if (!string.IsNullOrWhiteSpace(item.TrxAmount))
                        {
                            if (item.RowId!=null)
                            {
                                batchPayaInfos.Add(new
                                {
                                    comment = item.Comment,
                                    paymentId = item.PaymentId,
                                    bankName = item.BankName,
                                    shebaNumber = item.IbanNumber,
                                    firstName = item.FirstName,
                                    lastName = item.LastName,
                                    amount = item.TrxAmount.ToSafeDecimal(),
                                    rowId = item.RowId
                                });
                            }
                            else
                            {
                                batchPayaInfos.Add(new
                                {
                                    comment = item.Comment,
                                    paymentId = item.PaymentId,
                                    bankName = item.BankName,
                                    shebaNumber = item.IbanNumber,
                                    firstName = item.FirstName,
                                    lastName = item.LastName,
                                    amount = item.TrxAmount.ToSafeDecimal(),
                                });
                            }

                        }
                        else
                        {
                            if (item.RowId != null)
                            {
                                batchPayaInfos.Add(new
                                {
                                    comment = item.Comment,
                                    paymentId = item.PaymentId,
                                    bankName = item.BankName,
                                    shebaNumber = item.IbanNumber,
                                    firstName = item.FirstName,
                                    lastName = item.LastName,
                                    rowId = item.RowId
                                });
                            }
                            else
                            {
                                batchPayaInfos.Add(new
                                {
                                    comment = item.Comment,
                                    paymentId = item.PaymentId,
                                    bankName = item.BankName,
                                    shebaNumber = item.IbanNumber,
                                    firstName = item.FirstName,
                                    lastName = item.LastName,
                                });
                            }
                        }
                    }
                    data.Add("batchPayaInfos", batchPayaInfos);

                    break;
            }

            return new Dictionary<string, object>
            {
                { "designId", inputRequestModel.DesignId },
                { "data", data }
            }
            .ToJson()
            .ConvertToBytes();
        }
    }
}