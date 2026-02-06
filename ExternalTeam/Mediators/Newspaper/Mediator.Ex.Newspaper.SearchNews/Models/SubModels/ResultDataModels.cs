using Mediator.Ex.Newspaper.SearchNews.Models;

namespace Mediator.Ex.Newspaper.SearchNews.Models.SubModels
{
    public class ResultData
    {
        public List<News> NewsList { get; set; }

        public static ResultData Create(List<NewsResponse> response )
        {
            if (response is null) return null;
            return new ResultData
            {
                NewsList = response.Select(x => News.Create(x)).ToList()
            };
        }
    }
}
