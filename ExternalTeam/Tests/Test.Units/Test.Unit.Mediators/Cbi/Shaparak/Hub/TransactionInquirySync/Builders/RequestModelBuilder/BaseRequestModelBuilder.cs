using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static InputRequestTest ValidSuccessModel { get; }
        public static InputRequestTest ValidFailedModel { get; }
        public static InputRequestTest NotExistModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidSuccessModel = BuildValidSuccessModel();
            ValidFailedModel = BuildValidFailedModel();
            NotExistModel = BuildNotExistModel();
        }

        private static InputRequestTest BuildValidSuccessModel()
        {
            return new InputRequestTest
            {
                TransactionId = "4321-11457a6d846c512142a7bb647c012b6f2201-2481"
            };
        }

        private static InputRequestTest BuildValidFailedModel()
        {
            return new InputRequestTest
            {
                TransactionId = "C3111-E643987977112121lsdfsdfs-1979"
            };
        }

        private static InputRequestTest BuildNotExistModel()
        {
            return new InputRequestTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty)
            };
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty)
            };
        }
    }
}

