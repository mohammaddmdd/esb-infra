using Mediator.In.Ach.TransferPaya.FindCustomerNumber.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.RegularExpressions;

namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber.Helper
{
    public class Validation
    {
        public static bool CheckInputIsPod(DispatcherMessage dispatcherMessage, string depositeOrIban, ILogger logger)
        {
            if (!string.IsNullOrEmpty(depositeOrIban) && dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName) && bankName.ToLower() == "pasargad")
            {
                if (depositeOrIban.Contains("."))
                {
                    var depositNumber = depositeOrIban.Split('.');
                    return depositNumber?.Length == 2 || (depositNumber?.Length == 4 && depositNumber?.FirstOrDefault() == "777");
                }
                else if (depositeOrIban.ToLower().Replace("ir", "").Substring(2, 8) == dispatcherMessage.ApiOptions["PodIbanPattern"])
                {
                    return true;
                }
                //logger.LogInformation("SourceDepNum is Account");
                return false;
            }
            return false;
        }

        public static void ValidateInput(NewPayaInputRequestModel inputRequest)
        {
            List<ErrorItem> errors = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequest.RecieverFullName))
                errors.Add(new ErrorItem() { Code = 3064, ParamName = "RecieverFullName", ParamPath = "RecieverFullName" });

            if (string.IsNullOrEmpty(inputRequest.NationalCode))
                errors.Add(new ErrorItem() { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });

            if (string.IsNullOrEmpty(inputRequest.Address))
                errors.Add(new ErrorItem() { Code = 3064, ParamName = "Address", ParamPath = "Address" });

            if (string.IsNullOrEmpty(inputRequest.ShahabCode))
                errors.Add(new ErrorItem() { Code = 3064, ParamName = "ShahabCode", ParamPath = "ShahabCode" });

            if (string.IsNullOrEmpty(inputRequest.PostalCode))
                errors.Add(new ErrorItem() { Code = 3064, ParamName = "PostalCode", ParamPath = "PostalCode" });


            if (errors.Any())
            {
                throw new MediatorException("Invalid Input", 1038, errors);
            }
        }

        public static bool CheckDepositIsAccountNumber(DispatcherMessage dispatcherMessage, NewPayaInputRequestModel inputRequest)
        {
            bool isAccountNumber = false;

            if (!string.IsNullOrEmpty(inputRequest.SourceDepNum) && inputRequest.SourceDepNum.Contains("-"))
            {
                var accountNumberParts = inputRequest.SourceDepNum.Split("-");

                foreach (var item in accountNumberParts)
                {
                    if (Regex.IsMatch(item, @"^[a-zA-Z]+$"))
                    {
                        isAccountNumber = true;
                        dispatcherMessage.SetExtraValue("DocumentType", "ACCOUNT");
                    }
                }
            }
            if (!string.IsNullOrEmpty(inputRequest.SenderReturnDepositNumber) && inputRequest.SenderReturnDepositNumber.Contains("-"))
            {
                var accountNumberParts = inputRequest.SenderReturnDepositNumber.Split("-");

                foreach (var item in accountNumberParts)
                {
                    if (Regex.IsMatch(item, @"^[a-zA-Z]+$"))
                        isAccountNumber = true;
                }
            }
            if (!string.IsNullOrEmpty(inputRequest.CommissionDepositNumber) && inputRequest.CommissionDepositNumber.Contains("-"))
            {
                var accountNumberParts = inputRequest.CommissionDepositNumber.Split("-");

                foreach (var item in accountNumberParts)
                {
                    if (Regex.IsMatch(item, @"^[a-zA-Z]+$"))
                        isAccountNumber = true;
                }
            }
            return isAccountNumber;

        }

    }
}
