using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Calculator.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeIssue.Calculator.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.SetExtraValue("Ex-ChequeIssue-InputOutputMappings", CreateActualMappings());
            DispatcherMessage.ApiOptions.Add("Ex-ChequeIssue-DisplayData", RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add("Ex-ChequeIssue-CallBackUrl", RandomGenerator.StringMaker.Get() + "{0}");
            DispatcherMessage.ApiOptions.Add("Ex-ChequeIssue-ChakadHeaders", "callerBranchUserName");
            DispatcherMessage.ApiOptions.Add("Ex-ChequeIssue-RedisExpireTime", "30");
            DispatcherMessage.SetExtraValue("Ex-ChequeIssue-AccessToken", RandomGenerator.StringMaker.Get());
        }

        [Fact]
        public async Task MediateInFlow_GenerateValidChequeIssueSuccessModel_SuccessInflow()
        {
            var chequeIssue = BaseRequestModelBuilder.ValidChequeIssueModel;
            var queueResult = BaseRequestModelBuilder.ValidInputQueueTestSuccessModel;
            var updatedQueueResult = UpdateQueueResponseNCs(chequeIssue, queueResult);
            DispatcherMessage.BodyBytes = chequeIssue.ToJson().ConvertToBytes();
            DispatcherMessage.SetExtraValue("Ex-ChequeIssue-NCSentToCore", CreateNationalCodesSentToCore(chequeIssue));
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", updatedQueueResult.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var tbs = CreateTBS(chequeIssue);
            var displayData = DispatcherMessage.ApiOptions["Ex-ChequeIssue-DisplayData"];
            var callBackUrlConfig = DispatcherMessage.ApiOptions["Ex-ChequeIssue-CallBackUrl"];
            var callbackUrl = string.Format(callBackUrlConfig, $"ChakadChequeIssue:{ chequeIssue.SayadId }");
            var ExpectedDigitalSignatureOutputRequest = DigitalSignatureOutputRequestTest.Set(chequeIssue, callbackUrl, displayData, tbs);
            var ActualDigitalSignatureOutputRequest = JsonConvert.DeserializeObject<DigitalSignatureOutputRequest>(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST"));

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal($"ChakadChequeIssue:{ chequeIssue.SayadId }", DispatcherMessage.GetExtraValue<string>("SSOSignRedisKey"));
            Assert.Equal(DispatcherMessage.RequestHeaders["accessToken"].First(), DispatcherMessage.GetExtraValue<string>("Ex-ChequeIssue-AccessToken"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var compareResult = ObjectComparer.Compare(ActualDigitalSignatureOutputRequest, ExpectedDigitalSignatureOutputRequest);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateInFlow_GenerateValidChequeIssueUnsuccessModel_FailedInflow()
        {
            var chequeIssue = BaseRequestModelBuilder.ValidChequeIssueModel;
            var queueResult = BaseRequestModelBuilder.ValidInputQueueTestUnsuccessModel;

            DispatcherMessage.BodyBytes = chequeIssue.ToJson().ConvertToBytes();
            DispatcherMessage.SetExtraValue("Ex-ChequeIssue-NCSentToCore", CreateNationalCodesSentToCore(chequeIssue));
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", queueResult.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedCoreResponse = JsonConvert.DeserializeObject<InputSearchCustomerByNumberTest>(queueResult.Body);
            var actualCoreResponse = JsonConvert.DeserializeObject<InputSearchCustomerByNumberTest>(DispatcherMessage.EndPointResponse);
            var compareResult = ObjectComparer.Compare(actualCoreResponse, expectedCoreResponse);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateInFlow_GenerateValidChequeIssueFailedModel_FailedInflow()
        {
            var chequeIssue = BaseRequestModelBuilder.ValidChequeIssueModel;
            var queueResult = BaseRequestModelBuilder.ValidInputQueueTestFailedModel;
            var updatedQueueResult = UpdateQueueResponseNCs(chequeIssue, queueResult);
            try
            {
                DispatcherMessage.BodyBytes = chequeIssue.ToJson().ConvertToBytes();
                DispatcherMessage.SetExtraValue("Ex-ChequeIssue-NCSentToCore", CreateNationalCodesSentToCore(chequeIssue));
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", updatedQueueResult.ToJson());

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardResponseErrorItemWithValue>();
                var mappings = DispatcherMessage.GetExtraValue<Dictionary<string, int>>("Ex-ChequeIssue-InputOutputMappings");
                var ncList = DispatcherMessage.GetExtraValue<List<string>>("Ex-ChequeIssue-NCSentToCore");
                var bodyRequest = JsonConvert.DeserializeObject<InputSearchCustomerByNumberTest>(updatedQueueResult.Body);
                var ExpectedErrorList = GenerateNCErrorList(bodyRequest, mappings, ncList);
                var compareResult = ObjectComparer.CompareList(actual.ErrorList, ExpectedErrorList);
                Assert.Empty(compareResult);
                Assert.Equal(4262, actual.RsCode);
            }
        }

        #region PrivateMethods

        private Dictionary<string, int> CreateActualMappings()
        {
            return new Dictionary<string, int>()
            {
                { "AccountOwnersNationalCode[0]", 0 },
                { "SignersNationalCodelist[0].SignerNationalCode", 1 },
                { "SignersNationalCodelist[0].SignGrantorNationalCode", 2 },
                { "SignerNationalCode", 3 },
                { "SignerOrganizationNationalCode", 4 },
            };
        }

        private List<string> CreateNationalCodesSentToCore(InputRequestTest inputRequest)
        {
            var list = new List<string>()
            {
                inputRequest.AccountOwnersNationalCode[0],
                inputRequest.SignersNationalCodelist[0].SignerNationalCode,
                inputRequest.SignersNationalCodelist[0].SignGrantorNationalCode,
                inputRequest.SignerNationalCode,
                inputRequest.SignerOrganizationNationalCode
            };

            return list;
        }

        private InputQueueTest UpdateQueueResponseNCs(InputRequestTest inputRequest, InputQueueTest inputQueueTest)
        {
            var queueBody = JsonConvert.DeserializeObject<InputSearchCustomerByNumberTest>(inputQueueTest.Body);
            if (queueBody.ResultData[0].ResultData != null)
                queueBody.ResultData[0].ResultData.NationalCode = inputRequest.AccountOwnersNationalCode[0];

            if (queueBody.ResultData[1].ResultData != null)
                queueBody.ResultData[1].ResultData.NationalCode = inputRequest.SignersNationalCodelist[0].SignerNationalCode;

            if (queueBody.ResultData[2].ResultData != null)
                queueBody.ResultData[2].ResultData.NationalCode = inputRequest.SignersNationalCodelist[0].SignGrantorNationalCode;

            if (queueBody.ResultData[3].ResultData != null)
                queueBody.ResultData[3].ResultData.NationalCode = inputRequest.SignerNationalCode;

            if (queueBody.ResultData[4].ResultData != null)
                queueBody.ResultData[4].ResultData.NationalCode = inputRequest.SignerOrganizationNationalCode;

            inputQueueTest.Body = queueBody.ToJson();
            return inputQueueTest;
        }

        private string CreateTBS(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return string.Join("|", inputRequest.SayadId, inputRequest.DueDate, inputRequest.Amount,
                                Convert.ToBase64String(inputRequest.Description.ConvertToBytes()),
                                SortAndConcat(inputRequest.Receivers),
                                !string.IsNullOrWhiteSpace(inputRequest.ToIban) ? inputRequest.ToIban : string.Empty,
                                !string.IsNullOrWhiteSpace(inputRequest.Reason) ? inputRequest.Reason : string.Empty);
        }

        private static string SortAndConcat(List<InputReceiverTest> receivers)
        {
            var sortedReceivers = receivers.Select(s => s).OrderBy(s => s.IdCode.ToSafeLong()).ToList();

            var list = new List<string>();

            foreach (var item in sortedReceivers)
            {
                list.Add(string.Join("_", item.IdCode, item.IdType, item?.ShahabId));
            }

            return string.Join("|", list);
        }

        private List<ErrorItemWithValue> GenerateNCErrorList(InputSearchCustomerByNumberTest bodyRequest, Dictionary<string, int> mappings, List<string> ncList)
        {
            var errorList = new List<ErrorItemWithValue>();

            for (int i = 0; i < bodyRequest.ResultData.Count; i++)
            {
                var result = bodyRequest.ResultData[i];

                if (!result.IsSuccess || result.RsCode != 1 || result.ResultData == null)
                {
                    foreach (var map in mappings)
                    {
                        if (map.Value == i)
                        {
                            errorList.Add(new ErrorItemWithValue()
                            {
                                Code = 1038,
                                Desc = "اطلاعات ورودي اشتباه مي باشد.",
                                ParamName = map.Key,
                                ParamPath = map.Key,
                                Values = new List<object> { ncList[i] }
                            });
                        }
                    }
                }
            }

            return errorList;
        }

        private async Task AssertException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                var errorName = errorPath.Split("].").LastOrDefault();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.Contains(actual.ErrorList, e => e.ParamName.Equals(errorName));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        #endregion
    }
}
