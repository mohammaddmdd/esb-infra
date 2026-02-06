
namespace Mediator.Ex.PodChat.CreateThread.Models.SubModels
{
    public class ResultDataModel
    {
        public ulong SubjectId { get; set; }

        public static ResultDataModel Set(PodContentWrapper response)
        {
            if (response?.SubjectId == null) return null;

            return new ResultDataModel
            {
                SubjectId = response.SubjectId.GetValueOrDefault()
            };
        }
    }
}
