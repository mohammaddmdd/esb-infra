namespace Mediator.Post.GetAddessByPostCodeVer02.Models.SubModels
{
    public class InputRequestPostCode
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }
    }

    public class OutputRequestPostCode
    {
        public long ClientRowID { get; set; }
        public string PostCode { get; set; }

        public static OutputRequestPostCode Set(InputRequestPostCode inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestPostCode()
            {
                ClientRowID = inputRequest.ClientRowID,
                PostCode = inputRequest.PostCode
            };
        }
    }
}
