//using Mediator.IpgApi.TransferCardToCard;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Generators;
//using Test.Unit.Shared.Models;
//using Test.Unit.Shared.Resources;
//using Xunit;

//namespace Test.Unit.Mediators.Ipg.TransferCardToCard.Builders.RequestModelBuilder
//{
//    public abstract class BaseRequestModelBuilder
//    {
//        public static IPGRequestModel ValidModel { get; }
//        static BaseRequestModelBuilder()
//        {
//            ValidModel = BuildValidModel();
//        }
//        public static TheoryData<InputTest> SuccessModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
//                };
//                return theoryData;
//            }
//        }
//        private static IPGRequestModel BuildValidModel()
//        {
//            return new IPGRequestModel()
//            {
//                SourceCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
//                DestinationCardNumber = RandomGenerator.StringMaker.GetNumeric(16),
//                ClientMobileNumber = RandomGenerator.StringMaker.GetNumeric(11),
//                Amount=RandomGenerator.IntegerMaker.Get(),
//                Cvv2= RandomGenerator.StringMaker.GetNumeric(4),
//                ExpireYear=1400,
//                ExpireMonth= 01,
//                Terminal=RandomGenerator.StringMaker.Get(),
                
//            };
//        }
//    }
//}