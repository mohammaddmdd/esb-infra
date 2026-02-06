using Mediator.In.Core.AddRealCustomerToBlackList.Common;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddRealCustomerToBlackList.Models
{
    public class OutputRequestModel
    {
        public static List<CoreRestriction> SetCoreRestriction(InputRequestModel inputRequestModel)
        {
            var restrictions = inputRequestModel.Restriction.Select(r => new CoreRestriction { id = r.Id, expiredDate = r.ExpiredDate }).ToList();
            return restrictions;

        }
        public static List<CoreEntryMails> SetCoreEntryMails(InputRequestModel inputRequestModel)
        {
            var entryMails = inputRequestModel.EntryMails
                .Select(r => new CoreEntryMails { number = r.Number, mailDate = r.MailDate, blackListEntryMailDescription = r.BlackListEntryMailDescription }).ToList();
            return entryMails;

        }
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                     basedir=""/resources/initialization"">
                    <usecase pattern=""pattern/customer/add-real-customer-to-black-list.txt"" subsystem=""customer""
                    name=""add-real-customer-to-black-list"">
                     <request no=""1"">
                        <parameter type=""constant"" key=""customerNumber""  value=""{inputRequestModel.CustomerNumber}""/>
                        <parameter type=""constant"" key=""isForeign""  value=""{inputRequestModel.IsForeign.ToString().ToLower()}""/>
                        <parameter type=""constant"" key=""nationalCode""  value=""{inputRequestModel.NationalCode}""/>
                        <parameter type=""constant"" key=""firstName""  value=""{inputRequestModel.FirstName}""/>
                        <parameter type=""constant"" key=""lastName"" value=""{inputRequestModel.LastName}""/>
                        <parameter type=""constant"" key=""fatherName""  value=""{inputRequestModel.FatherName}""/>
                        <parameter type=""constant"" key=""birthCertificateNumber""  value=""{inputRequestModel.BirthCertificateNumber}""/>
                        <parameter type=""constant"" key=""birthDate""  value=""{inputRequestModel.BirthDate}""/>
                        <parameter type=""constant"" key=""expireDate""  value=""{inputRequestModel.ExpireDate}""/>
                        <parameter type=""constant"" key=""reason""  value=""{inputRequestModel.Reason.GetReason()}""/>
                        <parameter type=""constant"" key=""restriction""  value=""{SetCoreRestriction(inputRequestModel).ConvertToJson()}""/>
                        <parameter type=""constant"" key=""referenceReporterTypeId""  value=""{inputRequestModel.ReferenceReporterTypeId}""/>
                        <parameter type=""constant"" key=""birthLocation""  value=""{inputRequestModel.BirthLocation}""/>
                        <parameter type=""constant"" key=""identificationInfoId""  value=""{inputRequestModel.IdentificationInfoId}""/>
                        <parameter type=""constant"" key=""identificationNumber""  value=""{inputRequestModel.IdentificationNumber}""/>
                        <parameter type=""constant"" key=""entryMails""  value=""{SetCoreEntryMails(inputRequestModel).ConvertToJson()}""/>
                        </request>
                    </usecase>
                    </usecases>
                </list>";
        }
    }

    public class CoreRestriction
    {
        public string id { get; set; }

        public string expiredDate { get; set; }
    }

    public class CoreEntryMails
    {
        public string number { get; set; }
        public string mailDate { get; set; }
        public string blackListEntryMailDescription { get; set; }
    }
}
