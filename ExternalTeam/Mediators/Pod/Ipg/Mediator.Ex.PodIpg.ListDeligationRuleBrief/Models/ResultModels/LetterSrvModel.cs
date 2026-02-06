using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Extentions;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class LetterSrvResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string LetterDate { get; set; }

        public string ReceiptDate { get; set; }

        public string Description { get; set; }

        public string Cause { get; set; }

        public string FileAddress { get; set; }

        public static LetterSrvResult Set(LetterSrv response)
        {
            if (response == null)
                return null;

            return new LetterSrvResult
            {
                Id = response.Id,
                Title = response.Title,
                Number = response.Number,
                LetterDate = response.LetterDate.ToSafeStringDateTimeWithoutDefault(),
                ReceiptDate = response.ReceiptDate.ToSafeStringDateTimeWithoutDefault(),
                Description = response.Description,
                Cause = response.Cause,
                FileAddress = response.FileAddress
            };
        }
    }
}
