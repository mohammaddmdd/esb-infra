using Mediator.In.Core.GroupPaymenAccountInfoInquiry.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.RegularExpressions;

namespace Mediator.In.Core.GroupPaymenAccountInfoInquiry.Helper
{
    public class CommonHelper
    {
        public static void CheckDepositIsAccountNumber(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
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
                    }
                }
            }
            if(isAccountNumber)
                throw new MediatorException("Source deposit cannot be the type of account", 5710);              
        }
    }
}
