namespace Mediator.Sinap.InsertDailySituation.Models.SubModels
{
    public class EsbSinapException
    {
        public long ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public string Id { get; set; }

        public string ParamName { get; set; }

        public string ParamValue { get; set; }

        public DateTime RaisedTime { get; set; }

        public static EsbSinapException Set(SinapException sinap)
        {
            if (sinap is null)
                return null;

            return new EsbSinapException
            {
                ErrorCode = sinap.ErrorCode,
                ErrorMessage = sinap.ErrorMessage,
                Id = sinap.Id,
                ParamName = sinap.ParamName,
                ParamValue = sinap.ParamValue,
                RaisedTime = sinap.RaisedTime
            };
        }
    }
}
