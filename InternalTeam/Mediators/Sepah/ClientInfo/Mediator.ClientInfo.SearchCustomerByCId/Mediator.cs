using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.SearchCustomerByCId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));            

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];


                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""windows-1252""?>
                                                                   <list>
                                                                    <usecases basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"" addressmode=""relative"" ip=""{ip}"" password=""{passWord}"" username=""{userName}"">
                                                                        <usecase  name=""search-real-customer"" subsystem=""customer"" pattern=""search-real-customer.txt"">
                                                                            <request no=""1""/>
                                                                            <request no=""2"">
                                                                            <parameter type=""constant"" value=""{xmlElement.GetXmlPropValue("customerId")}"" key=""customerNo""/>
                                                                        </request>
                                                                        </usecase>
                                                                    </usecases>
                                                                   </list>";                
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            var result = string.Empty;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                message.EnMessage = "UNSUCCESSFUL";
                result = FillFailedTemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel)
                {
                    var castModel = (serializedResult as ResponseModel);
                    result = FillSuccessTemplateResult(castModel);
                }
                else
                {
                    var castModel = (serializedResult as GeneralVO);
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.rsCode);
                    message.EnMessage = "UNSUCCESSFUL";
                    message.FaMessage = castModel.errorMessage;
                    result = FillFailedTemplateResult(message, castModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("customerId")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string FillSuccessTemplateResult(ResponseModel model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                             <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:searchCustomerWithCustomerIdResponse xmlns:ns0=""http://ws/"">
                              <return>
            <CId>{model.SearchCustomerVOs.SearchRealCustomerVO.Cid}</CId>
            <addressList>
               <address>{model.SearchCustomerVOs.SearchRealCustomerVO.Address}</address>
               <addressType>{model.SearchCustomerVOs.SearchRealCustomerVO.AddressType}</addressType>
               <countryCode>0</countryCode>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <eparchyCode>{model.SearchCustomerVOs.SearchRealCustomerVO.EparchyCode.ToSafeInt()}</eparchyCode>
               <postalCode>{model.SearchCustomerVOs.SearchRealCustomerVO.PostCode}</postalCode>
               <provinceCode>{model.SearchCustomerVOs.SearchRealCustomerVO.ProvinceCode}</provinceCode>
               <cityName>{model.SearchCustomerVOs.SearchRealCustomerVO.CityName}</cityName>
            </addressList>
            <approverDate>{model.SearchCustomerVOs.SearchRealCustomerVO.ApproveDate}</approverDate>
            <approverType>{model.SearchCustomerVOs.SearchRealCustomerVO.ApproveType}</approverType>
            <customerType>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerType}</customerType>
            <createBranchCode>{model.SearchCustomerVOs.SearchRealCustomerVO.CreateBranchCode.ToZeroDefault()}</createBranchCode>
            <createDate>{model.SearchCustomerVOs.SearchRealCustomerVO.CreateDate}</createDate>
            <createTime>{model.SearchCustomerVOs.SearchRealCustomerVO.CreateTime}</createTime>
            <emailList>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <email></email>
               <emailType>HOME</emailType>
            </emailList>
               <birthDate>{model.SearchCustomerVOs.SearchRealCustomerVO.BirthDate.Replace($@"/", "").ToSafeString()}</birthDate>
               <birthCityCode>{model.SearchCustomerVOs.SearchRealCustomerVO.BirthCityCode}</birthCityCode>
               <birthCityName>{model.SearchCustomerVOs.SearchRealCustomerVO.BirthCityName}</birthCityName>
               <birthCountryCode>0</birthCountryCode>
               <deathStatus>{model.SearchCustomerVOs.SearchRealCustomerVO.DeathStatus}</deathStatus>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <fatherName>{model.SearchCustomerVOs.SearchRealCustomerVO.FatherName}</fatherName>
               <firstName>{model.SearchCustomerVOs.SearchRealCustomerVO.FirstName}</firstName>
                <fathername>{model.SearchCustomerVOs.SearchRealCustomerVO.FatherName}</fathername>
               <firstname>{model.SearchCustomerVOs.SearchRealCustomerVO.FirstName}</firstname>
               <genderType>{model.SearchCustomerVOs.SearchRealCustomerVO.GenderType}</genderType>
               <identificationNumber>{model.SearchCustomerVOs.SearchRealCustomerVO.IdentificationNumber}</identificationNumber>
               <lastName>{model.SearchCustomerVOs.SearchRealCustomerVO.LastName}</lastName>
               <lastname>{model.SearchCustomerVOs.SearchRealCustomerVO.LastName}</lastname>
               <serialNumber>{model.SearchCustomerVOs.SearchRealCustomerVO.SerialNumber.ToZeroDefault()}</serialNumber>
               <nationalCode>{model.SearchCustomerVOs.SearchRealCustomerVO.NationalCode.ToZeroDefault()}</nationalCode>
               <seriNumber>{model.SearchCustomerVOs.SearchRealCustomerVO.SeriNumber}</seriNumber>
               <nationCodeExpireDate>0</nationCodeExpireDate>
               <passportNumber></passportNumber>
               <jobCode>0</jobCode>
               <jobName></jobName>
               <degreeType>OTHER</degreeType>
               <degreeFieldCode>0</degreeFieldCode>
               <degreeFieldName></degreeFieldName>
               <marriageType>OTHER</marriageType>
               <marriageDate>0</marriageDate>
               <bookNumber>0</bookNumber>
               <bookRow></bookRow>
               <deathDate>0</deathDate>
               <officeCode></officeCode>
            <id>0</id>
            <mailboxList>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <mailboxNumber></mailboxNumber>
               <mailboxNumberType>HOME</mailboxNumberType>
            </mailboxList>
            <customerImage></customerImage>
            <shahab>{model.SearchCustomerVOs.SearchRealCustomerVO.Shahab}</shahab>
            <telephoneList>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <telephoneNumber>0</telephoneNumber>
               <telephoneType>HOME</telephoneType>
            </telephoneList>
            <telephoneList>
               <customerId>{model.SearchCustomerVOs.SearchRealCustomerVO.CustomerId}</customerId>
               <telephoneNumber>{model.SearchCustomerVOs.SearchRealCustomerVO.CellphoneNumber}</telephoneNumber>
               <telephoneType>MOBILE</telephoneType>
            </telephoneList>
            <validateCustomer>{model.SearchCustomerVOs.SearchRealCustomerVO.ValidateCustomer}</validateCustomer>
                              </return>
                          </ns0:searchCustomerWithCustomerIdResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model = null)
        {
            var exceptionTime = Convert.ToInt32(model?.responseDateTime.Substring(model.responseDateTime.LastIndexOf("-") + 1, model.responseDateTime.Length - model.responseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString();
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10)?.Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(exceptionTime == "0" ? DateTime.Now.ToSepahTime() : exceptionTime)}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
    }
}
