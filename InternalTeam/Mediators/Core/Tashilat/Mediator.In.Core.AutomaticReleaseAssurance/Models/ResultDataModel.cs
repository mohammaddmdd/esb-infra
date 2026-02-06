namespace Mediator.In.Core.AutomaticReleaseAssurance.Models
{
    public class ResultDataModel
    {
        public string Message { get; set; }
        public bool? IsEscrowed { get; set; }
        public bool? IsReleased { get; set; }
        public bool? NeedEscrow { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Message = responseModel.Message,
                IsEscrowed = responseModel.IsEscrowed,
                IsReleased = responseModel.IsReleased,
                NeedEscrow = responseModel.NeedEscrow,
            };
        }
    }
}


