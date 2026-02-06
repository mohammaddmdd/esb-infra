//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Generators;
//using Test.Unit.Shared.Models;
//using Test.Unit.Shared.Resources;
//using Xunit;
//using Mediator.IpgApi.TransferCardToCard;

//namespace Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.ResponseModelBuilder
//{
//    public abstract class BaseResponseModelBuilder
//    {
//        public static IPGResponse ValidModel { get; }
//        public static IPGResponse ValidFailedModel { get; }
//        static BaseResponseModelBuilder()
//        {
//            ValidModel = BuildSuccessModel();
//            ValidFailedModel = BuildFailedModel();
//        }
//        public static TheoryData<InputTest> SuccessModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
//                };
//                return theoryData;
//            }
//        }
//        public static TheoryData<InputTest> FailedModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },ValidFailedModel.ToJson())
//                };

//                return theoryData;
//            }
//        }
//        private static IPGResponse BuildSuccessModel()
//        {
//            return new IPGResponse()
//            {
//                IsSuccess = RandomGenerator.BoolMaker.Get(),
//                RsCode = RandomGenerator.IntegerMaker.Get(),
//                Message = RandomGenerator.StringMaker.Get(),                
//                RefNumber = RandomGenerator.IntegerMaker.Get(),
//                SeqNumber = RandomGenerator.IntegerMaker.Get(),
//                TransDate = RandomGenerator.StringMaker.GetNumeric(14),
//                Amount = RandomGenerator.StringMaker.GetNumeric(5),
//                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(5)
//            };
//        }
//        private static IPGResponse BuildFailedModel()
//        {
//            return new IPGResponse()
//            {
//                IsSuccess = RandomGenerator.BoolMaker.Get(),
//                RsCode = RandomGenerator.IntegerMaker.Get(),
//                Message = RandomGenerator.StringMaker.Get(),
//                RefNumber = RandomGenerator.IntegerMaker.Get(),
//                SeqNumber = RandomGenerator.IntegerMaker.Get(),
//                TransDate = RandomGenerator.StringMaker.GetNumeric(14),
//                Amount = RandomGenerator.StringMaker.GetNumeric(5),
//                TrackingNumber = RandomGenerator.StringMaker.GetNumeric(5)
//            };
//        }
//    }
//}