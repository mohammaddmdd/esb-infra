namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels
{
    public class InputReceiver
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }       
    }

    public class OutputReceiver
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputReceiver Set(InputReceiver inputReceiver)
        {
            if (inputReceiver == null)
                return null;

            return new OutputReceiver()
            {
                ShahabId = inputReceiver.ShahabId,
                Name = inputReceiver.Name,
                IdCode = inputReceiver.IdCode,
                IdType = inputReceiver.IdType
            };
        }
    }
}
