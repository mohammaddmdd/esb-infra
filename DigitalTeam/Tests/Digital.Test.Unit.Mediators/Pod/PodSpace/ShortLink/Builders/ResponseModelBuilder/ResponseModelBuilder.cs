using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Shared;
using Xunit;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {

        public static TheoryData<InputTest> InValidResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidErrorResponse().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInvalidCodeResult().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  (int)RsCodeTypes.SuccessResult }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  (int)RsCodeTypes.SuccessResult }, BuildNullResultModel().ToJson()),
                };
                return theoryData;
            }
        }

        private static Response BuildInvalidErrorResponse()
        {
            var model = BuildValidModel(BuildValidResult()); 
            model.Error = true;
            return model;
        }

        public static Response BuildInvalidCodeResult()
        {
            var model = BuildValidModel(BuildValidResult());
            model.Error = false;
            model.Code = "119";
            return model;
        }

        private static Response BuildNullResultModel()
        {
            var model = BuildBaseNullModel();
            model.Result = null;
            return model;
        }
    }
}
