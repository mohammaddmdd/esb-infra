using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;

namespace Mediator.Core.AddDebtCollectionFileAutomatically
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                ValidateRequest(requestItem);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestItem, dispatcherMessage);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        private string GenerateXmlRequest(RequestModel requestItem, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                 <list>
                 <usecases username=""{username}"" password=""{password}"" ip =""{ip}"" currentBranch=""{currentBranch}"" addressmode =""relative"" basedir =""/resources/service_patterns"">
                 <usecase usePattern =""true"" pattern =""/add-debt-collection-file-automatically.txt"" subsystem =""debtcollection"" name ="""">
                 <request no=""1"">
                 <parameter key=""dcFileTypeCode"" value=""{requestItem.DcFileTypeCode}"" type =""constant""/>
                 <parameter key=""legalProcessingBranchCode"" value=""{requestItem.LegalProcessingBranchCode}"" type =""constant""/>
                 <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}"" type =""constant""/>
                 <parameter key=""currencyCode"" value=""{requestItem.CurrencyCode}"" type =""constant"" />
                 <parameter key=""currencyRateTableId"" value=""{requestItem.CurrencyRateTableId}"" type =""constant""/>
                 <parameter key=""currencyRateCode"" value=""{requestItem.CurrencyRateCode}"" type =""constant""/>
                 <parameter key=""currencyRate"" value=""{requestItem.CurrencyRate}"" type =""constant"" />
                 {AddOptionalTags(requestItem)}
                 </request>
                 </usecase>
                 </usecases>
                 </list>";
        }

        private string AddOptionalTags(RequestModel requestItem)
        {
            var sb = new StringBuilder();

            if (requestItem.LoanFile != null && requestItem.LoanFile.Any() && requestItem.LoanFile.Any(x => !string.IsNullOrEmpty(x.LoanFileNumber)))
                sb.Append($@" 
                    <parameter key=""loanFileNumber"" value=""{string.Join("#", requestItem.LoanFile.Select(x => x.LoanFileNumber).ToList())}"" type =""constant""/>");

            if (requestItem.LoanFile != null && requestItem.LoanFile.Any() && requestItem.LoanFile.Any(x => !string.IsNullOrEmpty(x.LoanFileSanctionSerial)))
                sb.Append($@" 
                    <parameter key=""loanFileSanctionSerial"" value=""{string.Join("#", requestItem.LoanFile.Select(x => x.LoanFileSanctionSerial).ToList())}"" type =""constant""/>");

            if (requestItem.GuaranteeFileNumber != null && requestItem.GuaranteeFileNumber.Any() && !requestItem.GuaranteeFileNumber.Any(string.IsNullOrEmpty))
                sb.Append($@"
                   <parameter key=""guaranteeFileNumber"" value=""{string.Join("#", requestItem.GuaranteeFileNumber)}"" type =""constant""/>");

            if (requestItem.CreditCardFileNumber != null && requestItem.CreditCardFileNumber.Any() && !requestItem.CreditCardFileNumber.Any(string.IsNullOrEmpty))
                sb.Append($@" 
                  <parameter key=""creditCardFileNumber"" value=""{string.Join("#", requestItem.CreditCardFileNumber) }"" type =""constant""/>");

            if (requestItem.LetterOfCreditFileNumber != null && requestItem.LetterOfCreditFileNumber.Any() && !requestItem.LetterOfCreditFileNumber.Any(string.IsNullOrEmpty))
                sb.Append($@"
                  <parameter key=""letterOfCreditFileNumber"" value=""{string.Join("#", requestItem.LetterOfCreditFileNumber)}"" type =""constant""/>");

            return sb.ToString();
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializeResult = null;
            await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                 .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DCFileServiceDTO>());
            string endpointResponse;
            try
            {
                if (serializeResult is DCFileServiceDTO dCFileServiceDTO)
                {
                    if (dCFileServiceDTO.RsCode.ToLower() == "dc_00")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        endpointResponse = SetSuccessResult(message, dCFileServiceDTO);
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", dCFileServiceDTO.RsCode);
                        endpointResponse = SetUnsuccessResult(dCFileServiceDTO.ErrorMessage, message.RsCode);
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = SetUnsuccessResult(model.errorMessage, message.RsCode);
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";

        }

        #region Private methods
        private void ValidateRequest(RequestModel requestItem)
        {
            var isForeignCurrency = requestItem.CurrencyCode != "IRR";
            if (isForeignCurrency && requestItem.CurrencyRateTableId == null)
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CurrencyRateTableId" } });

            if (isForeignCurrency && string.IsNullOrEmpty(requestItem.CurrencyRateCode))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CurrencyRateCode" } });

            if (isForeignCurrency && requestItem.CurrencyRate == null)
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CurrencyRate" } });

            if ((requestItem.LoanFile == null || !requestItem.LoanFile.Any() || requestItem.LoanFile.Any(x => string.IsNullOrEmpty(x.LoanFileNumber)) || requestItem.LoanFile.Any(x => string.IsNullOrEmpty(x.LoanFileSanctionSerial))) &&
               (requestItem.GuaranteeFileNumber == null || !requestItem.GuaranteeFileNumber.Any() || requestItem.GuaranteeFileNumber.All(string.IsNullOrEmpty)) &&
               (requestItem.CreditCardFileNumber == null || !requestItem.CreditCardFileNumber.Any() || requestItem.CreditCardFileNumber.All(string.IsNullOrEmpty)) &&
               (requestItem.LetterOfCreditFileNumber == null || !requestItem.LetterOfCreditFileNumber.Any() || requestItem.LetterOfCreditFileNumber.All(string.IsNullOrEmpty)))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem>
                {
                    new ErrorItem { Code = 3067, ParamName = "LoanFile" },
                    new ErrorItem { Code = 3067, ParamName = "GuaranteeFileNumber" },
                    new ErrorItem { Code = 3067, ParamName = "CreditCardFileNumber" },
                    new ErrorItem { Code = 3067, ParamName = "LetterOfCreditFileNumber" }
                });

            if (requestItem.LoanFile != null && requestItem.LoanFile.Any() && requestItem.LoanFile.Any(x => string.IsNullOrEmpty(x.LoanFileNumber)) && requestItem.LoanFile.Any(x => !string.IsNullOrEmpty(x.LoanFileSanctionSerial)))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "LoanFileNumber" } });

            if (requestItem.LoanFile != null && requestItem.LoanFile.Any() && requestItem.LoanFile.Any(x => string.IsNullOrEmpty(x.LoanFileSanctionSerial)) && requestItem.LoanFile.Any(x => !string.IsNullOrEmpty(x.LoanFileNumber)))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "LoanFileSanctionSerial" } });

        }

        private static string SetUnsuccessResult(string errorMessage, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                RsCode = rsCode
            }.ToJson();
        }

        private string SetSuccessResult(Message message, DCFileServiceDTO model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = new { model.DcFileNumber }
            }.ToJson();
        }
        #endregion
    }
}
