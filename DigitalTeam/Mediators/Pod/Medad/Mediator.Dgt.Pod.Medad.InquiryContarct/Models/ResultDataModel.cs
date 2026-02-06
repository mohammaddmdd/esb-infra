namespace Mediator.Dgt.Pod.Medad.InquiryContract.Models
{
    public class ResultData
    {
        public string Contract { get; set; }

        public static ResultData Create(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return null;

            return new ResultData()
            {
                Contract = data
            };
        }
    }
}
