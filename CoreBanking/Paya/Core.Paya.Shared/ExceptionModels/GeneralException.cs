

namespace Core.Paya.Shared.ExceptionModels
{
    public class GeneralException : Exception
    {
        public GeneralException(int rsCode, Dictionary<string, string> extraData = null)
        {
            RsCode = rsCode;
            ExtraData = extraData;
        }
        public int RsCode { get; set; }
        public Dictionary<string, string> ExtraData { get; set; }

    }
}
