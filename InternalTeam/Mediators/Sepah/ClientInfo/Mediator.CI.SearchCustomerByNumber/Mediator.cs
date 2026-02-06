using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.CI.SearchCustomerByNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestObject = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
            var xmlElement = string.IsNullOrWhiteSpace(requestObject) ? XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes)) : XElement.Parse(requestObject);
            var customerId = xmlElement.GetXmlPropValue("customerId");

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                  <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                      <usecase pattern=""search-customer-by-number-for-service.txt"" subsystem=""customer"" name=""search-customer-by-number-for-service"">
                          <request no=""1"">
                              <parameter key=""customerNumber"" value=""{customerId}"" type=""constant""/>
                          </request>
                      </usecase>
                  </usecases>
                </list>";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }

        private string DefaultValue(string value, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string resultMessage;
            try
            {
                var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);

                switch (xmlElement.GetXmlPropValue("customerType"))
                {
                    case "RealCustomer":
                        var real = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchRealCustomerResultVO>();
                        if (real.rsCode == "CU_01")
                        {
                            resultMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTIxMC4zNDgAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc5AAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <CId>{real.searchCustomerVOs.cid}</CId>            
                                    <addressList>
                                       <address>{real.searchCustomerVOs.address}</address>
                                       <addressType>{DefaultValue(real.searchCustomerVOs.addressType, "OTHER")}</addressType>
                                       <countryCode>0</countryCode>
                                       <customerId>{real.searchCustomerVOs.customerId}</customerId>
                                       <eparchyCode>{real.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                                       <postalCode>{real.searchCustomerVOs.postCode}</postalCode>
                                       <provinceCode>{real.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                                       <cityName>{real.searchCustomerVOs.cityName}</cityName>
                                    </addressList>
                                    <approverDate>{real.searchCustomerVOs.approveDate}</approverDate>
                                    <approverType>{DefaultValue(real.searchCustomerVOs.approveType, "OTHER")}</approverType>
                                    <createBranchCode>{real.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                                    <createDate>{real.searchCustomerVOs.createDate}</createDate>
                                    <createTime>{real.searchCustomerVOs.createTime}</createTime>
                                    <customerImage></customerImage>
                                    <customerType>{DefaultValue(real.searchCustomerVOs.customerType, "NULL")}</customerType>             
                                    <emailList>
                                       <customerId>{real.searchCustomerVOs.customerId}</customerId>
                                       <email></email>
                                       <emailType>OTHER</emailType>
                                       <id>0</id>
                                    </emailList>                                    
                                    <id>0</id>                                    
                                    <mailboxList>
                                       <customerId>{real.searchCustomerVOs.customerId}</customerId>
                                       <mailboxNumber></mailboxNumber>
                                       <mailboxNumberType>OTHER</mailboxNumberType>
                                       <id>0</id>
                                    </mailboxList>
                                    <realCustomer>
                                       <birthCityCode>{real.searchCustomerVOs.birthCityCode.ToSafeLong()}</birthCityCode>
                                       <birthCityName>{real.searchCustomerVOs.birthCityName}</birthCityName>
                                       <birthCountryCode>0</birthCountryCode>
                                       <birthDate>{real.searchCustomerVOs.birthDate.Replace($@"/", "").ToSafeString()}</birthDate>
                                       <bookNumber>0</bookNumber>
                                       <bookRow></bookRow>
                                       <customerId>{real.searchCustomerVOs.customerId}</customerId>
                                       <deathDate>0</deathDate>
                                       <deathStatus>{DefaultValue(real.searchCustomerVOs.deathStatus, "OTHER")}</deathStatus>
                                       <degreeFieldCode>0</degreeFieldCode>
                                       <degreeFieldName></degreeFieldName>
                                       <degreeType>{DefaultValue(real.searchCustomerVOs.degreeType, "OTHER")}</degreeType>
                                       <fatherName>{real.searchCustomerVOs.fatherName}</fatherName>
                                       <firstName>{real.searchCustomerVOs.firstName}</firstName>       
                                       <fathername>{real.searchCustomerVOs.fatherName}</fathername>
                                       <firstname>{real.searchCustomerVOs.firstName}</firstname>                              
                                       <genderType>{DefaultValue(real.searchCustomerVOs.genderType, "OTHER")}</genderType>
                                       <identificationNumber>{real.searchCustomerVOs.identificationNumber.ToSafeLong()}</identificationNumber>
                                       <jobCode>0</jobCode>
                                       <jobName></jobName>
                                       <lastName>{real.searchCustomerVOs.lastName}</lastName>
                                       <lastname>{real.searchCustomerVOs.lastName}</lastname>
                                       <marriageDate>0</marriageDate>
                                       <marriageType>OTHER</marriageType>
                                       <nationCodeExpireDate>0</nationCodeExpireDate>
                                       <nationalCode>{real.searchCustomerVOs.nationalCode.ToSafeLong()}</nationalCode>
                                       <officeCode></officeCode>
                                        <passportNumber></passportNumber>
                                       <seriNumber>{real.searchCustomerVOs.seriNumber}</seriNumber>
                                       <serialNumber>{real.searchCustomerVOs.serialNumber.ToSafeLong()}</serialNumber>               
                                       <zipCode>{real.searchCustomerVOs.postCode}</zipCode>
                                       <zipCodeDescription></zipCodeDescription>
                                    </realCustomer>
                                    <shahab>{real.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                                    <telephoneList>
                                       <customerId>{real.searchCustomerVOs.customerId}</customerId>
                                       <telephoneNumber>{real.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                                       <telephoneType>OTHER</telephoneType>
                                       <id>0</id>
                                    </telephoneList>
                                    <validateCustomer>{DefaultValue(real.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
                                 </return>
                              </ns0:searchCustomerWithCustomerIdResponse>
                           </S:Body>
                        </S:Envelope>";

                            dispatcherMessage.SetExtraValue("Mediator.CI.SearchRealCustomerResult".ToUpperInvariant(), real.ToJson());
                        }
                        else
                        {
                            resultMessage = GenerateErrorMessage(real.errorMessage);
                        }

                        break;
                    case "LegalCustomer":
                        var legal = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchLegalCustomerResultVO>();
                        if (legal.rsCode == "CU_01")
                        {
                            resultMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                               <S:Header>
                                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTIxMC4zNDgAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc5AAA=</WorkContext>
                               </S:Header>
                               <S:Body>
                                  <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                                     <return>
                                        <CId>{legal.searchCustomerVOs.cid}</CId>            
                                        <addressList>
                                           <address>{legal.searchCustomerVOs.address}</address>
                                           <addressType>{DefaultValue(legal.searchCustomerVOs.addressType, "OTHER")}</addressType>
                                           <countryCode>0</countryCode>
                                           <customerId>{legal.searchCustomerVOs.customerId}</customerId>
                                           <eparchyCode>{legal.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                                           <postalCode>{legal.searchCustomerVOs.postCode}</postalCode>
                                           <provinceCode>{legal.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                                           <cityName>{legal.searchCustomerVOs.cityName}</cityName>
                                        </addressList>
                                        <approverDate>{legal.searchCustomerVOs.approveDate}</approverDate>
                                        <approverType>{DefaultValue(legal.searchCustomerVOs.approveType, "OTHER")}</approverType>
                                        <createBranchCode>{legal.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                                        <createDate>{legal.searchCustomerVOs.createDate}</createDate>
                                        <createTime>{legal.searchCustomerVOs.createTime}</createTime>
                                        <customerImage></customerImage>
                                        <customerType>{DefaultValue(legal.searchCustomerVOs.customerType, "NULL")}</customerType>             
                                        <emailList>
                                           <customerId>{legal.searchCustomerVOs.customerId}</customerId>
                                           <email></email>
                                           <emailType>OTHER</emailType>
                                           <id>0</id>
                                        </emailList>                                        
                                        <id>0</id>
                                        <legalCustomer>
                                            <address>{legal.searchCustomerVOs.address}</address>
                                           <breakupDate>0</breakupDate>
                                           <breakupPaperDate>0</breakupPaperDate>
                                           <breakupPaperNumber></breakupPaperNumber>
                                           <customerId>{legal.searchCustomerVOs.customerId}</customerId>
                                           <followUpNo></followUpNo>
                                           <froumDesc></froumDesc>
                                           <froumDate></froumDate>
                                           <froumNumber></froumNumber>
                                           <fullNamePaperDate>0</fullNamePaperDate>
                                           <fullNamePaperNumber></fullNamePaperNumber>
                                           <id>0</id>
                                           <lastSettleDate>0</lastSettleDate>
                                           <legalPersonTypePaperDate>0</legalPersonTypePaperDate>
                                           <legalPersonTypePaperNum></legalPersonTypePaperNum>
                                           <legalPersonType></legalPersonType>
                                           <nameDescLatin></nameDescLatin>
                                           <nameDescPe>{legal.searchCustomerVOs.nameDescPe}</nameDescPe>
                                           <nationalId>{legal.searchCustomerVOs.nationalId.ToSafeLong()}</nationalId>
                                           <nationalIdPaperDate>0</nationalIdPaperDate>
                                           <nationalIdPaperNumber></nationalIdPaperNumber>
                                           <nationalIdUmlautCode></nationalIdUmlautCode>
                                           <parentRegisterUnit></parentRegisterUnit>
                                           <postCode>{legal.searchCustomerVOs.postCode}</postCode>
                                           <registerDate>{legal.searchCustomerVOs.registerDate.ToSafeInt()}</registerDate>
                                           <registerNumber>{legal.searchCustomerVOs.registerNumber}</registerNumber>
                                           <registerNumberPaperDate>0</registerNumberPaperDate>
                                           <registerNumberPaperNumber></registerNumberPaperNumber>
                                           <registerUnit></registerUnit>
                                           <registerUnitPaperDate>0</registerUnitPaperDate>
                                           <registerUnitPaperNumber></registerUnitPaperNumber>
                                           <residency></residency>
                                           <residencyPaperDate>0</residencyPaperDate>
                                           <residencyPaperNumber></residencyPaperNumber>
                                           <settleAddress></settleAddress>
                                           <settleDate>0</settleDate>
                                           <settlePaperDate>0</settlePaperDate>
                                           <settlePaperNumber></settlePaperNumber>
                                           <settleSignatureTitle></settleSignatureTitle>
                                           <state></state>
                                           <umlautDate>0</umlautDate>
                                           <umlautPaperDate>0</umlautPaperDate>
                                           <umlautPaperNumber></umlautPaperNumber>
                                        </legalCustomer>
                                        <mailboxList>
                                           <customerId>{legal.searchCustomerVOs.customerId}</customerId>
                                           <mailboxNumber></mailboxNumber>
                                           <mailboxNumberType>OTHER</mailboxNumberType>
                                           <id>0</id>
                                        </mailboxList>                                        
                                        <shahab>{legal.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                                        <telephoneList>
                                           <customerId>{legal.searchCustomerVOs.customerId}</customerId>
                                           <telephoneNumber>{legal.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                                           <telephoneType>OTHER</telephoneType>
                                           <id>0</id>
                                        </telephoneList>
                                        <validateCustomer>{DefaultValue(legal.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
                                     </return>
                                  </ns0:searchCustomerWithCustomerIdResponse>
                               </S:Body>
                            </S:Envelope>";

                            dispatcherMessage.SetExtraValue("Mediator.CI.SearchRealCustomerResult".ToUpperInvariant(), legal.ToJson());
                        }
                        else
                        {
                            resultMessage = GenerateErrorMessage(legal.errorMessage);
                        }

                        break;

                    case "ForeignRealCustomer":
                        var foreignReal =
                            await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignRealCustomerResultVO>();
                        if (foreignReal.rsCode == "CU_01")
                        {
                            resultMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                               <S:Header>
                                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTIxMC4zNDgAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc5AAA=</WorkContext>
                               </S:Header>
                               <S:Body>
                                  <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                                     <return>
                                        <CId>{foreignReal.searchCustomerVOs.cid}</CId>            
                                        <addressList>
                                           <address>{foreignReal.searchCustomerVOs.address}</address>
                                           <addressType>{DefaultValue(foreignReal.searchCustomerVOs.addressType, "OTHER")}</addressType>
                                           <countryCode>0</countryCode>
                                           <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                                           <eparchyCode>{foreignReal.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                                           <postalCode>{foreignReal.searchCustomerVOs.postCode}</postalCode>
                                           <provinceCode>{foreignReal.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                                           <cityName>{foreignReal.searchCustomerVOs.cityName}</cityName>
                                        </addressList>
                                        <approverDate>{foreignReal.searchCustomerVOs.approveDate}</approverDate>
                                        <approverType>{DefaultValue(foreignReal.searchCustomerVOs.approveType, "OTHER")}</approverType>
                                        <createBranchCode>{foreignReal.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                                        <createDate>{foreignReal.searchCustomerVOs.createDate}</createDate>
                                        <createTime>{foreignReal.searchCustomerVOs.createTime}</createTime>
                                        <customerImage></customerImage>
                                        <customerType>{DefaultValue(foreignReal.searchCustomerVOs.customerType, "NULL")}</customerType>             
                                        <emailList>
                                           <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                                           <email></email>
                                           <emailType>OTHER</emailType>
                                           <id>0</id>
                                        </emailList>                                                                              
                                        <foreignRealCustomer>
                                           <ancestorName></ancestorName>
                                           <birthcityname></birthcityname>
                                           <birthCountry>{DefaultValue(GetSepahCountry(foreignReal.searchCustomerVOs.birthCountry, logger), "UNKNOWN")}</birthCountry>
                                           <birthDate>{foreignReal.searchCustomerVOs.birthDate}</birthDate>
                                           <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                                           <fatherName>{foreignReal.searchCustomerVOs.fatherName}</fatherName>
                                           <firstName>{foreignReal.searchCustomerVOs.firstName}</firstName>
                                           <fathername>{foreignReal.searchCustomerVOs.fatherName}</fathername>
                                           <firstname>{foreignReal.searchCustomerVOs.firstName}</firstname>
                                           <genderType>{DefaultValue(foreignReal.searchCustomerVOs.genderType, "OTHER")}</genderType>
                                           <identificationDocumentExpirationDate></identificationDocumentExpirationDate>
                                           <identificationDocumentIssueDate></identificationDocumentIssueDate>               
                                           <identificationDocumentNumber></identificationDocumentNumber>
                                           <identificationDocumentType>SAYER</identificationDocumentType>
                                           <lastName>{foreignReal.searchCustomerVOs.lastName}</lastName>
                                           <lastname>{foreignReal.searchCustomerVOs.lastName}</lastname>
                                           <latinFatherName></latinFatherName>
                                           <latinFirstName></latinFirstName>
                                           <latinLastName></latinLastName>
                                           <nationality>{DefaultValue(GetSepahCountry(foreignReal.searchCustomerVOs.nationality, logger), "UNKNOWN")}</nationality>
                                           <universalId></universalId>               
                                           <traceNumber></traceNumber>               
                                        </foreignRealCustomer>
                                        <id>0</id>                                        
                                        <mailboxList>
                                           <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                                           <mailboxNumber></mailboxNumber>
                                           <mailboxNumberType>OTHER</mailboxNumberType>
                                           <id>0</id>
                                        </mailboxList>                                        
                                        <shahab>{foreignReal.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                                        <telephoneList>
                                           <customerId>{foreignReal.searchCustomerVOs.customerId}</customerId>
                                           <telephoneNumber>{foreignReal.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                                           <telephoneType>OTHER</telephoneType>
                                           <id>0</id>
                                        </telephoneList>
                                        <validateCustomer>{DefaultValue(foreignReal.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
                                     </return>
                                  </ns0:searchCustomerWithCustomerIdResponse>
                               </S:Body>
                            </S:Envelope>";

                            dispatcherMessage.SetExtraValue("Mediator.CI.SearchRealCustomerResult".ToUpperInvariant(), foreignReal.ToJson());
                        }
                        else
                        {
                            resultMessage = GenerateErrorMessage(foreignReal.errorMessage);
                        }

                        break;
                    case "ForeignLegalCustomer":
                        var foreignLegal =
                            await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignLegalCustomerResultVO>();
                        if (foreignLegal.rsCode == "CU_01")
                        {
                            resultMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <S:Header>
                                    <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTIxMC4zNDgAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc5AAA=</WorkContext>
                                </S:Header>
                                <S:Body>
                                    <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                                        <return>
                                            <CId>{foreignLegal.searchCustomerVOs.cid}</CId>            
                                            <addressList>
                                           <address>{foreignLegal.searchCustomerVOs.address}</address>
                                           <addressType>{DefaultValue(foreignLegal.searchCustomerVOs.addressType, "OTHER")}</addressType>
                                           <countryCode>0</countryCode>
                                           <customerId>{foreignLegal.searchCustomerVOs.customerId}</customerId>
                                           <eparchyCode>{foreignLegal.searchCustomerVOs.eparchyCode.ToSafeInt()}</eparchyCode>
                                           <postalCode>{foreignLegal.searchCustomerVOs.postCode}</postalCode>
                                           <provinceCode>{foreignLegal.searchCustomerVOs.provinceCode.ToSafeInt()}</provinceCode>
                                           <cityName>{foreignLegal.searchCustomerVOs.cityName}</cityName>
                                        </addressList>
                                        <approverDate>{foreignLegal.searchCustomerVOs.approveDate}</approverDate>
                                        <approverType>{DefaultValue(foreignLegal.searchCustomerVOs.approveType, "OTHER")}</approverType>
                                        <createBranchCode>{foreignLegal.searchCustomerVOs.createBranchCode.ToZeroDefault()}</createBranchCode>
                                        <createDate>{foreignLegal.searchCustomerVOs.createDate}</createDate>
                                        <createTime>{foreignLegal.searchCustomerVOs.createTime}</createTime>
                                        <customerImage></customerImage>
                                        <customerType>{DefaultValue(foreignLegal.searchCustomerVOs.customerType, "NULL")}</customerType>             
                                        <emailList>
                                           <customerId>{foreignLegal.searchCustomerVOs.customerId}</customerId>
                                           <email></email>
                                           <emailType>OTHER</emailType>
                                           <id>0</id>
                                        </emailList>                                        
                                        <foreignLegalCustomer>
                                         <address>{foreignLegal.searchCustomerVOs.address}</address>
                                         <addressZoneCode></addressZoneCode>
                                         <city>{foreignLegal.searchCustomerVOs.cityName}</city>
                                         <companyActivity>OTHER</companyActivity>
                                         <companyType>OTHER</companyType>
                                         <country>{DefaultValue(GetSepahCountry(foreignLegal.searchCustomerVOs.registerCountry, logger), "UNKNOWN")}</country>
                                         <customerId>{foreignLegal.searchCustomerVOs.customerId}</customerId>
                                         <email>{foreignLegal.searchCustomerVOs.email}</email>
                                         <fax></fax>
                                         <ibanNumber>{foreignLegal.searchCustomerVOs.ibanNumber}</ibanNumber>
                                         <latinName></latinName>
                                         <name>{foreignLegal.searchCustomerVOs.name}</name>
                                         <nationality>{DefaultValue(GetSepahCountry(foreignLegal.searchCustomerVOs.nationality, logger), "UNKNOWN")}</nationality>
                                         <oldLatinName></oldLatinName>
                                         <oldName></oldName>
                                         <ownerId>0</ownerId>
                                         <ownershipType>SAYER</ownershipType>
                                         <registerCountry>{DefaultValue(GetSepahCountry(foreignLegal.searchCustomerVOs.registerCountry, logger), "UNKNOWN")}</registerCountry>
                                         <registerDate>{foreignLegal.searchCustomerVOs.registerDate.ToSafeInt()}</registerDate>
                                         <registerNumber>{foreignLegal.searchCustomerVOs.registerNumber}</registerNumber>
                                        <shortName></shortName>
                                        <Telephone>{foreignLegal.searchCustomerVOs.cellphoneNo}</Telephone>
                                        <traceNumber></traceNumber>
                                        <universalId>{foreignLegal.searchCustomerVOs.universalId}</universalId>
                                        </foreignLegalCustomer>                                        
                                        <id>0</id>                                        
                                        <mailboxList>
                                           <customerId>{foreignLegal.searchCustomerVOs.customerId}</customerId>
                                           <mailboxNumber></mailboxNumber>
                                           <mailboxNumberType>OTHER</mailboxNumberType>
                                           <id>0</id>
                                        </mailboxList>                                        
                                        <shahab>{foreignLegal.searchCustomerVOs.shahab.ToZeroDefault()}</shahab>            
                                        <telephoneList>
                                           <customerId>{foreignLegal.searchCustomerVOs.customerId}</customerId>
                                           <telephoneNumber>{foreignLegal.searchCustomerVOs.cellphoneNumber.ToSafeLong()}</telephoneNumber>
                                           <telephoneType>OTHER</telephoneType>
                                           <id>0</id>
                                        </telephoneList>
                                        <validateCustomer>{DefaultValue(foreignLegal.searchCustomerVOs.validateCustomer, "VALID")}</validateCustomer>
                                     </return>
                                  </ns0:searchCustomerWithCustomerIdResponse>
                               </S:Body>
                            </S:Envelope>";

                        }
                        else
                        {
                            resultMessage = GenerateErrorMessage(foreignLegal.errorMessage);
                        }

                        break;
                    default:
                        resultMessage = GenerateErrorMessage("NOT_EXIST_CUSTOMER_INFORMATION");
                        break;
                }
            }
            catch (Exception e)
            {
                logger.MediatorOutFlowCatch(e.Message, e);
                var message = await requestManager.GetResultMessageByRsCode(0);
                resultMessage = GenerateErrorMessage(message.FaMessage);
            }
            dispatcherMessage.EndPointResponse = resultMessage;
            dispatcherMessage.ContentType = "text/xml";
        }

        private string GenerateErrorMessage(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
               <S:Header>
                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
               </S:Header>
               <S:Body>
                  <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                     <return>
                        <errorMessageList>
                           <description>{errorMessage}</description>
                           <errorCode>UNSUCCESSFUL</errorCode>
                        </errorMessageList>
                     </return>
                  </ns0:searchCustomerWithCustomerIdResponse>
               </S:Body>
            </S:Envelope>";
        }

        private static string GetSepahCountry(string input, ILogger logger)
        {
            var getResult = mappings.TryGetValue(input, out var result);
            if (!getResult)
            {
                result = "UNKNOWN";
                logger.LogInformation($"CountryIsNotInList. input: {input}");
            }
            return result;
        }

        private static Dictionary<string, string> mappings = new Dictionary<string, string>
            {
                {"IRN", "IRAN"},
                {"AFG", "AFGHANISTAN"},
                {"ALB", "ALBANIA"},
                {"ASM", "AMERICAN_SAMOA"},
                {"AND", "ANDORRA"},
                {"AGO", "ANGOLA"},
                {"AIA", "ANGUILLA"},
                {"ATG", "ANTIGUA_AND_BARBUDA"},
                {"ARG", "ARGENTINE"},
                {"ARM", "ARMENIA"},
                {"ABW", "ARUBA"},
                {"AUS", "AUSTRALIA"},
                {"AUT", "AUSTRIA"},
                {"AZE", "AZERBAIJAN"},
                {"BHS", "BAHAMAS"},
                {"BHR", "BAHRAIN"},
                {"BGD", "BANGLADESH"},
                {"BRB", "BARBADOS"},
                {"BLR", "BELARUS"},
                {"BEL", "BELGIUM"},
                {"BLZ", "BELIZE"},
                {"BEN", "BENIN"},
                {"BMU", "BERMUDA"},
                {"BTN", "BHUTAN"},
                {"BOL", "BOLIVIA"},
                {"BIH", "BOSNIA_AND_HERZEGOVINA"},
                {"BWA", "BOTSWANA"},
                {"BRA", "BRAZIL"},
                {"VGB", "VIRGIN_ISLANDS"},
                {"BRN", "BRUNEI"},
                {"BGR", "BULGARIA"},
                {"BFA", "BURKINA_FASO"},
                {"BDI", "BURUNDI"},
                {"KHM", "CAMBODIA"},
                {"CMR", "CAMEROON"},
                {"CAN", "CANADA"},
                {"CPV", "CAPE_VERDE"},
                {"CYM", "CAYMAN_ISLANDS"},
                {"CAF", "CENTRAL_AFRICAN"},
                {"TCD", "CHAD"},
                {"CHI", "UNKNOWN"},
                {"CHL", "CHILE"},
                {"CHN", "CHINA"},
                {"HKG", "HONG_KONG"},
                {"MAC", "UNKNOWN"},
                {"COL", "COLOMBIA"},
                {"COM", "COMOROS"},
                {"COG", "CONGO"},
                {"COK", "COOK_ISLANDS"},
                {"CRI", "COSTA_RICA"},
                {"CIV", "UNKNOWN"},
                {"HRV", "CROATIA"},
                {"CUB", "CUBA"},
                {"CYP", "CYPRUS"},
                {"CZE", "CZECH"},
                {"PRK", "UNKNOWN"},
                {"COD", "UNKNOWN"},
                {"DNK", "DENMARK"},
                {"DJI", "DJIBOUTI"},
                {"DMA", "DOMINICA"},
                {"DOM", "DOMINICAN"},
                {"ECU", "ECUADOR"},
                {"EGY", "EGYPT"},
                {"SLV", "SALVADOR"},
                {"GNQ", "EQUATORIAL_GUINEA"},
                {"ERI", "ERITREA"},
                {"EST", "ESTONIA"},
                {"ETH", "ETHIOPIA"},
                {"FRO", "FAEROE_ESLAND"},
                {"FLK", "FALKLAND__ISLANDS_MALVINAS"},
                {"FJI", "FIJI"},
                {"FIN", "FINLAND"},
                {"FRA", "FRANCE"},
                {"GUF", "FRENCH_GUIANA"},
                {"PYF", "POLYNESIA"},
                {"GAB", "GABONESE"},
                {"GMB", "GAMBIA"},
                {"GEO", "GEORGIA"},
                {"DEU", "GERMANY"},
                {"GHA", "GHANA"},
                {"GIB", "GIBRALTAR"},
                {"GRC", "UNKNOWN"},
                {"GRL", "GREENLAND"},
                {"GRD", "GRENADA"},
                {"GLP", "GUADELOUPE"},
                {"GUM", "GUAM"},
                {"GTM", "GUATEMALA"},
                {"GGY", "GUERNSEY"},
                {"GIN", "GUINEA"},
                {"GNB", "GUINEA_BISSAU"},
                {"GUY", "GUYANA"},
                {"HTI", "HAITI"},
                {"VAT", "UNKNOWN"},
                {"HND", "HONDURAS"},
                {"HUN", "HUNGARY"},
                {"ISL", "ICELAND"},
                {"IND", "INDIA"},
                {"IDN", "INDONESIA"},
                {"IRQ", "IRAQ"},
                {"IRL", "IRELAND"},
                {"IMN", "UNKNOWN"},
                {"ISR", "UNKNOWN"},
                {"ITA", "ITALIAN"},
                {"JAM", "JAMAICA"},
                {"JPN", "JAPAN"},
                {"JEY", "JERSEY"},
                {"JOR", "JORDAN"},
                {"KAZ", "KAZAKHSTAN"},
                {"KEN", "KENYA"},
                {"KIR", "KIRIBATI"},
                {"KWT", "KUWAIT"},
                {"KGZ", "KYRGYZ"},
                {"LAO", "UNKNOWN"},
                {"LVA", "LATVIA"},
                {"LBN", "LEBANESE"},
                {"LSO", "LESOTHO"},
                {"LBR", "LIBERIA"},
                {"LBY", "LIBYA"},
                {"LIE", "LIECHTENSTEIN"},
                {"LTU", "LITHUANIA"},
                {"LUX", "LUXEMBOURG"},
                {"MDG", "MADAGASCAR"},
                {"MWI", "MALAWI"},
                {"MYS", "MALAYSIA"},
                {"MDV", "MALDAVA"},
                {"MLI", "MALI"},
                {"MLT", "MALTA"},
                {"MHL", "MARSHALL_ISLANDS"},
                {"MTQ", "MARTINIQUE"},
                {"MRT", "MAURITANIA"},
                {"MUS", "MAURITIUS"},
                {"MYT", "Mayotte"},
                {"MEX", "MEXICAN"},
                {"FSM", "MICRONESIA"},
                {"MCO", "MONACO"},
                {"MNG", "MONGOLIA"},
                {"MNE", "MONTENEGRO"},
                {"MSR", "MONTSERRAT"},
                {"MAR", "MOROCCO"},
                {"MOZ", "MOZAMBIQUE"},
                {"MMR", "MYANMAR"},
                {"NAM", "NAMIBIA"},
                {"NRU", "NAURU"},
                {"NPL", "NEPAL"},
                {"NLD", "NETHERLANDS"},
                {"ANT", "NETHERLANDS_ANTILLES"},
                {"NCL", "NEW_CALEDONIA"},
                {"NZL", "NEW_ZEALAND"},
                {"NIC", "NICARAGUA"},
                {"NER", "NIGER"},
                {"NGA", "NIGERIA"},
                {"NIU", "NIUE"},
                {"NFK", "NORFOLK_ISLAND"},
                {"MNP", "UNKNOWN"},
                {"NOR", "NORWAY"},
                {"PSE", "UNKNOWN"},
                {"OMN", "OMAN"},
                {"PAK", "PAKISTAN"},
                {"PLW", "PALAU"},
                {"PAN", "PANAMA"},
                {"PNG", "PAPUA_NEW_GUINEA"},
                {"PRY", "PARAGUAY"},
                {"PER", "PERU"},
                {"PHL", "PHILIPPINES"},
                {"PCN", "PITCAIRN_ISLANDS"},
                {"POL", "POLAND"},
                {"PRT", "PORTUGUESE"},
                {"PRI", "PUERTO_RICO"},
                {"QAT", "QATAR"},
                {"KOR", "DEMOCRATIC_KOREA"},
                {"MDA", "MOLDOVA"},
                {"REU", "UNKNOWN"},
                {"ROU", "ROMANIA"},
                {"RUS", "RUSSIAN_FEDERATION"},
                {"RWA", "RWANDA"},
                {"SHN", "SAINT_HELENA"},
                {"KNA", "SAINT_KITTS_AND_NEVIS"},
                {"LCA", "SAINT_LUCIA"},
                {"SPM", "SAINT_PIERRE_AND_MIQUELON"},
                {"VCT", "SAINT_VINCENT_AND_THE_GRENADINES"},
                {"WSM", "SAMOA"},
                {"SMR", "SAN_MARINO"},
                {"STP", "SAO_TOME_AND_PRINCIPE"},
                {"SAU", "SAUDI_ARABIA"},
                {"SEN", "SENEGAL"},
                {"SRB", "SERBIA"},
                {"SYC", "SEYCHELLES"},
                {"SLE", "SIERRA_LEONE"},
                {"SGP", "SINGAPORE"},
                {"SVK", "SLOVAK"},
                {"SVN", "SLOVENIA"},
                {"SLB", "SOLOMON_ISLANDS_2"},
                {"SOM", "SOMALIA"},
                {"ZAF", "SOUTH_AFRICA"},
                {"ESP", "SPAIN"},
                {"LKA", "SRI_LANKA"},
                {"SDN", "SUDAN"},
                {"SUR", "SURINAME"},
                {"SJM", "UNKNOWN"},
                {"SWZ", "SWAZILAND"},
                {"SWE", "SWEDEN"},
                {"CHE", "SWISS"},
                {"SYR", "SYRIAN_ARAB"},
                {"TJK", "TAJIKISTAN"},
                {"THA", "THAILAND"},
                {"MKD", "MACEDONIA"},
                {"TLS", "EAST_TIMOR"},
                {"TGO", "TOGOLESE"},
                {"TKL", "TOKELAU"},
                {"TON", "TONGA"},
                {"TTO", "TRINIDAD_AND_TOBAGO"},
                {"TUN", "TUNISIA"},
                {"TUR", "TURKEY"},
                {"TKM", "TURKMENISTAN"},
                {"TCA", "TURKS_AND_CAICOS_ISLANDS"},
                {"TUV", "TUVALU"},
                {"UGA", "UGANDA"},
                {"UKR", "UKRAINE"},
                {"ARE", "UNITED_ARAB_EMIRATES"},
                {"GBR", "ENGLAND"},
                {"TZA", "TANZANIA"},
                {"USA", "AMERICA"},
                {"VIR", "VIRGIN_ISLANDS_USA"},
                {"URY", "URUGUAY"},
                {"UZB", "UZBEKISTAN"},
                {"VUT", "VANUATU"},
                {"VEN", "VENEZUELA"},
                {"VNM", "VIETNAM"},
                {"WLF", "WALLIS_AND_FUTUNA"},
                {"ESH", "WESTERN_SAHARA"},
                {"YEM", "YEMEN"},
                {"ZMB", "ZAMBIA"},
                {"ZWE", "ZIMBABWE"},
                {"OOO", "UNKNOWN"},
                {"TWN", "TAIWAN"},
                {"KR", "KOREA"},
                {"DZA", "ALGERIA"}
            };

    }
}
