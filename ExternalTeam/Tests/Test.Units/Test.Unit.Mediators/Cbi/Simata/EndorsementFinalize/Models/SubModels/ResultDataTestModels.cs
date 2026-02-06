namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Models.SubModels
{
    public class ResultDataTest
    {
        public string MultiSignedPdf { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response?.Info == null)
                return null;

            return new ResultDataTest()
            {
                MultiSignedPdf = response.Info.MultiSignedPdf
            };
        }
    }
}
