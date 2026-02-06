
namespace Mediator.Ex.Hovita.Barat.EndorsementFinalize.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }

        public bool? IsSuccessfullyInformed { get; set; }

        public string EndorsementSerialnumber { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf,
                IsSuccessfullyInformed = info.IsSuccessfullyInformed,
                EndorsementSerialnumber = info.EndorsementSerialnumber,
            };
        }
    }
}
