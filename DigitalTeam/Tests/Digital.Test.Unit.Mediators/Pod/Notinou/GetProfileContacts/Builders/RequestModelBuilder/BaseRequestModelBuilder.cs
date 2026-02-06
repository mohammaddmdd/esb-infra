using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            { 
                EventId = RandomGenerator.LongMaker.Get(),
                Owner = RandomGenerator.BoolMaker.Get(),
                PrimaryId = RandomGenerator.StringMaker.GetNumeric(4),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                SecondaryId = RandomGenerator.StringMaker.GetNumeric(4),
                SecondaryIdType = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
