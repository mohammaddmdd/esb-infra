namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels
{
    public class ReceiverInput
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public string IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class ReceiverOutput
    {
        public string ReceiverName { get; set; }

        public string ReceiverIdCode { get; set; }

        public string ReceiverShahabId { get; set; }

        public string ReceiverIdentifierType { get; set; }

        public static ReceiverOutput Set(ReceiverInput input)
        {
            if(input is null)
                return null;

            return new ReceiverOutput
            {
                ReceiverIdCode = input.IdCode,
                ReceiverName = input.Name,
                ReceiverIdentifierType = input.IdType,
                ReceiverShahabId = input.ShahabId
            };
        }
    }
}
