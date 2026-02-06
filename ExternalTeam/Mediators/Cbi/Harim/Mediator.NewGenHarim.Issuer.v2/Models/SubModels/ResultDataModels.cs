namespace Mediator.NewGenHarim.Issuer.v2.Models.SubModels
{
    public class ResultDataModel
    {        
        public string Mobile { get; set; }
        
        public string Pan { get; set; }       
        
        public string DataValidUntilTimestamp { get; set; }        

        public static ResultDataModel Set(string mobile, string dataValidUntilTimestamp, string pan)
        {
            return new ResultDataModel()
            {
               Mobile = mobile,
               Pan = pan,
               DataValidUntilTimestamp = dataValidUntilTimestamp
            };
        }
    }
}
