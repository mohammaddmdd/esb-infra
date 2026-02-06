namespace Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models.SubModels
{
    public class ResultData
    {
        
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf
            };
        }
      
    }
}
