namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels
{
    public class InputAccountOwner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class OutputAccountOwner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputAccountOwner Set(InputAccountOwner inputAccountOwner)
        {
            if (inputAccountOwner == null)
                return null;

            return new OutputAccountOwner()
            {
                Name = inputAccountOwner.Name,
                IdCode = inputAccountOwner.IdCode,
                IdType = inputAccountOwner.IdType,
                ShahabId = inputAccountOwner.ShahabId
            };
        }
    }
}
