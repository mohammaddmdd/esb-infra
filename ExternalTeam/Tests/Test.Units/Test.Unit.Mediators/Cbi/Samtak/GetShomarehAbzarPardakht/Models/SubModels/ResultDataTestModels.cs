namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models.SubModels
{
    public class ResultDataTest
    {
        public string GetShomarehAbzarPardakht { get; set; }

        internal static ResultDataTest Create(ResponseTest response)
        {
            if (string.IsNullOrWhiteSpace(response?.ReturnContent)) return null;

            return new ResultDataTest
            {
                GetShomarehAbzarPardakht = response.ReturnContent
            };
        }
    }
}
