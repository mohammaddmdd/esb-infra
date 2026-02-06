namespace DeathInquiryCaller
{

    public class DownloadResult
    {

        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool Issucces { get; set; }

        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string Data { get; set; }
        public string Filename { get; set; }
        public int Index { get; set; }

    }

}
