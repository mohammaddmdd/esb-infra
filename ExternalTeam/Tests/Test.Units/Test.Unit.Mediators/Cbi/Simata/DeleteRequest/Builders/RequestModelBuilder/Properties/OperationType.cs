using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Safteh.DeleteRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.RequestModelBuilder.Properties
{
    public class OperationType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = nameof(InputRequest.OperationType);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c=> string.Empty)
                    })),

                    //InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.OperationType)}")
                    //})),

                    //InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //      DestructionSetting.Set($"{nameof(InputRequest.OperationType)}",c=>null)
                    //})),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringInvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting>(){ 
                        DestructionSetting.Set($"{nameof(InputRequest.RequestId)}",c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting>(){ 
                        DestructionSetting.Set($"{nameof(InputRequest.RequestId)}")
                    })),

                    InputTest.Set(new []{ RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting> (){ 
                        DestructionSetting.Set($"{nameof(InputRequest.RequestId)}",c=>null)
                    }))
                };

                return theoryData;
            }
        }
    }
}
