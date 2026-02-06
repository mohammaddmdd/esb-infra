namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class OutputRequest
    {
        public string Nin { get; set; }
        
        public string ShenasnameSeri { get; set; }
        
        public string ShenasnameSerial { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        { 
            if(inputRequest is null)
                return  null;

            return new OutputRequest()
            {
                Nin = inputRequest.NationalId,
                ShenasnameSeri = inputRequest.ShenasnamehSeri,
                ShenasnameSerial = inputRequest.ShenasnamehSerial
            };
        }
    }
}
