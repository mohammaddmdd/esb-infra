namespace Mediator.Ex.Newspaper.GetPdf.Models.SubModels
{
    public class ResultData
    {
        public string PDF { get; set; }
        public string NationalId { get; set; }
        public string Code { get; set; }

        public static ResultData Create(string pdf, string nationalId, string code)
        {
            if (string.IsNullOrWhiteSpace(pdf)) return null;
            return new ResultData
            {
                PDF = pdf,
                Code = code,
                NationalId = nationalId
            };
        }
    }
}
