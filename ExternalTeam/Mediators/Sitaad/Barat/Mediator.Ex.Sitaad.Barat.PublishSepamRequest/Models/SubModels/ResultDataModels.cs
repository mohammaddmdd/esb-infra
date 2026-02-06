namespace Mediator.Ex.Sitaad.Barat.PublishSepamRequest.Models.SubModels
{
    public class ResultData
    {
        public string UnSignedPdf { get; set; }

        public string RequestId { get; set; }

        public string State { get; set; }

        public static ResultData Create(Data response)
        {
            if (response?.Info is null)
                return null;

            return new ResultData
            {
                RequestId = response.Info.RequestId,
                State = response.Info.State,
                UnSignedPdf = response.Info.UnSignedPdf
            };
        }
    }
}
