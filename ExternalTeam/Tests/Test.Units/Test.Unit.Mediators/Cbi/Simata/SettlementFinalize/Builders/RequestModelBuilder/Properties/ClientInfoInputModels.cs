using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Builders.RequestModelBuilder.Properties
{
    internal class ClientInfoInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ClientInfo)}")
                    }),new []{ nameof(InputRequestTest.ClientInfo) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ClientInfo)}", c => null)
                    }),new []{ nameof(InputRequestTest.ClientInfo) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ClientInfo)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.ClientInfo) }),                    
                };

                return theoryData;
            }
        }
    }
}
