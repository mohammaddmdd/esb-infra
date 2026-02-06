
using Mediator.In.Core.TransferPaya.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


namespace Mediator.In.Core.TransferPaya.Start.Helpers
{
    public static class Validation
    {
        public static bool CheckInputIsPod(DispatcherMessage dispatcherMessage,string depositeOrIban)
        { 
            if(!string.IsNullOrEmpty(depositeOrIban) && dispatcherMessage.ApiOptions["BankName"].ToLower() == "pasargad")
            {
                if (depositeOrIban.Contains("."))
                {
                    dispatcherMessage.SetExtraValue("DepositeType", "Deposite");
                    var depositNumber = depositeOrIban.Split('.');
                    return depositNumber?.Length == 2 || (depositNumber?.Length == 4 && depositNumber?.FirstOrDefault() == "777");
                }
                else
                {
                    dispatcherMessage.SetExtraValue("DepositeType", "Iban");
                    return depositeOrIban.ToLower().Replace("ir", "").Substring(2, 8) == dispatcherMessage.ApiOptions["PodIbanPattern"];
                }
            }
            return false;
        }

        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.SourceDepNum) && string.IsNullOrEmpty(inputRequestModel.SenderReturnDepositNumber))
            {
                throw new MediatorException("Invalid Input", 1038, new List<ErrorItem> {
                    new ErrorItem { Code = 1038, ParamName = "SourceDepNum", ParamPath = $"SourceDepNum" },
                    new ErrorItem { Code = 1038, ParamName = "SenderReturnDepositNumber", ParamPath = $"SenderReturnDepositNumber" }
                });
            }

            if (!string.IsNullOrEmpty(inputRequestModel.SourceDepNum)&& inputRequestModel.SourceDepNum.Contains("-"))
            {
                var accountNumberParts = inputRequestModel.SourceDepNum.Split("-");

                foreach (var item in accountNumberParts)
                {
                    if (Regex.IsMatch(item, @"^[a-zA-Z]+$"))
                    {
                        return;
                    }
                }
            }
                if (!string.IsNullOrEmpty(inputRequestModel.SourceDepNum) && !inputRequestModel.SourceDepNum.Contains("."))
            {
                if(inputRequestModel.SourceDepNum.ToLower().Replace("ir", "").Length<24)
                    throw new MediatorException("SourceDepNum", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "SourceDepNum" } });

            }

            if (!string.IsNullOrEmpty(inputRequestModel.DestinationIban) && !inputRequestModel.DestinationIban.Contains("."))
            {
                if (inputRequestModel.DestinationIban.ToLower().Replace("ir", "").Length < 24)
                    throw new MediatorException("DestinationIban", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "DestinationIban" } });

            }
        }

    }
}

