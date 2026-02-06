using Mediator.In.Core.LoadCategoryTypes.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using static Mediator.In.Core.LoadCategoryTypes.Helper.Validator;

namespace Mediator.In.Core.LoadCategoryTypes.Models
{
    internal class OutputRequestModel
    {
        public static string GenerateXmlRequest(CategoryType categoryType, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            RequestParams requestParams = GetKeyName(categoryType, logger);
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            
            logger.LogInformation($@"CategoryType is ""{ categoryType}""
                                        and Pattern = ""{requestParams.Pattern}"", Name = ""{requestParams.Name}"", Key = ""{requestParams.Key}"", Value = ""{requestParams.Value}""");

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
        <usecase pattern=""pattern/customer/load-{requestParams.Pattern}.txt"" subsystem=""customer"" name=""{requestParams.Name}"" >
            {GenerateParameter(categoryType, requestParams.Key, requestParams.Value)}
        </usecase>
    </usecases>
</list>";
        }

        public static string GenerateParameter(CategoryType categoryType, string key, string value)
        {
            if (categoryType == CategoryType.LOAD_INCAPABLE_PERSON_TYPE || categoryType == CategoryType.LOAD_INCAPABLE_PERSON_REFERENCE || categoryType == CategoryType.CUSTOMER_TYPE_VALUE)
                return $@"<request no=""1""/>";
            return $@"<request no=""1"">
                          <parameter key=""{key}"" value=""{value}"" type=""constant""/>
                      </request>";
        }
    }
}
