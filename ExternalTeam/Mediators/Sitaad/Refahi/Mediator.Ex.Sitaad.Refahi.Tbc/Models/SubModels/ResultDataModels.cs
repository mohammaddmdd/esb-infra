namespace Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels
{
    public class ResultData
    {
        public string Tbc { get; set; }

        public static ResultData Create(string tbc)
        {
            if(string.IsNullOrWhiteSpace(tbc))
                return null;
            return new ResultData { Tbc = tbc };
        }
    }
}
