using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using System.Collections.Generic;
using System.Text;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.ResponseModelBuilders
{
    public class BaseResponseModelBuilder
    {

        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Status = RandomGenerator.IntegerMaker.Get(201,201),
                HasError = false,
                TotalCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                ErrorCode= RandomGenerator.StringMaker.Get()
            };
                 
        }

    }
}
