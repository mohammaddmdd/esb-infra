using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Bi.CardReports.Models.Responses;

namespace Test.Unit.Mediators.Bi.CardReports.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []
                    {
                        RsCodeResource.UnknownError.ToSafeInt()
                    },
                    JsonConvert.SerializeObject(new CardToCardResponse())
                    )
            };

                return theoryData;
            }
        }

    }
}
