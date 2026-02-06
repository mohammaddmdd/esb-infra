using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.ResponseModelBuilders
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        internal static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Status = RandomGenerator.IntegerMaker.Get(201, 201),
                TotalCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.LongMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Content = RandomGenerator.StringMaker.Get(),
            };

        }

        protected static ResponseTest BuildSuccessBaseNullModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Status = null,
                TotalCount = null,
                Price = null,
                ReferenceId = null,
                Content = null,
            };
        }
    }
}
