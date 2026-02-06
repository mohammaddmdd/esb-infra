using Mediator.In.Core.IssueDocument.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Mediator.In.Core.IssueDocument.Start.Validator
{
    public class CommonHelper
    {
        internal static bool CheckIsPod(DispatcherMessage dispatcherMessage, InputRequestModel requestModel, ILogger logger)
        {
            dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);
            if (string.IsNullOrEmpty(bankName))
                logger.LogWarning($"ApiOptions don't have key: BankName");

            if (bankName.ToLower() == "pasargad")
            {
                PodValidation(requestModel);
                if (CheckInputIsPod(dispatcherMessage, requestModel))
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        private static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var accountNumber = requestModel.DocumentItem != null && requestModel.DocumentItem.Any() ?
                requestModel.DocumentItem.Where(a => a.IsDeptor == true).Select(a => a.AccountNumber).FirstOrDefault() : requestModel.SourceAccount;

            if (!string.IsNullOrEmpty(accountNumber))
            {
                if (accountNumber.Contains("."))
                    requestModel.DepositNumber = accountNumber;
                else if (accountNumber.ToLower().Replace("ir", "").Length == 24)
                    requestModel.Iban = accountNumber;
            }

            if (!string.IsNullOrEmpty(requestModel.DepositNumber))
            {
                var depositNumber = requestModel.DepositNumber.Split('.');
                return depositNumber?.Length == 2 || (depositNumber?.Length == 4 && depositNumber?.FirstOrDefault() == "777");
            }
            else if (!string.IsNullOrEmpty(requestModel.Iban))
                return requestModel.Iban.ToLower().Replace("ir", "").Substring(2, 8) == dispatcherMessage.ApiOptions["PodIbanPattern"];
            else
                return false;
        }

        private static void PodValidation(InputRequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.Iban) && requestModel.Iban.ToLower().Replace("ir", "").Length != 24)
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Iban" } });
        }

        internal static void DestinationMediator(bool? isPod, DispatcherMessage dispatcherMessage, ILogger logger, InputRequestModel inputRequestModel)
        {
            if (isPod == true)
            {
                logger.LogInformation("Mediator.Dgt.Pod.CorePlatform.CompleteSettlement Called");
                var podToken = dispatcherMessage.RequestHeaders.Where(requestHeader => requestHeader.Key.Contains("BusinessToken", StringComparison.OrdinalIgnoreCase)).AnyNotNull() ? dispatcherMessage.RequestHeaders["BusinessToken"].FirstOrDefault() : null;
                dispatcherMessage.SecondaryBodyBytes = DigitalRequestModel.CreateRequestModel(inputRequestModel, podToken).ToJson().ConvertToBytes();
            }
            else
            {
                logger.LogInformation("Mediator.Core.IssueDocument called");
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.IssueDocument");
            }
        }

        public static void ValidateIsDebtor(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            if (inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any())
            {
                foreach (var documentItem in inputRequestModel.DocumentItem)
                {
                    if (documentItem.IsDebtor == null && documentItem.IsDeptor == null)
                    {
                        throw new MediatorException("InvalidPersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "IsDebtor" } });
                    }
                    if (documentItem.IsDebtor != null && documentItem.IsDeptor == null)
                    {
                        documentItem.IsDeptor = documentItem.IsDebtor.Value;
                    }
                }
            }
        }

        internal static void SetDigitalParams(InputRequestModel inputRequestModel, ref string firstName, ref string lastName, ref string destAccountNumber, ref string srcAccountNumber, ref string srcIban, ref decimal amount)
        {
            if (inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any())
            {
                foreach (var documentItem in inputRequestModel.DocumentItem)
                {
                    amount = documentItem.Amount;
                    if (documentItem.IsDeptor == false)
                    {
                        firstName = documentItem?.TransactionFirstName;
                        lastName = documentItem?.TransactionLastName;
                        destAccountNumber = documentItem?.AccountNumber;
                    }
                    if (documentItem.IsDeptor == true)
                    {
                        if (documentItem.AccountNumber.Contains('.'))
                            srcAccountNumber = documentItem?.AccountNumber;
                        else
                            srcIban = documentItem?.AccountNumber;
                    }
                    const string TransactionFirstName = "transactionFirstName";
                    const string TransactionLastName = "transactionLastName";

                    if (string.IsNullOrEmpty(firstName) && documentItem.SystemMetaData is not null)
                    {
                        firstName = documentItem.SystemMetaData.FirstOrDefault(x => x.Key.Equals(TransactionFirstName, System.StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty;
                    }

                    if (string.IsNullOrEmpty(lastName) && documentItem.SystemMetaData is not null)
                    {
                        lastName = documentItem.SystemMetaData.FirstOrDefault(x => x.Key.Equals(TransactionLastName, System.StringComparison.OrdinalIgnoreCase))?.Value ?? string.Empty;

                    }
                }
            }
            else if (!string.IsNullOrEmpty(inputRequestModel.SourceAccount) && inputRequestModel.Creditors.AnyNotNull())
            {
                firstName = inputRequestModel.FirstName; 
                lastName = inputRequestModel.LastName;
                destAccountNumber = inputRequestModel.Creditors.FirstOrDefault()?.DestinationAccount;
                amount = inputRequestModel.SourceAmount??0;
                srcIban = inputRequestModel.SourceAccount;

            }
        }

        internal static void ValidateAccountNumber(InputRequestModel inputRequestModel)
        {
            var accountNumber = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
                    inputRequestModel.DocumentItem.Where(a => a.IsDeptor == true).Select(a => a.AccountNumber).FirstOrDefault() : inputRequestModel.SourceAccount;

            if (!string.IsNullOrEmpty(accountNumber))
            {
                if (accountNumber.Contains("."))
                    inputRequestModel.DepositNumber = accountNumber;
                else if (accountNumber.ToLower().Replace("ir", "").Length == 24)
                    inputRequestModel.Iban = accountNumber;
            }

        }

        internal static void ValidateAmount(InputRequestModel inputRequestModel)
        {
            var bedAmount = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
                    inputRequestModel.DocumentItem.Where(a => a.IsDeptor == true).Select(a => a.Amount).FirstOrDefault() : 0;

            var besAmount = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
                   inputRequestModel.DocumentItem.Where(a => a.IsDeptor == false).Select(a => a.Amount).FirstOrDefault() : 0;

            if (bedAmount != besAmount)
            {
                throw new MediatorException("Invalid amounts", 1107);
            }
        }

        internal static InputRequestModel CreateOldPattern(InputRequestModel inputRequestModel) 
        {
            return new InputRequestModel
            {
                SourceAccount = inputRequestModel.SourceAccount,
                DepositNumber = inputRequestModel.DepositNumber,
                Iban = inputRequestModel.Iban,
                TransactionId = inputRequestModel.TransactionId,
                FirstName = inputRequestModel.FirstName,
                LastName = inputRequestModel.LastName,
                SourceAmount = inputRequestModel.SourceAmount,
                SystemMetaData = inputRequestModel.SystemMetaData,
                TransferBillNumber = inputRequestModel.TransferBillNumber,
                DeactiveBillNumStarPrefix = inputRequestModel.DeactiveBillNumStarPrefix,
                Creditors = inputRequestModel.Creditors.Select(x =>
                {
                    var creditor = new Creditor 
                    {
                        DestinationAccount = x.DestinationAccount,
                        DestinationAmount = x.DestinationAmount,
                        DestinationComment = x.DestinationComment,
                        SystemMetaData = x.SystemMetaData
                    };
                    return creditor;
                }).ToList()
            };
        }

        public static string GetCompleteSettlementDetailType(string detailType)
        {
            if (string.IsNullOrEmpty(detailType) || !Enum.TryParse(typeof(DetailTypeEnum), detailType, out object detailTypeEnum) || !Enum.IsDefined(typeof(DetailTypeEnum), detailType))
                return detailType;

            return detailTypeEnum switch
            {
                DetailTypeEnum.POSA_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_DEPOSIT_SALARY",
                DetailTypeEnum.IOSP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_INSURANCE_SERVICE_AFFAIR",
                DetailTypeEnum.HIPA_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_HEALTH_AFFAIR",
                DetailTypeEnum.ISAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_STOCK_INVESTMENT_AFFAIR",
                DetailTypeEnum.FXAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_CURRENCY_AFFAIRS",
                DetailTypeEnum.DRPA_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_BILL_DEBT_PAYMENT",
                DetailTypeEnum.RTAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_PENSION_AFFAIRS",
                DetailTypeEnum.MPTP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_MOVABLE_PROPERTY_TRANSACTIONS",
                DetailTypeEnum.IMPT_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_REAL_ESTATE_TRANSACTIONS",
                DetailTypeEnum.LMAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_MANAGE_LIQUIDITY",
                DetailTypeEnum.CDAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_CUSTOMS_DUTIES",
                DetailTypeEnum.TCAP_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_TAX_SETTLEMENT",
                DetailTypeEnum.GEAC_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_OTHER_GOVERNMENT_SERVICES",
                DetailTypeEnum.LRPA_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_LOAN_REPAYMENT",
                DetailTypeEnum.CCPA_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_DEPOSIT_OF_ASSURANCE",
                DetailTypeEnum.GPAC_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_GENERAL_COST",
                DetailTypeEnum.CPAC_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_CHARITABLE_DONATIONS",
                DetailTypeEnum.GPPC_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_BUY_COMMODITY",
                DetailTypeEnum.SPAC_TRANSACTION_CAUSE_TYPE => "DETAIL_TYPE_BUY_SERVICES",
                _ => "",
            };
        }
    }
}