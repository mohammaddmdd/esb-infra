using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.Core.CreateIranianRealCustomer.Models
{
    internal static class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var jobTypeCodeAndDescriptionJson = new StringBuilder();

            if (inputRequestModel.JobTypeCodeAndDescription.AnyNotNull())
            {
                foreach (var item in inputRequestModel.JobTypeCodeAndDescription)
                {
                    jobTypeCodeAndDescriptionJson.Append($@"{{'code': '{item.Code}','description': '{item.Description}'}},");
                }

                jobTypeCodeAndDescriptionJson
                    .Remove(jobTypeCodeAndDescriptionJson.Length - 1, 1)
                    .Insert(0, "[")
                    .Append("]");
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
        <usecase pattern=""create-iranian-real-customer-for-service.txt"" subsystem=""customer"" name=""create-iranian-real-customer-for-service"">
            <request no=""1"">
                <parameter key=""nationalCode"" value=""{inputRequestModel.NationalCode}"" type=""constant""/>
                <parameter key=""birthDate"" value=""{inputRequestModel.Birthdate}"" type=""constant""/>
                <parameter key=""cellPhoneNumber"" value=""{inputRequestModel.CellPhoneNumber}"" type=""constant""/>
                <parameter key=""postalCode"" value=""{inputRequestModel.PostalCode}"" type=""constant""/>
                <parameter key=""ssoId"" value=""{inputRequestModel.SsoId}"" type=""constant""/>
                <parameter key=""state"" value=""{inputRequestModel.State}"" type=""constant""/>
                <parameter key=""city"" value=""{inputRequestModel.City}"" type=""constant""/>
                <parameter key=""mainStreet"" value=""{inputRequestModel.MainStreet}"" type=""constant""/>
                <parameter key=""plaque"" value=""{inputRequestModel.Plaque}"" type=""constant""/>
                <parameter key=""nationalCodeSerialNumber"" value=""{inputRequestModel.NationalCodeSerialNumber}"" type=""constant""/>
                <parameter key=""identificationDocType"" value=""{inputRequestModel.IdentificationDocType}"" type=""constant""/>
                <parameter key=""identificationDoc"" value=""{inputRequestModel.IdentificationDoc}"" type=""constant""/>
                <parameter key=""birthLocation"" value=""{inputRequestModel.BirthLocation}"" type=""constant""/>
                <parameter key=""registerLocation"" value=""{inputRequestModel.RegisterLocation}"" type=""constant""/>
                <parameter key=""education"" value=""{inputRequestModel.Education}"" type=""constant""/>
                <parameter key=""jobTypeCodeAndDescriptionJson"" value=""{jobTypeCodeAndDescriptionJson}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
