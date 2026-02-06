namespace Mediator.Ex.Newspaper.GetIdDescription.Models.SubModels
{
    public class ResultData
    {
        public List<Description> Descriptions{ get; set; }

        public static ResultData Create(List<DescriptionResponse> response )
        {
            if (response is null) return null;
            return new ResultData
            {
                Descriptions = response.Select(x => Description.Create(x)).ToList()
            };
        }
    }
}
