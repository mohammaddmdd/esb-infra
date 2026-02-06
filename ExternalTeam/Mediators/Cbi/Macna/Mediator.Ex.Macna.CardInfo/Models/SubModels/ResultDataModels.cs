namespace Mediator.Ex.Macna.CardInfo.Models.SubModels
{
    public class ResultData
    {
        public long? Trace { get; set; }

        public string MacnaCode { get; set; }

        public string NewMacnaCode { get; set; }

        public static ResultData Create(SuccessResult response)
        {
            if (response is null) 
                return null;

            return new ResultData
            {
                Trace = response.Trace,
                MacnaCode = response.MacnaCode,
                NewMacnaCode = response.NewMacnaCode
            };
        }
    }
}
