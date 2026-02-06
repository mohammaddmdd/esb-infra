namespace Mediator.In.core.GenerateGroupPaymentFileSerial.Models
{

    public class ResultDataModel
    {
        public string FileName { get; set; }
        public static ResultDataModel Create(string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }
            else
            {
                return new ResultDataModel
                {
                    FileName = fileName,
                };
            }
        }

    }
}


