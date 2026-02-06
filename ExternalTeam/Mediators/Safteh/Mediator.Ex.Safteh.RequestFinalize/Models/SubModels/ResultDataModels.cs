namespace Mediator.Ex.Safteh.RequestFinalize.Models.SubModels
{
    public class ResultData
    {
        public string State { get; set; }

        public string MultiSignedIssuePdf { get; set; }

        public string PromissoryId { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null) return null;

            return new ResultData
            {
                State = response.State,
                MultiSignedIssuePdf = response.MultiSignedIssuePdf,
                PromissoryId = response.PromissoryId                
            };
        }        
    }
}
