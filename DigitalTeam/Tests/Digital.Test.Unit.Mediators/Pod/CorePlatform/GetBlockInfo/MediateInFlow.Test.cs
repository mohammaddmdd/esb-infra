using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetBlockInfo.Shared;
using Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.RequestModelBuilders.ExceptionsProperties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.GetBlockInfo.Mediator>
    {
        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get(1);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.ValidModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["size"], BaseRequestModelBuilder.ValidModel.Size);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["offset"], BaseRequestModelBuilder.ValidModel.Offset);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockerId"], BaseRequestModelBuilder.ValidModel.BlockerId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockInfoId"], BaseRequestModelBuilder.ValidModel.BlockId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockInfoLetterCause"], BaseRequestModelBuilder.ValidModel.BlockLetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockInfoLetterNumber"], BaseRequestModelBuilder.ValidModel.BlockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["currency"], BaseRequestModelBuilder.ValidModel.Currency);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["fromAmount"], BaseRequestModelBuilder.ValidModel.FromAmount);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["fromDate"], BaseRequestModelBuilder.ValidModel.FromDate.ConvertPersianDateTimeFormat(ConstVariables.ResultDateTimeFormat));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["status"], BaseRequestModelBuilder.ValidModel.Status);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["toAmount"], BaseRequestModelBuilder.ValidModel.ToAmount);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["toDate"], BaseRequestModelBuilder.ValidModel.ToDate.ConvertPersianDateTimeFormat(ConstVariables.ResultDateTimeFormat));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["uniqueId"], BaseRequestModelBuilder.ValidModel.TransactionId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["type"], BaseRequestModelBuilder.ValidModel.Type);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["unblockerId"], BaseRequestModelBuilder.ValidModel.UnblockerId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["unblockInfoLetterCause"], BaseRequestModelBuilder.ValidModel.UnblockLetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["unblockInfoLetterNumber"], BaseRequestModelBuilder.ValidModel.UnblockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["userId"], BaseRequestModelBuilder.ValidModel.UserId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["wallet"], DispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue]);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(IBAN.InvalidModel), MemberType = typeof(IBAN))]
        public async Task MediateInFlow_GenerateIban_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Regex regex = new Regex("[i-i r-r I-I R-R]");

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], regex.Replace(actual.Iban, ""));
        }

        [Theory]
        [MemberData(nameof(FromDate.OutputFromDateDefaultModel), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateFromDate_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["fromDate"], actual.FromDate.ConvertPersianDateTimeFormat(ConstVariables.ResultDateTimeFormat));
        }

        [Theory]
        [MemberData(nameof(ToDate.OutputToDateDefaultModel), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateToDate_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["toDate"], actual.ToDate.ConvertPersianDateTimeFormat(ConstVariables.ResultDateTimeFormat));
        }

        [Theory]
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalidSize_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Offset.InvalidModel), MemberType = typeof(Offset))]
        public async Task MediateInFlow_GenerateInvalidOffset_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(FromDate.InvalidModel), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvaliFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ToDate.InvalidModel), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
    }
}
