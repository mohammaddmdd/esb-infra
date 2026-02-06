namespace Mediator.Ex.Sso.SignPdf.Models.SubModels
{
    public class ResultDataModel
    {
        public string SignedData { get; set; }

        public static ResultDataModel Create(Response response)
        {
            if(response is null) return null;

            return new ResultDataModel
            {
                SignedData = response.SignedData
            };
        }        
    }

}
