using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                
            };
        }
    }
}
