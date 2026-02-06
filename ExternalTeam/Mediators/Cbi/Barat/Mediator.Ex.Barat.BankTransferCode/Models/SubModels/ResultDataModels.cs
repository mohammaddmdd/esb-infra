namespace Mediator.Ex.Barat.BankTransferCode.Models.SubModels
{
    public class ResultData
    {
        public string DateTime { get; set; }

        public string ReturnCode { get; set; }

        public string ReturnDescription { get; set; }

        public string HttpStatus { get; set; }

        public long? BaratTransferId { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;
            return new ResultData {
                DateTime = response.DateTime,
                ReturnCode = response.ReturnCode,
                HttpStatus = response.HttpStatus,
                BaratTransferId = response.BaratTransferId,
                ReturnDescription = response.ReturnDescription,
            };

        }
    }
}
