namespace Mediator.IPG.AuthenticateMPayUser.Models.SubModels
{
    public class ResultData
    {
        public string Mobile { get; set; }

        public string SeqNumber { get; set; }

        public string RefrenceNumber { get; set; }        

        public static ResultData Set(AuthenticateMPayUserResult response)
        {            
            if (response is null) return null;

            return new ResultData
            {
                Mobile = response.ResultData ,
                SeqNumber = response.SeqNumber,
                RefrenceNumber = response.RefrenceNumber,                
            };
        }
    }
}
