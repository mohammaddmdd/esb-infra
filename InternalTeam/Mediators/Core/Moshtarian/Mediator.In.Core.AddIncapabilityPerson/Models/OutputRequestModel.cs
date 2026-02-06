using Mediator.In.Core.AddIncapabilityPerson.Common;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.Core.AddIncapabilityPerson.Models
{
   public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                                  basedir=""/resources/initialization"">
                            <usecase pattern=""pattern/customer/add-incapable-person-to-list-for-service.txt"" subsystem=""customer""
                                     name=""add-incapable-person-to-list-for-service"">
                                <request no=""1"">
                                <parameter type=""constant"" key = ""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
                                <parameter type=""constant"" key = ""courtExporter""  value=""{inputRequest.CourtExporter}""/>
                                <parameter type=""constant"" key = ""description""  value=""{inputRequest.Description}""/>
                                <parameter type=""constant"" key = ""issuanceIncapableDate""  value=""{inputRequest.IssuanceIncapableDate}""/>
                                <parameter type=""constant"" key = ""courtLetterMailNumber""  value=""{inputRequest.CourtLetterMailNumber}""/>
                                <parameter type=""constant"" key = ""courtLetterMailDate""  value=""{inputRequest.CourtLetterMailDate}""/>
                                <parameter type=""constant"" key = ""nationalCode""  value=""{inputRequest.NationalCode}""/>
                                <parameter type=""constant"" key = ""isForeign""  value=""{inputRequest.IsForeign.ToString().ToLower()}""/>
                                <parameter type=""constant"" key = ""firstName""  value=""{inputRequest.FirstName}""/>
                                <parameter type=""constant"" key = ""lastName""  value=""{inputRequest.LastName}""/>
                                <parameter type=""constant"" key = ""fatherName""  value=""{inputRequest.FatherName}""/>
                                <parameter type=""constant"" key = ""birthCertificateNumber""  value=""{inputRequest.BirthCertificateNumber}""/>
                                <parameter type=""constant"" key = ""birthDate""  value=""{inputRequest.BirthDate}""/>
                                <parameter type=""constant"" key = ""referenceReporterType""  value=""{inputRequest.ReferenceReporterType}""/>
                                <parameter type=""constant"" key = ""incapableType""  value=""{inputRequest.IncapableType}""/>
                                <parameter type=""constant"" key = ""entryMails""  value=""{SetCoreEntryMails(inputRequest).ConvertToJson()}""/>
                                </request>
                            </usecase>
                        </usecases>
                        </list>";
        }


        public static List<CoreEntryMails> SetCoreEntryMails(InputRequestModel inputRequestModel)
        {
            var entryMails = inputRequestModel.EntryMails
                .Select(r => new CoreEntryMails { number = r.Number, mailDate = r.MailDate, blackListEntryMailDescription = r.BlackListEntryMailDescription }).ToList();
            return entryMails;

        }

        public class CoreEntryMails
        {
            public string number { get; set; }

            public string mailDate { get; set; }

            public string blackListEntryMailDescription { get; set; }
        }
    }
}