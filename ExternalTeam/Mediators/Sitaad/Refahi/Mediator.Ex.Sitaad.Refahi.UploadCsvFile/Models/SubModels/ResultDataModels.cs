namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models.SubModels
{
    public class ResultData
    {
        public string FileName { get; set; }

        public string Tbc { get; set; }

        public static ResultData Create(Data data)
        {
            if (data is null)
                return null;

            return new ResultData 
            { 
                FileName = data.FileName,
                Tbc = data.Tbc
            };
        }
    }
}
