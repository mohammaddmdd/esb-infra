
namespace Mediator.ExceptionHandler.V18.Models.SubModels
{
    public class ReturnValue
    {
        public string IDNO { get; set; }
        public string Name { get; set; }
        public string NOSbt { get; set; }
        public string DTSbt { get; set; }
        public string CDSbt { get; set; }
        public ChequeResult[] ChequeItem { get; set; }

        public static ReturnValue Create()
        {
            return new ReturnValue
            {
                CDSbt = null,
                ChequeItem = null,
                DTSbt = null,
                IDNO = null,
                Name = null,
                NOSbt = null
            };
        }
    }
}
