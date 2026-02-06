namespace Mediator.Ex.Newspaper.GetNews.Calculate.Models.SubModels
{
    public class ResultData
    {
        public List<object> NewsList { get; set; }

        public static ResultData Create(object newsList)
        {
            /* if(newsList is null)
                 return null;
            */
            return new ResultData
            {
                NewsList = newsList is null ? [] : new List<object>
                {
                    newsList
                }
            };
        }
    }
}
