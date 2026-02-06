namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models.ResultModels
{
    public class ResultData
    {
        public ResultFileDetail FileDetail { get; set; }
        public string RefrenceNumber { get; set; }

        public static ResultData Create(PodDownloadFileDto fileInfo, Response response)
        {
            return new ResultData()
            {
                RefrenceNumber = response?.Reference,
                FileDetail = ResultFileDetail.Create(fileInfo)
            };
        }
    }
}
