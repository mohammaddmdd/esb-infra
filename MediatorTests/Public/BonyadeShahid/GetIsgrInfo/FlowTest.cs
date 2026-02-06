//using System;
//using System.Collections.Generic;
//using System.Text;
//using UnitTest.Infrastructure;
//using Mediator.Core.GetBailInfo;
//using System.Threading.Tasks;
//using Xunit;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;

//namespace MediatorTests.Public.BonyadeShahid.GetIsgrInfo
//{
//    public class FlowTest : MediatorInitializer<global::Mediator.BonyadeShahid.GetIsgrInfo.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_SuccessfulResponse()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalCode': '5718817571'}");

//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = GetResultSuccessfulResponse();
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
//        }

//        [Fact]
//        public async Task Mediator_InvalidInput ()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalCode': '57188175711'}");

//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            });

//        }

//        [Fact]
//        public async Task Mediator_InvalidNationaCode()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalCode': '5718817571'}");

//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = GetResult1();
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1676", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_InvalidPerson()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'NationalCode': '5718817571'}");

//            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.EndPointResponse = GetResult3();
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("RsCode :1985", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        private string GetResultSuccessfulResponse()
//        {
//            string result = string.Empty;
//            result = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
//                    <s:Body>
//                        <GetIsgrInfoResponse xmlns=""http://tempuri.org/"">
//                            <GetIsgrInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
//                                <ErrorCode i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data""/>
//                                <IsError xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data"">false</IsError>
//                                <Message i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data""/>
//                                <a:ApplicantId>3099076</a:ApplicantId>
//                                <a:CaptivityDurationDays>0</a:CaptivityDurationDays>
//                                <a:FirstName>اکبر</a:FirstName>
//                                <a:IsAsr>false</a:IsAsr>
//                                <a:IsAsrChild>false</a:IsAsrChild>
//                                <a:IsAsrParent>false</a:IsAsrParent>
//                                <a:IsAsrSibling>false</a:IsAsrSibling>
//                                <a:IsAsrSpouse>false</a:IsAsrSpouse>
//                                <a:IsAzd>false</a:IsAzd>
//                                <a:IsAzdChild>false</a:IsAzdChild>
//                                <a:IsAzdSpouse>false</a:IsAzdSpouse>
//                                <a:IsJbz>true</a:IsJbz>
//                                <a:IsJbzChild>false</a:IsJbzChild>
//                                <a:IsJbzSpouse>false</a:IsJbzSpouse>
//                                <a:IsMfq>false</a:IsMfq>
//                                <a:IsMfqChild>false</a:IsMfqChild>
//                                <a:IsMfqParent>false</a:IsMfqParent>
//                                <a:IsMfqSibling>false</a:IsMfqSibling>
//                                <a:IsMfqSpouse>false</a:IsMfqSpouse>
//                                <a:IsShd>false</a:IsShd>
//                                <a:IsShdChild>false</a:IsShdChild>
//                                <a:IsShdParent>false</a:IsShdParent>
//                                <a:IsShdRelated>false</a:IsShdRelated>
//                                <a:IsShdSibling>false</a:IsShdSibling>
//                                <a:IsShdSpouse>false</a:IsShdSpouse>
//                                <a:JbzPercent>50</a:JbzPercent>
//                                <a:LastName>کمیجانی بزچلوئی</a:LastName>
//                                <a:ParentCaptivityDurationDays>0</a:ParentCaptivityDurationDays>
//                                <a:ParentJbzPercent>0</a:ParentJbzPercent>
//                                <a:SpouseCaptivityDurationDays>0</a:SpouseCaptivityDurationDays>
//                                <a:SpouseJbzPercent>0</a:SpouseJbzPercent>
//                            </GetIsgrInfoResult>
//                        </GetIsgrInfoResponse>
//                    </s:Body>
//                </s:Envelope>";
//            return result;
//        }

//        private string GetResult3()
//        {
//            string result = string.Empty;
//            result = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
//                <s:Body>
//                    <GetIsgrInfoResponse xmlns=""http://tempuri.org/"">
//                        <GetIsgrInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
//                            <ErrorCode xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data"">3</ErrorCode>
//                            <IsError xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data"">true</IsError>
//                            <Message i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data""/>
//                            <a:ApplicantId>0</a:ApplicantId>
//                            <a:CaptivityDurationDays>0</a:CaptivityDurationDays>
//                            <a:FirstName i:nil=""true""/>
//                            <a:IsAsr>false</a:IsAsr>
//                            <a:IsAsrChild>false</a:IsAsrChild>
//                            <a:IsAsrParent>false</a:IsAsrParent>
//                            <a:IsAsrSibling>false</a:IsAsrSibling>
//                            <a:IsAsrSpouse>false</a:IsAsrSpouse>
//                            <a:IsAzd>false</a:IsAzd>
//                            <a:IsAzdChild>false</a:IsAzdChild>
//                            <a:IsAzdSpouse>false</a:IsAzdSpouse>
//                            <a:IsJbz>false</a:IsJbz>
//                            <a:IsJbzChild>false</a:IsJbzChild>
//                            <a:IsJbzSpouse>false</a:IsJbzSpouse>
//                            <a:IsMfq>false</a:IsMfq>
//                            <a:IsMfqChild>false</a:IsMfqChild>
//                            <a:IsMfqParent>false</a:IsMfqParent>
//                            <a:IsMfqSibling>false</a:IsMfqSibling>
//                            <a:IsMfqSpouse>false</a:IsMfqSpouse>
//                            <a:IsShd>false</a:IsShd>
//                            <a:IsShdChild>false</a:IsShdChild>
//                            <a:IsShdParent>false</a:IsShdParent>
//                            <a:IsShdRelated>false</a:IsShdRelated>
//                            <a:IsShdSibling>false</a:IsShdSibling>
//                            <a:IsShdSpouse>false</a:IsShdSpouse>
//                            <a:JbzPercent>0</a:JbzPercent>
//                            <a:LastName i:nil=""true""/>
//                            <a:ParentCaptivityDurationDays>0</a:ParentCaptivityDurationDays>
//                            <a:ParentJbzPercent>0</a:ParentJbzPercent>
//                            <a:SpouseCaptivityDurationDays>0</a:SpouseCaptivityDurationDays>
//                            <a:SpouseJbzPercent>0</a:SpouseJbzPercent>
//                        </GetIsgrInfoResult>
//                    </GetIsgrInfoResponse>
//                </s:Body>
//            </s:Envelope>";
//            return result;
//        }

//        private string GetResult1()
//        {
//            string result = string.Empty;
//            result = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
//                        <s:Body>
//                            <GetIsgrInfoResponse xmlns=""http://tempuri.org/"">
//                                <GetIsgrInfoResult xmlns:a=""http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
//                                    <ErrorCode xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data"">1</ErrorCode>
//                                    <IsError xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data"">true</IsError>
//                                    <Message i:nil=""true"" xmlns=""http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data""/>
//                                    <a:ApplicantId>0</a:ApplicantId>
//                                    <a:CaptivityDurationDays>0</a:CaptivityDurationDays>
//                                    <a:FirstName i:nil=""true""/>
//                                    <a:IsAsr>false</a:IsAsr>
//                                    <a:IsAsrChild>false</a:IsAsrChild>
//                                    <a:IsAsrParent>false</a:IsAsrParent>
//                                    <a:IsAsrSibling>false</a:IsAsrSibling>
//                                    <a:IsAsrSpouse>false</a:IsAsrSpouse>
//                                    <a:IsAzd>false</a:IsAzd>
//                                    <a:IsAzdChild>false</a:IsAzdChild>
//                                    <a:IsAzdSpouse>false</a:IsAzdSpouse>
//                                    <a:IsJbz>false</a:IsJbz>
//                                    <a:IsJbzChild>false</a:IsJbzChild>
//                                    <a:IsJbzSpouse>false</a:IsJbzSpouse>
//                                    <a:IsMfq>false</a:IsMfq>
//                                    <a:IsMfqChild>false</a:IsMfqChild>
//                                    <a:IsMfqParent>false</a:IsMfqParent>
//                                    <a:IsMfqSibling>false</a:IsMfqSibling>
//                                    <a:IsMfqSpouse>false</a:IsMfqSpouse>
//                                    <a:IsShd>false</a:IsShd>
//                                    <a:IsShdChild>false</a:IsShdChild>
//                                    <a:IsShdParent>false</a:IsShdParent>
//                                    <a:IsShdRelated>false</a:IsShdRelated>
//                                    <a:IsShdSibling>false</a:IsShdSibling>
//                                    <a:IsShdSpouse>false</a:IsShdSpouse>
//                                    <a:JbzPercent>0</a:JbzPercent>
//                                    <a:LastName i:nil=""true""/>
//                                    <a:ParentCaptivityDurationDays>0</a:ParentCaptivityDurationDays>
//                                    <a:ParentJbzPercent>0</a:ParentJbzPercent>
//                                    <a:SpouseCaptivityDurationDays>0</a:SpouseCaptivityDurationDays>
//                                    <a:SpouseJbzPercent>0</a:SpouseJbzPercent>
//                                </GetIsgrInfoResult>
//                            </GetIsgrInfoResponse>
//                        </s:Body>
//                    </s:Envelope>";
//            return result;
//        }


//    }
//}
