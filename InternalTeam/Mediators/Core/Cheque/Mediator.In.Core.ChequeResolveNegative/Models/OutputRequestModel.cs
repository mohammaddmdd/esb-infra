using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ChequeResolveNegative.Models
{
    public class OutputRequest
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var letterReceiptDate = inputRequestModel.LetterReceiptDate.Replace("/", "");
            var letterDate = inputRequestModel.LetterDate.Replace("/", "");

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <list version=""2"">
                          <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                              <usecase name=""cheque-resolve-negative-service"">
                                  <parameter key=""sayadSerialNumber"" value=""{inputRequestModel.SayadId}"" type=""constant""/>
                                  <parameter key=""chequeNumber"" value=""{inputRequestModel.ChequeNumber}"" type=""constant""/>
                                  <parameter key=""resolvedNegativeCause"" value=""{inputRequestModel.ResolvedNegativeCause}"" type=""constant""/>
                                  <parameter key=""letterTitle"" value=""{inputRequestModel.LetterTitle}"" type=""constant""/>
                                  <parameter key=""letterReceiptDate"" value=""{letterReceiptDate}"" type=""constant""/>
                                  <parameter key=""letterDate"" value=""{letterDate}"" type=""constant""/>
                                  <parameter key=""letterImage"" value=""{inputRequestModel.LetterImage}=="" type=""constant""/>
                                  <parameter key=""letterNumber"" value=""{inputRequestModel.LetterNumber}"" type=""constant""/>
                                  <parameter key=""letterCause"" value=""{inputRequestModel.LetterCause}"" type=""constant""/>
                                  <parameter key=""letterContext"" value=""{inputRequestModel.LetterContext}"" type=""constant""/>
                              </usecase>
                          </usecases>
                      </list>";
        }
    }
}
