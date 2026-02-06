namespace Digital.Test.Unit.Shared.Models
{
    public class InputTest
    {
        public int[] RsCode { get; set; }
        public string RequestBody {  get; set; }
        public object[] ExtraData { get; set; }

        public static InputTest Set(int[] rsCode, string requestBody, object[] extraData = null)
        {
            return new InputTest()
            {
                RsCode = rsCode,
                RequestBody = requestBody,
                ExtraData = extraData
            };
        }
    }
}
