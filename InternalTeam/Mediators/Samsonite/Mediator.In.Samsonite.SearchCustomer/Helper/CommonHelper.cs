using Mediator.In.Samsonite.SearchCustomer.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Samsonite.SearchCustomer.Helper
{
    public class CommonHelper
    {
        public static void AddHeader(DispatcherMessage dispatcherMessage, TokenResponseModel token)
        {
            if (!string.IsNullOrEmpty(token?.ResultData.AccessToken))
            {

                if (dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                {
                    dispatcherMessage.RequestHeaders.Remove("Authorization");
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { $@"Bearer {token.ResultData.AccessToken}" });
                }
                else
                {
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { $@"Bearer {token.ResultData.AccessToken}" });
                }
            }
        }

        //public static void ValidateInput(DispatcherMessage dispatcherMessage, InputRequestModel input)
        //{
        //    if (string.IsNullOrEmpty(input.CustomerNumber) && string.IsNullOrEmpty(input.NationalCode))
        //    {
        //        throw new MediatorException("EmptyCustomerNumberAndNationalCode", 1038, new List<ErrorItem> 
        //        {
        //            new ErrorItem() { Code =3064, ParamName  = "CustomerNumber", ParamPath = "CustomerNumber"},
        //            new ErrorItem() {Code =3064, ParamName  = "NationalCode", ParamPath = "NationalCode"},
        //        });
        //    }
        //}
    }
}
