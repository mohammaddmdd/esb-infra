using Mediator.In.Core.IssueDocForPasargadToPod.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Order.Helper
{
    public static class ValidationHelper
    {
        public static void HeaderValidation(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                throw new MediatorException("AccessTokenNotSet", 1038, new List<ErrorItem>() { new ErrorItem() {
                    Code = 3064,
                    ParamName = "AccessToken",
                    ParamPath = "Header"
                    } });
            }
        }

        public static void DetailTypeValidation( InputRequestModel inputRequest)
        {
            var isParsed = Enum.TryParse<DetailType>(inputRequest.DetailType, out var _);
            if (!isParsed )
            {
                throw new MediatorException("InvalidDetailType", 1038, new List<ErrorItem>() 
                { 
                    new ErrorItem() { 
                        Code = 1038, 
                        ParamName = "DetailType",
                        ParamPath = "DetailType" 
                    } 
                });

            }

        }

        public static void ProperityValidationBasedOnTransferType(string transferType, InputRequestModel requestModel)
        {
            switch (transferType.ToUpper())
            {
                case ("TRANSFERTOPODFORPOLPAY"):
                    TransferFromPodForPayValidator(requestModel);
                    return;
                default:
                    return;
            }
        }

        private static void TransferFromPodForPayValidator(InputRequestModel inputRequest)
        {
            var errorList =  new List<ErrorItem>();

            if (string.IsNullOrEmpty(inputRequest.DocumentTitle))
            {
                errorList.Add(new ErrorItem()
                {
                    Code = 3064,
                    ParamName = "DocumentTitle",
                    ParamPath = "DocumentTitle"
                });
               
            }
            if (string.IsNullOrEmpty(inputRequest.DetailType))
            {
                errorList.Add(new ErrorItem()
                {
                    Code = 3064,
                    ParamName = "DetailType",
                    ParamPath = "DetailType"
                });

            }
            if (string.IsNullOrEmpty(inputRequest.SrcAccountNumber))
            {
                errorList.Add(new ErrorItem()
                {
                    Code = 3064,
                    ParamName = "SrcAccountNumber",
                    ParamPath = "SrcAccountNumber"
                });
            }
            if (string.IsNullOrEmpty(inputRequest.DesAccountNumber))
            {
                errorList.Add(new ErrorItem()
                { 
                    Code = 3064,
                    ParamName = "DesAccountNumber",
                    ParamPath = "DesAccountNumber"
                });
            }
            if(string.IsNullOrEmpty(inputRequest.WorkingDate))
            {
                errorList.Add(
                    new ErrorItem()
                    {
                        Code = 3064,
                        ParamName = "WorkingDate",
                        ParamPath = "WorkingDate"
                    }
                );
            }
            if (string.IsNullOrEmpty(inputRequest.SourceTransactionTypeCodes))
            {
                errorList.Add(
                    new ErrorItem() {
                        Code = 3064,
                        ParamName = "SourceTransactionTypeCodes",
                        ParamPath = "SourceTransactionTypeCodes"
                    }
                );
            }
            if (string.IsNullOrEmpty(inputRequest.DestTransactionTypeCodes))
            {
                errorList.Add(
                    new ErrorItem() {
                        Code = 3064,
                        ParamName = "DestTransactionTypeCodes",
                        ParamPath = "DestTransactionTypeCodes"
                    }
                );
            }
            if (string.IsNullOrEmpty(inputRequest.TransactionType))
            {
                errorList.Add(
                    new ErrorItem() {
                        Code = 3064,
                        ParamName = "TransactionType",
                        ParamPath = "TransactionType"
                    }
                );
            }

            if (errorList.Any())
            {
                throw new MediatorException("Properity validation failed see the error list.", 1038, errorList);
            }
        }
    }
}
