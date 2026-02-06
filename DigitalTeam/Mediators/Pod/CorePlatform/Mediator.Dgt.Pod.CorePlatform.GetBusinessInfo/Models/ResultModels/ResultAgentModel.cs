using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultAgent
    {
        public long? Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string CellphoneNumber { get; set; }

        public string NationalCode { get; set; }

        public static ResultAgent Create(ResponseAgent data)
        {
            if (data == null)
                return null;

            return new ResultAgent()
            {
                Id = data.Id,
               CellphoneNumber = data.CellphoneNumber,
               FirstName = data.FirstName ,
               LastName = data.LastName ,
               NationalCode = data.NationalCode
            };
        }
    }
}
