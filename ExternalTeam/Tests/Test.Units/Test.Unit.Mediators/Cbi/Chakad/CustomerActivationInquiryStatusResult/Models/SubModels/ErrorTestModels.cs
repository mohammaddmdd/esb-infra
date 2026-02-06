namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels
{
    public class ErrorItemTest
    {
        public string Desc { get; set; }
        public int Code { get; set; }
        public string ParamName { get; set; }
        private string _paramPath;
        public string ParamPath
        {
            get => string.IsNullOrWhiteSpace(_paramPath) ? ParamName : _paramPath;
            set => _paramPath = value;
        }
    }
}
