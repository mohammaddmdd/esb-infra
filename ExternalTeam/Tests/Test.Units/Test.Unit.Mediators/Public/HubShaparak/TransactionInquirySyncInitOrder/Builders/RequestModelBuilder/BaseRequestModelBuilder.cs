using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Public.HubShaparak.TransactionInquirySyncInitOrder.Models;

namespace Test.Unit.Mediators.Public.HubShaparak.TransactionInquirySyncInitOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest TransactionInquiryValidModelIssuer { get; }
        public static InputRequestTest TransactionInquiryValidModelAcquirer { get; }
        static BaseRequestModelBuilder()
        {
            TransactionInquiryValidModelIssuer = new InputRequestTest();
            TransactionInquiryValidModelAcquirer = BuildTransactionInquiryValidModelAcquirer();
        }

        private static InputRequestTest BuildTransactionInquiryValidModelAcquirer()
        {
            return new InputRequestTest()
            {
                ShaparakTID = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
