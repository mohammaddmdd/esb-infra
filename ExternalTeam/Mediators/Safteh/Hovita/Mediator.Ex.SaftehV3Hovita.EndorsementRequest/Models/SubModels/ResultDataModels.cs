namespace Mediator.Ex.SaftehV3Hovita.EndorsementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }

        public string RequestType { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Info is null) 
                return null;

            return new ResultData { 
                RequestId= response.Info.RequestId,
                UnSignedPdf= !string.IsNullOrEmpty(response.Info.UnSignedPdf) ? response.Info.UnSignedPdf :null ,   
                RequestType = !string.IsNullOrEmpty(response.Info.RequestType) ? response.Info.RequestType : null ,
                ClientName= !string.IsNullOrEmpty(response.Info.ClientName) ? response.Info.ClientName : null ,
                EnClientName= !string.IsNullOrEmpty(response.Info.EnClientName) ? response.Info.EnClientName : null ,
            };
        }
    }
}
