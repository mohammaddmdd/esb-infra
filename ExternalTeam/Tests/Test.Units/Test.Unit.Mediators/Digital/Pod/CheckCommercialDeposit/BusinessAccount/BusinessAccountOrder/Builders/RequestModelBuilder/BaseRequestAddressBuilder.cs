using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Builders.RequestModelBuilder
{
    public class BaseResponseModelBuilder
    {
        static BaseResponseModelBuilder()
        {
            ValidAddress = BuildValidAddress();
            InvalidIbanLessThan26 = BuildInvalidIbanLessThan26();
            InvalidIbanMoreThan26 = BuildInvalidIbanMoreThan26();
            InvalidEmptyIban = BuildInvalidEmptyIban();
            InvalidBusinessStatus = BuildInvalidBusinessStatus();
            InvalidEmptyBusinessStatus = BuildInvalidEmptyBusinessStatus();
        }

        public static string ValidAddress { get; }
        public static string InvalidIbanLessThan26 { get; }
        public static string InvalidIbanMoreThan26 { get; }
        public static string InvalidEmptyIban { get; }
        public static string InvalidBusinessStatus { get; }
        public static string InvalidEmptyBusinessStatus { get; }

        private static string BuildValidAddress() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(26)}/{RandomGenerator.IntegerMaker.Get(0, 1)}";

        private static string BuildInvalidIbanLessThan26() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(25)}/{RandomGenerator.IntegerMaker.Get(0, 1)}";

        private static string BuildInvalidIbanMoreThan26() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(27)}/{RandomGenerator.IntegerMaker.Get(0, 1)}";

        private static string BuildInvalidEmptyIban() => $"http://localhost:12000/BusinessAccountPod//{RandomGenerator.IntegerMaker.Get(0, 1)}";

        private static string BuildInvalidBusinessStatus() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(26)}/{RandomGenerator.StringMaker.Get()}";

        private static string BuildInvalidEmptyBusinessStatus() => $"http://localhost:12000/BusinessAccountPod/{RandomGenerator.StringMaker.Get(26)}/ ";
    }
}
