namespace Mediator.In.Core.GroupPaymentValidateFileChecksum.Models
{
    public class ResultDataModel
    {
        public string FileName { get; set; }
        public string IsValidChecksum { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileName = response.FileName,
                IsValidChecksum = response.IsValidChecksum
            };
        }
    }

  
}
