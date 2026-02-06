namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models.SubModels
{
    public class InputRequestPostCodeTest
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }
    }

    public class OutputRequestPostCodeTest
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }

        public static OutputRequestPostCodeTest Set(InputRequestPostCodeTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestPostCodeTest()
            {
                ClientRowID = inputRequest.ClientRowID,
                PostCode = inputRequest.PostCode
            };
        }
    }
}
