using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultDetailsTest
    {
        public string QrCode { get; set; }

        public static ResultDetailsTest Create(ResponseDetails data)
        {
            return new ResultDetailsTest()
            {
                QrCode = data.QrCode
            };
        }
    }
}