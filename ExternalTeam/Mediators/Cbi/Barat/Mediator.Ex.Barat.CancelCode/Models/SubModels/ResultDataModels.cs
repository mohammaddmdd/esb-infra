
namespace Mediator.Ex.Barat.CancelCode.Models.SubModels
{
    public class ResultData
    {
        public string DateTime { get; set; }

        public string ReturnCode { get; set; }

        public string ReturnDescription { get; set; }

        public string HttpStatus { get; set; }

        public string SepamBaratNumber { get; set; }

        public string SepamTrackId { get; set; }

        public CancelBaratNumberResult CancelBaratNumberResponseDto { get; set; }

        public static ResultData Create(Response response)
        {
            return new ResultData 
            { 
                DateTime = response.DateTime,
                ReturnCode = response.ReturnCode,
                HttpStatus = response.HttpStatus,
                SepamTrackId = response.SepamTrackId,
                SepamBaratNumber = response.SepamBaratNumber,
                ReturnDescription = response.ReturnDescription,
                CancelBaratNumberResponseDto = CancelBaratNumberResult.Create(response.CancelBaratNumberResponseDto)
            };
        }
    }
}
