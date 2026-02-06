using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder:BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.UnknownError.ToSafeInt()},FailedModel.ToJson())
                };

                return theoryData;
            }
        }
    }
}
