using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }

        public static ResponseTest ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        public static ResponseTest BuildValidModel()
        {
            return new ResponseTest()
            {
                ErrorCode = "0",
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                HasError = false,
                Content = RandomGenerator.StringMaker.Get(),
                Price = RandomGenerator.DecimalMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
            };
        }

        private static ResponseTest BuildBaseNullModel()
        {
            return new ResponseTest()
            {
                ErrorCode = "0",
                ErrorDescription = null,
                HasError = false,
                Content = null,
                Price = null,
                ReferenceId = null,
                Status = null,
                TotalCount = null,
            };
        }
    }
}
