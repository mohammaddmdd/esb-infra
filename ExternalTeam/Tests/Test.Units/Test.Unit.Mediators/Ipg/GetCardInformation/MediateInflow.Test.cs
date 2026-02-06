using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Ipg.GetCardInformation.Models;
using Test.Unit.Mediators.Ipg.GetCardInformation.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Ipg.GetCardInformation.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Ipg.GetCardInformation.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Ipg.GetCardInformation.Helpers;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Ipg.GetCardInformation
{
    public class MediateInflow : MediatorInitializer<Mediator.IpgApi.GetCardInformation.Mediator>
    {
        public MediateInflow()
        {
            FillOptionsData();
            AddTransaction(DispatcherMessage, Logger);
        }

        [Theory]
        [MemberData(nameof(ClientMobileNumberInputModels.InvalidModels), MemberType = typeof(ClientMobileNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientMobileNumber_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(SourceCardNumberInputModels.InvalidModels), MemberType = typeof(SourceCardNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidSourceCardNumber_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientIPInputModels.InvalidModels), MemberType = typeof(ClientIPInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientClientIP_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);
        
        [Theory]
        [MemberData(nameof(ClientUserAgentInputModels.ValidModels), MemberType = typeof(ClientUserAgentInputModels))]
        public async Task MediateInFlow_GenerateValidClientUserAgent_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientDeviceIdInputModels.ValidModels), MemberType = typeof(ClientDeviceIdInputModels))]
        public async Task MediateInFlow_GenerateValidClientDeviceId_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientPlatformInputModels.ValidModels), MemberType = typeof(ClientPlatformInputModels))]
        public async Task MediateInFlow_GenerateValidClientPlatform_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(MerchantCodeInputModels.ValidModels), MemberType = typeof(MerchantCodeInputModels))]
        public async Task MediateInFlow_GenerateValidMerchantCode_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(TerminalCodeInputModels.ValidModels), MemberType = typeof(TerminalCodeInputModels))]
        public async Task MediateInFlow_GenerateValidTerminalCode_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(Pin2InputModels.ValidModels), MemberType = typeof(Pin2InputModels))]
        public async Task MediateInFlow_GenerateValidPin2_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(Cvv2InputModels.ValidModels), MemberType = typeof(Cvv2InputModels))]
        public async Task MediateInFlow_GenerateValidCvv2_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ExpireMonthInputModels.ValidModels), MemberType = typeof(ExpireMonthInputModels))]
        public async Task MediateInFlow_GenerateValidExpireMonth_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ExpireYearInputModels.ValidModels), MemberType = typeof(ExpireYearInputModels))]
        public async Task MediateInFlow_GenerateValidExpireYear_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInputModels.ValidModels), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateValidAmount_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(TerminalInputModels.ValidModels), MemberType = typeof(TerminalInputModels))]
        public async Task MediateInFlow_GenerateValidTerminal_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AppNameInputModels.ValidModels), MemberType = typeof(AppNameInputModels))]
        public async Task MediateInFlow_GenerateValidAppName_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientEmailInputModels.ValidModels), MemberType = typeof(ClientEmailInputModels))]
        public async Task MediateInFlow_GenerateValidClientEmail_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(LoadCardInputModels.ValidModels), MemberType = typeof(LoadCardInputModels))]
        public async Task MediateInFlow_GenerateValidLoadCard_Success(InputTest inputTest) => await CreateSuccess(inputTest);


        [Theory]
        [MemberData(nameof(TransactionIdInputModels.ValidModels), MemberType = typeof(TransactionIdInputModels))]
        public async Task MediateInFlow_GenerateValidTransactionId_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {            
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);                    
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.SetExtraValue(IpgApiConst.ShaparakReferenceNumber, RandomGenerator.StringMaker.Get());
            DispatcherMessage.SetExtraValue(IpgApiConst.TerminalType, "1");
            DispatcherMessage.SetExtraValue(IpgApiConst.ShaparakTrackingNumber, RandomGenerator.StringMaker.GetNumeric(15));            
        }

        internal static async void AddTransaction(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var privateKey = CommonTest.GetPrivateKey(IpgApiConst.ESBPrivateKey, logger);
            if (string.IsNullOrEmpty(privateKey))
                throw new MediatorException("PrivateKey Not Valid", (int)RsCodeType.WrongInputParameters);

            var getTran = await dispatcherMessage.GetTransactionId(RandomGenerator.StringMaker.Get(10));
            if (!getTran.IsSuccess)
                throw new MediatorException("Check Input TrxId Or BTM", getTran.RsCode);

            var destinationPAN = RandomGenerator.StringMaker.Get(16);
            var transactionObj = new TransferCardTransaction
            {
                TransactionId = getTran.TransactionId,
                MerchantId = RandomGenerator.StringMaker.GetNumeric(15),
                Amount = RandomGenerator.LongMaker.Get(0, 90000000),
                EncryptDestinationPAN = CommonTest.EncryptData(destinationPAN, privateKey, logger),
                HashDestinationPAN = CommonTest.HashSha256(destinationPAN, logger),
                MaskDestinationPAN = CommonTest.MaskData(destinationPAN),
                TermId = RandomGenerator.StringMaker.GetNumeric(8),
                TerminalType = ModernTerminal.Internet.ToSafeString(),
                ClientIp = "192.168.10.100",
                SpecialNumber = RandomGenerator.StringMaker.GetNumeric(5),
                IsShaparak = true,
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                CardId = RandomGenerator.StringMaker.Get(16)
            };

            var transaction = new Transaction<TransferCardTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.CardInformation);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private async Task CreateUnSuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task CreateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
           
            Assert.Equal(DispatcherMessage.RequestId, DispatcherMessage.RequestHeaders[IpgApiConst.RequestGUID].FirstOrDefault());           
        }

        #endregion   
    }
}
