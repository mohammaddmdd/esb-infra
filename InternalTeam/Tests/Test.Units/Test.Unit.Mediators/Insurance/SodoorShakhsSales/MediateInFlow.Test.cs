using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Insurance.SodoorShakhsSales.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Insurance.SodoorShakhsSales.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeData();
        }


        [Theory]
        [MemberData(nameof(PaymentId.InFlowInvalidData), MemberType = typeof(PaymentId))]
        public async Task MediateInFlow_GenerateInvalidDataPaymentId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.MediatorNamespaces.Add("Mediator.Ipg.BillPayment");
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_whenBillPayementResultIsInvalid_UnSuccess(InputTest inputTest)
        {
            BuildBillPaymentInValidData();
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Ipg.BillPayment");
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.NotEqual(1, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToSafeInt());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));

        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_WhenTransactionIdInvalid_ThrowsException(InputTest inputTest)
        {
            try
            {
                BuildBillPaymentValidData();
                DispatcherMessage.MediatorNamespaces.Add("Mediator.Ipg.BillPayment");
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                DispatcherMessage.Client = new ServiceBus.ApiGateway.Core.Business.Models.ClientModel { Id = 1234 };
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.TransactionIdIsNotCorrect.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
               
            }
        }

       
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_whenBillPayementResultIsValid_Success(InputTest inputTest)
        {
            BuildBillPaymentValidData();
            DispatcherMessage.MediatorNamespaces.Add("Mediator.Ipg.BillPayment");
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssersion(inputTest.RequestBody);

            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (PaymentAndIssueThirdPartyInsuranceTransaction)transaction.TransactionObject;
            var billPaymentResult = DispatcherMessage.GetExtraValue<string>($@"RESPONSE-MEDIATOR.IPG.BILLPAYMENT");
            Assert.NotNull(transactionObject);
            Assert.Equal(transactionObject.PaymentId, inputTest.RequestBody.GetJsonStrPropValue("PaymentId"));
            Assert.Equal(transactionObject.SeqNumber, billPaymentResult.GetJsonStrPropValue("SeqNumber"));
            Assert.Equal(transactionObject.TransDate, DateTime.Parse( billPaymentResult.GetJsonStrPropValue("TransDate")));
            Assert.Equal(transactionObject.RefrenceNumber, billPaymentResult.GetJsonStrPropValue("RefrenceNumber"));
            Assert.Equal(transactionObject.DestCommandID, inputTest.RequestBody.GetJsonStrPropValue("DestCommandID").ToSafeInt());
            Assert.Equal(transactionObject.CardNumber, inputTest.RequestBody.GetJsonStrPropValue("CardNumber"));
            Assert.Equal(transactionObject.BillIdentificationArg, inputTest.RequestBody.GetJsonStrPropValue("BillIdentificationArg"));
            Assert.Equal(transactionObject.PaymentIdentificationArg, inputTest.RequestBody.GetJsonStrPropValue("PaymentIdentificationArg"));
            Assert.Equal(transactionObject.Terminal, inputTest.RequestBody.GetJsonStrPropValue("Terminal"));
            Assert.Equal(transactionObject.TransactionId, inputTest.RequestBody.GetJsonStrPropValue("TransactionId"));
            Assert.Equal(transactionObject.Amount, inputTest.RequestBody.GetJsonStrPropValue("Amount").ToSafeDecimal());
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_WhenServiceCallInPureMode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = BuildNotificationData(inputTest.RequestBody.JsonDeserialize<InputRequestTest>()).ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.BodyBytes);
            var inputRequestTest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            CommonAssersion(inputRequestTest.ToJson());

        }


        #region PrivateMethods

        private void InitializeData()
        {
            DispatcherMessage.SetExtraValue("Cookie", RandomGenerator.StringMaker.Get());
        }
        private void BuildBillPaymentValidData()
        {
            var billPaymentResult = new BillPaymentResultTestModel()
            {
                RsCode = 1,
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.LongMaker.Get(),
                RefrenceNumber = RandomGenerator.LongMaker.Get(),
                TransDate = RandomGenerator.StringMaker.GetDateTimeNow()
            };
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IPG.BILLPAYMENT", billPaymentResult.ToJson());
        }

        private void BuildBillPaymentInValidData()
        {
            var billPaymentResult = new BillPaymentResultTestModel()
            {
                RsCode = RandomGenerator.IntegerMaker.Get(2, 4150),
                IsSuccess = false,
                Message = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.LongMaker.Get(),
                RefrenceNumber = RandomGenerator.LongMaker.Get(),
                TransDate = RandomGenerator.StringMaker.Get()
            };
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IPG.BILLPAYMENT", billPaymentResult.ToJson());
        }

        private string BuildNotificationData(InputRequestTest requestModel)
        {
           return new NotificationRequestTestModel
            {
                Id = requestModel.TransactionId,
                Body = requestModel.ToJson(),
                NotifKind =(int) NotificationKind.PaymentAndIssueThirdPartyInsurance,
                RetryCount = 0
            }.ToJson();
        }

        private void CommonAssersion(string inputTest)
        {
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Cookie"));
            Assert.NotEmpty(DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
            var actualPaymentId = DispatcherMessage.EndPointModel.EndPointUri.Split("/").Last();
            Assert.Equal(actualPaymentId, inputTest.GetJsonStrPropValue("PaymentId"));
        }
        #endregion
    }
}
