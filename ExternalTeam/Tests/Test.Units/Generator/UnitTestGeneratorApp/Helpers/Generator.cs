namespace UnitTestGenerator.Helpers
{
    public static class Generator
    {
        #region Models
        public static string CreateModel(string name, string path, string prop)
        {
            return $@"using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Test.Unit.Mediators.{path}.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Test.Unit.Mediators.{path}.Models
{{
    public class {name}Test
    {{
{prop}
    }}
}}
";
        }
        #endregion

        #region BaseClasses
        public static string CreateBaseRequestModelBuilderMainPart(string name, string path, string condition)
        {
            return $@"using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Test.Unit.Mediators.{path}.Builders.RequestModelBuilder.Properties
{{
    public class {name}Test : BaseRequestModelBuilder
    {{
        public static TheoryData<InputTest> InvalidModel
        {{
            get
            {{
                var theoryData = new TheoryData<InputTest>()
                {{
                    {condition}
                }};

                return theoryData;
            }}
        }}
    }}
}}
";
        }

        public static string CreateBaseRequestModelBuilder(string path, string namespaceTxt)
        {
            return $@"using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.{path}.Models;
using {namespaceTxt}.Models;

namespace Test.Unit.Mediators.{path}.Builders.RequestModelBuilder
{{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequest>
    {{
        public static InputRequest ValidModel {{ get; }}        

        static BaseRequestModelBuilder()
        {{
            ValidModel = BuildValidModel();
        }}

        public static TheoryData<InputTest> SuccessModel
        {{
            get
            {{
                var theoryData = new TheoryData<InputTest>()
                {{
                    InputTest.Set(new [] {{ RsCodeResource.SuccessResult.ToSafeInt() }}, ValidModel.ToJson())
                }};

                return theoryData;
            }}
        }}

        private static InputRequest BuildValidModel()
        {{
            return BuildSuccessInputRequest(null, true);
        }}       
    }}
}}
";
        }

    public static string CreateBaseResponseModelBuilder(string path, string provider)
    {
        return $@"using Test.Unit.Shared.Providers;
using Test.Unit.Mediators.{path}.Models;
using Test.Unit.Shared.Generators;
using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.{path}.Builders.ResponseModelBuilder
{{
    public class BaseResponseModelBuilder : {provider}Provider<ResponseTest>
    {{
        public BaseResponseModelBuilder() : base() {{ }}

        static BaseResponseModelBuilder()
        {{
            BuildNullPerProeprties();
        }}

        public static TheoryData<InputTest> SuccessNullPerPropertyModel
        {{
            get
            {{
                return SuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }}
        }}

        public static TheoryData<InputTest> UnsuccessNullPerPropertyModel
        {{
            get
            {{
                return UnsuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.UnknownError);
            }}
        }}

        public static TheoryData<InputTest> NullPerPropertyModel
        {{
            get
            {{
                return NullPerPropertyResponseModels.SetInputTest();
            }}
        }}
    }}
}}
";
    }
    #endregion

    #region Attributes
    public static string CreateRequired(string name)
    {
        return $@"
                    InputTest.Set(new[] {{ RsCodeResource.WrongInputParameters.ToSafeInt() }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => null)
                    }}),new []{{""{name}""}}),

                    InputTest.Set(new [] {{ RsCodeResource.WrongInputParameters.ToSafeInt() }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"")
                    }}),new []{{""{name}""}}),";
    }

    public static string CreateRequiredParameterIsNotEntered(string name, int code)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => string.Empty)
                    }}),new []{{""{name}""}}),";
    }

    public static string CreateNumericString(string name, int code)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.Get())
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateNumericStringWithLength(string name, int code, int length)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.Get({length}))
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateInvalidLength(string name, int code, int value)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.Get({value}))
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateInvalidLengthNumeric(string name, int code, int value)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.GetNumeric({value}).ToSafeLong())
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateInvalidNumericLength(string name, int code, int value)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.GetNumeric({value}))
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateInvalidPDateTime(string name, int code, string format)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.GetPerisanDateTime(""{format}""))
                    }}),new[] {{""{name}""}}),";
    }

    public static string CreateInvalidRange(string name, int code, long min, long max)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.LongMaker.Get({min}, {max}))
                    }}), new []{{""{name}""}}),";
    }

    public static string CreateInvalidWhitelist(string name, int code, long value)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => {value})
                    }}), new []{{""{name}""}}),";
    }

    public static string CreateInvalidStringWhitelist(string name, int code, int count)
    {
        return $@"
                    InputTest.Set(new [] {{ {code} }},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {{
                         DestructionSetting.Set(""{name}"", c => RandomGenerator.StringMaker.Get({count}))
                    }}), new []{{""{name}""}}),";
    }
    #endregion

    #region Test
    public static string CreateInflowPostTest(string mediatorName, string path, string condition)
    {
        return $@"using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.{path}.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.{path}.Builders.RequestModelBuilder;
using Test.Unit.Mediators.{path}.Builders.RequestModelBuilder.Properties;
using {mediatorName}.Models;

namespace Test.Unit.Mediators.{path}
{{
    public class MediateInFlow : MediatorInitializer<{mediatorName}.Mediator>
    {{       
        {condition}

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {{
            var input = $@"""";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);          
            var actualBodyBytes = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedBodyBytes = OutputRequestTest.Create(inputRequest);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);
        }}

        #region Private Method       

        private async Task CreateUnSuccess(InputTest inputTest)
        {{
            try
            {{
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }}
            catch (Exception ex)
            {{
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                foreach (var path in inputTest.ExtraData)
                {{
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }}
            }}
        }}        

        #endregion
    }}
}}
";

    }

    public static string CreateInflowGetTest(string mediatorName, string path, string condition, string getAssertion)
    {
        return $@"using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.{path}.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.{path}.Builders.RequestModelBuilder;
using Test.Unit.Mediators.{path}.Builders.RequestModelBuilder.Properties;
using {mediatorName}.Models;

namespace Test.Unit.Mediators.{path}
{{
    public class MediateInFlow : MediatorInitializer<{mediatorName}.Mediator>
    {{       
        {condition}

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {{
            var input = $@"""";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(""text/plain"", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointModel.QueryStrings;
{getAssertion}
        }}

        #region Private Method       

        private async Task CreateUnSuccess(InputTest inputTest)
        {{
            try
            {{
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }}
            catch (Exception ex)
            {{
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                foreach (var path in inputTest.ExtraData)
                {{
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }}
            }}
        }}        

        #endregion
    }}
}}
";

    }

    public static string CreateOutflowTest(string mediatorName, string path, string provider)
    {
        return $@"using Test.Unit.Infrastructure;
using Test.Unit.Mediators.{path}.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.{path}.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Test.Unit.Mediators.{path}
{{
    public class MediateOutFlow : MediatorInitializer<{mediatorName}.Mediator>
    {{
        #region PrivateFields

        private readonly BaseResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {{
            _responseModelBuilder = new BaseResponseModelBuilder();
        }}

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {{
            var response = @"""";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.SuccessResponseModel);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(expectedResult.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType.ToLower());
        }}

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithNotExistErrorCode_UnsuccessUnknownErrorResult()
        {{
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.ErrorDescription);
        }}

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {{
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages(""{provider}"", _responseModelBuilder.UnsuccessResponseModel.ErrorCode);
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessResponseModel);

            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }}

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {{
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, inputTest.RequestBody.JsonDeserialize<ResponseTest>());

            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }}

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessNullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessNullPerPropertyResponse_UnsuccessResult(InputTest inputTest)
        {{
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var response = inputTest.RequestBody.JsonDeserialize<ResponseTest>();

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, response.ErrorDescription);
        }}

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.NullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_NullPerPropertyResponse_NotThrowsException(InputTest inputTest)
        {{
            var hasException = false;
            try
            {{
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }}
            catch (Exception)
            {{
                hasException = true;
            }}

            Assert.False(hasException);
        }}
    }}
}}
";
    }
    #endregion
}
}
