namespace Mediator.In.Core.CheckPersonIncapabilityByNationalCode.Models
{
    public class ResultDataModel
    {
        public bool IsInList { get; set; }
        public static ResultDataModel Set(PersonIncapabilityVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                IsInList = response.IsInList
            };
        }
    }
}


