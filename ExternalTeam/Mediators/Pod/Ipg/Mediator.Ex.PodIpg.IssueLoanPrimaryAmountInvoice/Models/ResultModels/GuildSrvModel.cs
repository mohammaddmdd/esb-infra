namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultGuildSrv
    {        
        public long? Id { get; set; }
        
        public string Code { get; set; }        
        
        public string Name { get; set; }
        
        public ResultImageInfoSrv ImageInfo { get; set; }
        
        public bool? Selected { get; set; }
    }
}
