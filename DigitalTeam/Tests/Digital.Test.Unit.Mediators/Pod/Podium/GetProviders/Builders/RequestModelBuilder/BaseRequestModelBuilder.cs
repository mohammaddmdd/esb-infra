using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviders.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                SourceCity = RandomGenerator.StringMaker.Get(),
                DestinationCity = RandomGenerator.StringMaker.Get(),
                Parcels = new System.Collections.Generic.List<InputRequestParcel>
                {
                    new InputRequestParcel
                    {
                        Value=RandomGenerator.IntegerMaker.Get(),
                        Weight=RandomGenerator.IntegerMaker.Get(),
                        Dimension=new InputRequestParcselDimensionModel
                        {
                            Depth=RandomGenerator.IntegerMaker.Get(),
                            Width=RandomGenerator.IntegerMaker.Get(),
                            Height=RandomGenerator.IntegerMaker.Get(),
                        }
                    }
                }
            };
        }
    }
}
