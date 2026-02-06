using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }
        public static ResponseTest InvalidModel { get; }        

        static BaseResponseModelBuilder()
        {
            ValidModel = ValidModelBuilder();
            InvalidModel = InvalidModelBuilder();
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

        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },InvalidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest ValidModelBuilder()
        {
            return new ResponseTest
            {
                IsSuccess = true,
                RsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = RandomGenerator.StringMaker.Get(),
                RefNumber = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.IntegerMaker.Get(),
                TransDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                Amount = RandomGenerator.LongMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(8),                
            };
        }

        private static ResponseTest InvalidModelBuilder()
        {
            return new ResponseTest
            {
                IsSuccess = false,
                RsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = RandomGenerator.StringMaker.Get(),
                RefNumber = RandomGenerator.StringMaker.Get(),
                SeqNumber = RandomGenerator.IntegerMaker.Get(),
                TransDate = RandomGenerator.DateTimeMaker.GetMiladi(),
                Amount = RandomGenerator.LongMaker.Get(),
                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(8),
            };
        }        
    }
}
