using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultDetails
    {
        public string QrCode { get; set; }

        public static ResultDetails Create(ResponseDetails data)
        {
            if (data == null)
                return null;

            return new ResultDetails()
            {
                QrCode = data.QrCode
            };
        }
    }
}