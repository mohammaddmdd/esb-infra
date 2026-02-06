
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class DataResponse
    {
        public string Status { get; set; }

        public DataObjectResponse Data { get; set; }

        public string Error { get; set; }

        public MessageResponse Message { get; set; }

        public AdditionalInfoResponse AdditionalInfo { get; set; }
    }
}
