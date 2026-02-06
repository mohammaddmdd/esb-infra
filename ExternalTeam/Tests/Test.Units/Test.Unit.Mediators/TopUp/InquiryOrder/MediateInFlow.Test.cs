//using Xunit;
//using System;
//using System.Text;
//using System.Linq;
//using System.Threading.Tasks;
//using Test.Unit.Shared.Models;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Resources;
//using Test.Unit.Shared.Generators;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using Test.Unit.Mediators.TopUp.InquiryOrder.Models;
//using Test.Unit.Mediators.TopUp.InquiryOrder.Shares;
//using Test.Unit.Mediators.TopUp.InquiryOrder.Builders.RequestModelBuilder;
//using Test.Unit.Mediators.TopUp.InquiryOrder.Builders.RequestModelBuilder.Properties;
//using Mediator.Ex.TopUpGeneral.Inquiry.Order.Models;
//using Test.Unit.Shared.Helpers;

//namespace Test.Unit.Mediators.TopUp.InquiryOrder
//{
//    public class MediateInFlow : MediatorInitializer<Mediator.Ex.TopUpGeneral.Inquiry.Order.Mediator>
//    {
//        public MediateInFlow()
//        {
//            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-ValidCompany", $"1,2,3");
//        }

//        [Theory]
//        [MemberData(nameof(EbtekarSaleIdInput.InvalidModels), MemberType = typeof(EbtekarSaleIdInput))]
//        public async Task MediateInFlow_GenerateInvalidSaleId_ThrowsException(InputTest inputTest)

//        {
//            try
//            {
//                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
//                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
//                Assert.False(actual.IsSuccess);
//                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
//                foreach (var path in inputTest.ExtraData)
//                {
//                    if (!string.IsNullOrEmpty(path.ToString()))
//                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
//                }
//            }
//        }

//        [Theory]
//        [MemberData(nameof(CompanyInput.InvalidModels), MemberType = typeof(CompanyInput))]
//        public async Task MediateInFlow_GenerateInvalidCompanyInput_ThrowsException(InputTest inputTest)

//        {
//            try
//            {
//                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
//                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
//                Assert.False(actual.IsSuccess);
//                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
//                foreach (var path in inputTest.ExtraData)
//                {
//                    if (!string.IsNullOrEmpty(path.ToString()))
//                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
//                }
//            }
//        }

//        [Theory]
//        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
//        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
//        {
//            var inputRequest = $@"";
//            if (string.IsNullOrWhiteSpace(inputRequest))
//                inputRequest = inputTest.RequestBody;

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            var inputReq = inputRequest.JsonDeserialize<InputRequestTest>();
//            var expected = EbtekarQueueDataOutputRequestTest.Create(inputReq);
//            var actual = (DispatcherMessage.GetExtraValue<byte[]>($"REQUEST-MEDIATOR.PROXY.QUEUECALLESB")).ConvertToString().JsonDeserialize<EbtekarQueueDataOutputRequest>();
//            Assert.Equal("true", DispatcherMessage.IsPreMediationStep.ToString().ToLower());
//            var compareResult = ObjectComparer.Compare(actual, expected);
//            Assert.Empty(compareResult);
//        }

//        [Theory]
//        [MemberData(nameof(EbtekarOperatorInput.ValidModels), MemberType = typeof(EbtekarOperatorInput))]
//        public async Task MediateInFlow_GenerateNullEbtekarOperatorInput_SuccessInflow(InputTest inputTest)
//        {
//            var inputRequest = $@"";
//            if (string.IsNullOrWhiteSpace(inputRequest))
//                inputRequest = inputTest.RequestBody;

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            var inputReq = inputRequest.JsonDeserialize<InputRequestTest>();
//            var expected = EbtekarQueueDataOutputRequestTest.Create(inputReq);
//            var actual = (DispatcherMessage.GetExtraValue<byte[]>($"REQUEST-MEDIATOR.PROXY.QUEUECALLESB")).ConvertToString().JsonDeserialize<EbtekarQueueDataOutputRequest>();
//            Assert.Equal("true", DispatcherMessage.IsPreMediationStep.ToString().ToLower());
//            var compareResult = ObjectComparer.Compare(actual, expected);
//            Assert.Empty(compareResult);
//        }

//    }
//}
