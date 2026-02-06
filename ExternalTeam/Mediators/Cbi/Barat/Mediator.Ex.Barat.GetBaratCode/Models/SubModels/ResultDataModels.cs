namespace Mediator.Ex.Barat.GetBaratCode.Models.SubModels
{
    public class ResultData
    {
        public string DateTime { get; set; }

        public string ReturnCode { get; set; }

        public string ReturnDescription { get; set; }

        public string HttpStatus { get; set; }

        public string SepamBaratNumber { get; set; }

        public string SepamTrackId { get; set; }

        public BaratResult CodeGenerateBaratResponseDto { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;
            return new ResultData {
                DateTime = response.DateTime,
                ReturnCode = response.ReturnCode,
                HttpStatus = response.HttpStatus,
                SepamTrackId = response.SepamTrackId,
                SepamBaratNumber = response.SepamBaratNumber,
                ReturnDescription = response.ReturnDescription,
                CodeGenerateBaratResponseDto = response.CodeGenerateBaratResponseDto != null ? BaratResult.Create(response.CodeGenerateBaratResponseDto) : null,
            };

        }
    }
}
