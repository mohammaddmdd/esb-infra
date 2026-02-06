using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchLoanIB1.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowValidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateValidCustomerNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "CustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "CustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(BranchGroupCode.InFlowInvalidData), MemberType = typeof(BranchGroupCode))]
        public async Task MediateInFlow_GenerateInvalidBranchGroupCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(FileNumber.InFlowValidData), MemberType = typeof(FileNumber))]
        public async Task MediateInFlow_GenerateValidFileNumber_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "FileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "FileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(FirstIndex.InFlowValidData), MemberType = typeof(FirstIndex))]
        public async Task MediateInFlow_GenerateValidFirstIndex_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FirstIndex"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "FirstIndex").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "FirstIndex").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(FirstIndex.InFlowInvalidData), MemberType = typeof(FirstIndex))]
        public async Task MediateInFlow_GenerateInvalidFirstIndex_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(LoanTypeCode.InFlowValidData), MemberType = typeof(LoanTypeCode))]
        public async Task MediateInFlow_GenerateValidLoanTypeCode_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LoanTypeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "LoanTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "LoanTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(MaxCount.InFlowValidData), MemberType = typeof(MaxCount))]
        public async Task MediateInFlow_GenerateValidMaxCount_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MaxCount"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "MaxCount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "MaxCount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(MaxCount.InFlowInvalidData), MemberType = typeof(MaxCount))]
        public async Task MediateInFlow_GenerateInvalidMaxCount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(StatusId.InFlowValidData), MemberType = typeof(StatusId))]
        public async Task MediateInFlow_GenerateValidStatusId_Success(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = CommonAssertion();
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("StatusId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "StatusId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
                Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "StatusId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            }
        }

        [Theory]
        [MemberData(nameof(StatusId.InFlowInvalidData), MemberType = typeof(StatusId))]
        public async Task MediateInFlow_GenerateInvalidStatusId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = CommonAssertion();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "customerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FirstIndex"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "firstIndex").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MaxCount"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "maxCount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LoanTypeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "loanTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("StatusId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "statusId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BranchGroupCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "branchGroupCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.Username,RandomGenerator.StringMaker.Get()},
                { Consts.Password,RandomGenerator.StringMaker.Get()},
                { Consts.Ip,RandomGenerator.StringMaker.Get()},
                { Consts.CurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }

        private XElement CommonAssertion()
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.InputContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.Ip], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.Username], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.Password], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            return actual;
        }
        #endregion
    }
}