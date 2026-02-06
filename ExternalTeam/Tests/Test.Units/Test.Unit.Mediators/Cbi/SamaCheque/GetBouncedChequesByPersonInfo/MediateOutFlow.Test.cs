//using Xunit;
//using System;
//using System.Linq;
//using Newtonsoft.Json;
//using System.Threading.Tasks;
//using Test.Unit.Shared.Models;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Resources;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Shared;
//using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels;
//using Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.ResponseModelBuilder;

//namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo
//{
//    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Mediator>
//    {
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(string input)
//        {
//            DispatcherMessage.EndPointResponse = input;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);

//            Assert.True(actual.IsSuccess);
//            Assert.Null(actual.ErrorList);
//            Assert.NotNull(actual.ResultData);
//            Assert.NotNull(actual.ResultData.Person);
//            Assert.True(actual.ResultData.Cheques.Any());
//            Assert.NotNull(actual.ResultData.RequestInfo);
//            Assert.NotNull(actual.ResultData.RequestDateTime);
//            Assert.Contains(actual.ResultData.RequestInfo, input);
//            Assert.Contains(actual.ResultData.Person.NationalId, input);
//            Assert.Contains(actual.ResultData.Person.FirstName, input);
//            Assert.Contains(actual.ResultData.Cheques[0].IBAN, input);
//            Assert.Contains($"<a:PersonType>{actual.ResultData.Person.PersonType}</a:PersonType>", input);
//            Assert.Contains($"<a:Amount>{actual.ResultData.Cheques[0].Amount.ToString().Split('.')[0]}</a:Amount>", input);
//            Assert.Contains($"<a:CurrencyRate>{actual.ResultData.Cheques[0].CurrencyRate.ToString().Split('.')[0]}</a:CurrencyRate>", input);
//            Assert.Contains($"<a:BouncedAmount>{actual.ResultData.Cheques[0].BouncedAmount.ToString().Split('.')[0]}</a:BouncedAmount>", input);
//            Assert.Contains($"<a:BankCode>{actual.ResultData.Cheques[0].BankCode}</a:BankCode>", input);
//            Assert.Contains($"<a:ChannelKind>{actual.ResultData.Cheques[0].ChannelKind}</a:ChannelKind>", input);
//            Assert.Contains($"<a:IdCheque>{actual.ResultData.Cheques[0].IdCheque}</a:IdCheque>", input);
//        }
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.SuccessString), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_ValidSuccessString_SuccessResult(string input)
//        {
//            DispatcherMessage.EndPointResponse = input;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);

//            Assert.True(actual.IsSuccess);
//            Assert.Null(actual.ErrorList);
//            Assert.NotNull(actual.ResultData);
//            Assert.NotNull(actual.ResultData.Person);
//            Assert.True(actual.ResultData.Cheques.Any());
//        }


//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_ValidFailedResponse_NullResultData(InputTest inputTest)
//        {
//            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
//            Assert.Contains(actual.RsCode, inputTest.RsCode);
//            Assert.NotNull(actual.ErrorList);
//            Assert.False(actual.IsSuccess);
//        }

//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.FailedString), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_ValidFailedString_NullResultData(string input)
//        {
//            DispatcherMessage.EndPointResponse = input;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

//            Assert.NotNull(actual.ErrorList);
//            Assert.False(actual.IsSuccess);
//        }
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessMultiError), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_ValidUnsuccessMultiError_UnSuccessfulResult(InputTest inputTest)
//        {
//            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
//            Assert.Contains(actual.RsCode, inputTest.RsCode);
//            Assert.False(actual.IsSuccess);
//            Assert.NotNull(actual.ErrorList);

//            Assert.Contains(actual.ErrorList, x => 
//            x.ParamPath.Equals($"{GetBouncedConsts.PersonInfoPropertyName}.{GetBouncedConsts.NationalIdPropertyName}"));
//            Assert.Contains(actual.ErrorList, x => 
//            x.ParamName.Equals(GetBouncedConsts.NationalIdPropertyName));

//            Assert.Contains(actual.ErrorList, x => 
//            x.ParamPath.Equals($"{GetBouncedConsts.PersonInfoPropertyName}.{GetBouncedConsts.PersonTypePropertyName}"));
//            Assert.Contains(actual.ErrorList, x => 
//            x.ParamName.Equals(GetBouncedConsts.PersonTypePropertyName));
//        }
//        [Theory]
//        [MemberData(nameof(BaseResponseModelBuilder.InvalidModel), MemberType = typeof(BaseResponseModelBuilder))]
//        public async Task MediateOutFlow_InvalidResponse_NullResultData(string input)
//        {
//            try
//            {
//                DispatcherMessage.EndPointResponse = input;
//                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
//                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
//                Assert.False(actual.IsSuccess);
//            }

//        }
//    }
//}
