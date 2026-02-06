namespace Mediator.Ex.IntelligentQManaging.USSDService.Models
{
    public class ResultData
    {
        public string Name { get; set; }
        public string Branch { get; set; }
        public string Number { get; set; }
        public string Date { get; set; }
        public string WaitingTime { get; set; }
        public string PeopleInLine { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                Name= response.Name,
                Branch= response.Branch,
                Number= response.Number,
                Date= response.Date,                    
                WaitingTime= response.WaitingTime,
                PeopleInLine= response.PeopleInLine,
            };
        }
    }
}
