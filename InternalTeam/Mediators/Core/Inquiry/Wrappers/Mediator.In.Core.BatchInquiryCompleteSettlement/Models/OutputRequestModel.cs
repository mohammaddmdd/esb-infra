namespace Mediator.In.Core.BatchInquiryCompleteSettlement.Models
{
    public class OutputRequestModel
    {
        public int Size { get; set; }
        public int Offset { get; set; }
        public string TransactionId { get; set; }
        public static List<OutputRequestModel> Create(InputRequestModel inputRequestModel)
        {
            var outPutRequestList = new List<OutputRequestModel>();
            foreach (var item in inputRequestModel.PodTransactionIdList)
            {
                outPutRequestList.Add(new OutputRequestModel { Offset = 0, Size=1, TransactionId= item.Replace("'","")});
            }
          return outPutRequestList;
        }
    }
}
