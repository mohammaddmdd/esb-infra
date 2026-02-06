using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Ipg.GetRedirectUri.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
               Active=RandomGenerator.BoolMaker.Get(),
               BusinessId= RandomGenerator.StringMaker.Get(),
               Id= RandomGenerator.StringMaker.Get(),
               Offset= RandomGenerator.StringMaker.Get(),
               Size= RandomGenerator.IntegerMaker.Get(1,10).ToString(), 
               Uri= RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
