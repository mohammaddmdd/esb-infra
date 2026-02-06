
namespace Mediator.Ex.Safteh.Fetch.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }        

        public static ResultData Set(Response response)
        {
            if (response?.Info == null)
                return null;

            return new ResultData()
            {
                MultiSignedPdf = response.Info.MultiSignedPdf                
            };
        }
    }
}
