using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardInformationValidateClient
{
    public class FlowTest : MediatorInitializer<Mediator.GetCardInformation.ValidateClient.Mediator>
    {
        public Mediator.PaymakerWrapper.Mediator Mediator1 =>
           (Mediator.PaymakerWrapper.Mediator)Activator.CreateInstance(typeof(Mediator.PaymakerWrapper.Mediator));
        public Mediator.Cms.GetCardInformation.Mediator Mediator2 =>
          (Mediator.Cms.GetCardInformation.Mediator)Activator.CreateInstance(typeof(Mediator.Cms.GetCardInformation.Mediator));
        public Mediator.ShahkarPlus.Mediator Mediator3 =>
          (Mediator.ShahkarPlus.Mediator)Activator.CreateInstance(typeof(Mediator.ShahkarPlus.Mediator));

        [Fact]
        public async Task Mediator1_WithInvalidBin_UnSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            {
               'ClientMobileNumber': '09128695120',
               'SourceCardNumber': '5054161000007029',
               'Pin2':'54577',
               'Cvv2': '751',
               'ExpireMonth': '11',
               'ExpireYear': '09',
               'ClientUserAgent': '1',
               'ClientDeviceId': '1',
               'ClientPlatform': 'WINDOWS',
               'ClientIP': '1',
               'Language': 'En',
               'MerchantCode': 2222,
               'TerminalCode': 41554,
               'DestinationCardNumber': '5054161036382050',
               'Email': '',
               'Terminal':'InternetBank',
               'AppName': ''
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1214", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator1_WithInvalidData_UnSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"
            {
               'ClientMobileNumber': '09128695120',
               'SourceCardNumber': '5054161000007029',
               'Pin2':'5277',
               'Cvv2': '751',
               'ExpireMonth': '11',
               'ExpireYear': '09',
               'ClientUserAgent': '1',
               'ClientDeviceId': '1',
               'ClientPlatform': 'WINDOWS',
               'ClientIP': '1',
               'Language': 'En',
               'MerchantCode': 2222,
               'TerminalCode': 41554,
               'DestinationCardNumber': '5054161036382050',
               'Email': '',
               'Terminal':'InternetBank',
               'AppName': ''
            }");

            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1214", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_whithoutNationalCode_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@" 
            {
               'ClientMobileNumber': '09128695120',
               'SourceCardNumber': '5022291000007029',
               'Pin2':'54577',
               'Cvv2': '751',
               'ExpireMonth': '11',
               'ExpireYear': '09',
               'ClientUserAgent': '1',
               'ClientDeviceId': '1',
               'ClientPlatform': 'WINDOWS',
               'ClientIP': '1',
               'Language': 'En',
               'MerchantCode': 2222,
               'TerminalCode': 41554,
               'DestinationCardNumber': '5022291036382050',
               'Email': '',
               'Terminal':'InternetBank',
               'AppName': ''
            } ");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                     <rsCode>Success</rsCode>
                                                     <inputData>General</inputData>
                                                     <message>عمليات با موفقيت انجام شد</message>
                                                     <coreRSCode></coreRSCode>
                                                     <customerFullName>وحيده تست يرادسران</customerFullName>
                                                     <cardState>1</cardState>
                                                     <mainAccountNumber>1.9898.13542.20</mainAccountNumber>
                                                     <accountType>0</accountType>
                                                     <nin>0062447254</nin>
                                                     <address>محل سکونت - آذربايجان شرقي - بندر‌عباس2 - ايران - 22 -   پلاک 12 -   طبقه 2 -   واحد 2</address>
                                                     <mobile>09513625410</mobile>
                                                     <cardType>1</cardType>
                                                     <subsidiaryAccountNumbers/>
                                                     <cardOwnerCustomerNumber>13542</cardOwnerCustomerNumber>
                                                     <cardHolderCustomerNumber>13542</cardHolderCustomerNumber>
                                                     <issueDate>1399/10/13</issueDate>
                                                     <expireDate>1404/10/13</expireDate>
                                                     <isSupplementary>false</isSupplementary>
                                                     <branchName>ستاد</branchName>
                                                     <branchCode>1</branchCode>
                                                     <pin2State>1</pin2State>
                                                     <pin2ValidationType>3</pin2ValidationType>
                                                     <cardGroupName>کارتهاي نقدي</cardGroupName>
                                                     <cardServiceProfileDesc></cardServiceProfileDesc>
                                                     <passwordRetriedCount>0</passwordRetriedCount>
                                                     <changeStateCauseDesc>تحويل کارت</changeStateCauseDesc>
                                                     <feeProfileName></feeProfileName>
                                                     <physicalCardState>3</physicalCardState>
                                                     <cardOwnerFullName>وحيده تست يرادسران</cardOwnerFullName>
                                                     </com.fanap.cms.service.valueobjects.CardInfoVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>()
                                            {
                                               {"ClientIP", new string[]{"::1"}}

                                            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@" 
                                                {
                                                        'requestId': '054020200503151346491000',
                                                        'serviceNumber': '09384973474',
                                                        'serviceType': 2,
                                                        'identificationType': 0,
                                                        'identificationNo': '06032953810'
                                                } ");
            DispatcherMessage.EndPointModel.QueryStrings.Clear();

            await Mediator3.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                  'response': 200,
                                                  'requestId': '054020200505104321836680',
                                                  'id': null,
                                                  'result': 'OK.',
                                                  'comment': 'درخواست با موفقیت ثبت شد'
                                                   }";

            await Mediator3.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var response = DispatcherMessage.EndPointResponse.Replace("\r\n", "").Replace("'", "");
            response=System.Text.RegularExpressions.Regex.Replace(response, @"\s+", " ");
            Assert.Contains(" response: 200", response);

        }
        [Fact]
        public async Task Mediator_WithInvalidNationalCode_UnSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@" 
            {
               'NationalCode': '2571714181',
               'ClientMobileNumber': '09128695120',
               'SourceCardNumber': '5022291000007029',
               'Pin2':'54577',
               'Cvv2': '751',
               'ExpireMonth': '11',
               'ExpireYear': '09',
               'ClientUserAgent': '1',
               'ClientDeviceId': '1',
               'ClientPlatform': 'WINDOWS',
               'ClientIP': '1',
               'Language': 'En',
               'MerchantCode': 2222,
               'TerminalCode': 41554,
               'DestinationCardNumber': '5022291036382050',
               'Email': '',
               'Terminal':'InternetBank',
               'AppName': ''
            } ");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator1.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Mediator2.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardInfoVO>
                                                     <rsCode>Success</rsCode>
                                                     <inputData>General</inputData>
                                                     <message>عمليات با موفقيت انجام شد</message>
                                                     <coreRSCode></coreRSCode>
                                                     <customerFullName>وحيده تست يرادسران</customerFullName>
                                                     <cardState>1</cardState>
                                                     <mainAccountNumber>1.9898.13542.20</mainAccountNumber>
                                                     <accountType>0</accountType>
                                                     <nin>0062447254</nin>
                                                     <address>محل سکونت - آذربايجان شرقي - بندر‌عباس2 - ايران - 22 -   پلاک 12 -   طبقه 2 -   واحد 2</address>
                                                     <mobile>09513625410</mobile>
                                                     <cardType>1</cardType>
                                                     <subsidiaryAccountNumbers/>
                                                     <cardOwnerCustomerNumber>13542</cardOwnerCustomerNumber>
                                                     <cardHolderCustomerNumber>13542</cardHolderCustomerNumber>
                                                     <issueDate>1399/10/13</issueDate>
                                                     <expireDate>1404/10/13</expireDate>
                                                     <isSupplementary>false</isSupplementary>
                                                     <branchName>ستاد</branchName>
                                                     <branchCode>1</branchCode>
                                                     <pin2State>1</pin2State>
                                                     <pin2ValidationType>3</pin2ValidationType>
                                                     <cardGroupName>کارتهاي نقدي</cardGroupName>
                                                     <cardServiceProfileDesc></cardServiceProfileDesc>
                                                     <passwordRetriedCount>0</passwordRetriedCount>
                                                     <changeStateCauseDesc>تحويل کارت</changeStateCauseDesc>
                                                     <feeProfileName></feeProfileName>
                                                     <physicalCardState>3</physicalCardState>
                                                     <cardOwnerFullName>وحيده تست يرادسران</cardOwnerFullName>
                                                     </com.fanap.cms.service.valueobjects.CardInfoVO>";
            await Mediator2.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Assert.ThrowsAnyAsync<MediatorException>(async () =>
                         {
                             await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                         });
        }

    }

}

