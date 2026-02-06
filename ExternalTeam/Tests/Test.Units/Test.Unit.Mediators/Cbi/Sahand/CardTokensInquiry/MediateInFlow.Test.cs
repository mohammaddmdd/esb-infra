using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Sahand.CardTokensInquiry.Models;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Shared;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Helpers;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Sahand.CardTokensInquiry.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(TraceInputModels.InvalidModels), MemberType = typeof(TraceInputModels))]
        public async Task MediateInFlow_GenerateInValidTrace_ThrowException(InputTest inputTest) => await GenerateInValidTest(inputTest);

        [Theory]
        [MemberData(nameof(IranianPARInputModels.InvalidModels), MemberType = typeof(IranianPARInputModels))]
        public async Task MediateInFlow_GenerateInValidIranianPAR_ThrowException(InputTest inputTest) => await GenerateInValidTest(inputTest);        

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region Private Methods

        public async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(SahandConst.JsonContentType, DispatcherMessage.ContentType);

            Assert.NotEmpty(DispatcherMessage.RequestHeaders[SahandConst.Authorization]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[SahandConst.Host]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[SahandConst.AcceptVersion]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[SahandConst.Accept]);

            Assert.Equal(DispatcherMessage.ApiOptions[SahandConst.HostName], DispatcherMessage.RequestHeaders[SahandConst.Host].FirstOrDefault());
            Assert.Equal("3", DispatcherMessage.RequestHeaders[SahandConst.AcceptVersion].FirstOrDefault());
            Assert.Equal(SahandConst.JsonContentType, DispatcherMessage.RequestHeaders[SahandConst.Accept].FirstOrDefault());

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        public async Task GenerateInValidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                foreach (var path in inputTest.ExtraData)
                {
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }
            }
        }

        private void FillOptionsData()
        {            
            DispatcherMessage.ApiOptions.Add(SahandConst.SharedSecret, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(SahandConst.Username, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(SahandConst.HostName, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(SahandConst.AcquirerPrivateKey, "<RSAKeyValue><Modulus>gmUvmzCkNzmZFOhZV5gkoK3sqbHsG5aEfWVlWjXZgxnYco8tL7+V9Bi/GYMViuT0XPuwQu//DnRdgKDelw0wv4La3usR1kZC0iX1jbgBV0nNFRTa53nUCq0r2tUtRrqgkjQOStyPu0Cjtjdf5Pr+G/GSzzZIW2QRqKRUhnFN9j8=</Modulus> <Exponent>AQAB</Exponent> <P>3TV8JousRwjRgfV+GzAC82M/1d3eEMLmdy9bALOQMvtOu3HbFD1S/oPegK8Ly16QvtZtxl2Mql9JRUSBB93wEQ==</P><Q>ludHScUgY8EaganfGC4fdxn4o2gTjGbgS9oWfVIpqQLrnztxkSfMuBEq+tv6435vvKZ94gTEd3gC0VhheKPRTw==</Q><DP>Keea6DZnYWGDRso5pG7Y8EBp9Fq+WZCCViurYpuhgnbm+E1eQhxH350dhmUip9j3NJ+sVfqczh2U5MFQbCwX8Q==</DP><DQ>da8ss2Vemy0vpMt7xvnBZDsG4zj5ddeNONp+C4IWJ061vtq2+MMXLr2EzVrdUKl8Lp2RMsERDzKyz9yjN1halQ==</DQ><InverseQ>1HfQ8XyVlro7nqfMbUAIAa4O1VmWgzdUprgfIuD2zQNSYGLBXIGWIEEQYPAfYpWuub2uc5+DiTHHZd8C0fZqIA==</InverseQ> <D>f5PyvRsdQG8ZSKyAZUSVaaRhrjJHeUKORIYFYPrY4v1Rmdxd8J65X4cqyhJH7IpQT/1tGkDoQsM1jJlYz193dizEcexrnDPCWR/1Rikv6ZYn9AdA+kC5UhNtMbW1G43kNqGX1YIyLNYpv3VTM2A28EBb8DUwgo8DvPRnXX5GveE=</D></RSAKeyValue>");
        }

        #endregion
    }
}
