using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Public.HubShaparak.AcquirerOrIssuerInitOrder.Models;

namespace Test.Unit.Mediators.Public.HubShaparak.AcquirerOrIssuerInitOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest CardTransferValidModelFirstBinIssuer { get; }
        public static InputRequestTest CardTransferValidModelSecondBinIssuer { get; }
        public static InputRequestTest CardTransferValidModelAutoVerify { get; }
        public static InputRequestTest CardTransferValidModelAcquirer { get; }
        public static InputRequestTest CardHolderValidModelIssuer { get; }
        public static InputRequestTest CardHolderValidModelAcquirer { get; }
        public static InputRequestTest InvalidModel { get; }
        static BaseRequestModelBuilder()
        {
            CardTransferValidModelFirstBinIssuer = BuildCardTransferValidModelFirstBinIssuer();
            CardTransferValidModelSecondBinIssuer = BuildCardTransferValidModelSecondBinIssuer();
            CardTransferValidModelAutoVerify = BuildCardTransferValidModelAutoVerify();
            CardTransferValidModelAcquirer = BuildCardTransferValidModelAcquirer();
            CardHolderValidModelIssuer = BuildCardHolderValidModelIssuer();
            CardHolderValidModelAcquirer = BuildCardHolderValidModelAcquirer();
            InvalidModel = new InputRequestTest();
        }

        private static InputRequestTest BuildCardTransferValidModelFirstBinIssuer()
        {
            return new InputRequestTest()
            {
                SourcePAN = "502229" + RandomGenerator.StringMaker.Get(),
                CardId = RandomGenerator.StringMaker.Get()
            };
        }

        private static InputRequestTest BuildCardTransferValidModelSecondBinIssuer()
        {
            return new InputRequestTest()
            {
                SourcePAN = "502229" + RandomGenerator.StringMaker.Get(),
                CardId = RandomGenerator.StringMaker.Get()
            };
        }

        private static InputRequestTest BuildCardTransferValidModelAutoVerify()
        {
            return new InputRequestTest()
            {
                CardId = RandomGenerator.StringMaker.Get(),
                AutoVerify = true
            };
        }

        private static InputRequestTest BuildCardTransferValidModelAcquirer()
        {
            return new InputRequestTest()
            {
                CardId = RandomGenerator.StringMaker.Get(),
                AutoVerify = false
            };
        }

        private static InputRequestTest BuildCardHolderValidModelIssuer()
        {
            return new InputRequestTest()
            {
                SourcePAN = "502229" + RandomGenerator.StringMaker.Get(),
                CardId = RandomGenerator.StringMaker.Get()
            };
        }

        private static InputRequestTest BuildCardHolderValidModelAcquirer()
        {
            return new InputRequestTest()
            {
                CardId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
