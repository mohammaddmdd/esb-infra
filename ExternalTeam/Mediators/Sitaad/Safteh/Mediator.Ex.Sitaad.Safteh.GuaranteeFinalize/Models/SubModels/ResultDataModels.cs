using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeFinalize.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null) 
                return null;

            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf
            };
        }
    }
}