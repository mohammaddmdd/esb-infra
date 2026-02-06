namespace Mediator.IPG.Models.SubModels
{
    public class RedisData
    {
        public string TransDate { get; set; }

        public static RedisData Set(string transdate)
        {
            if (string.IsNullOrWhiteSpace(transdate))
                return null;

            return new RedisData
            {
                TransDate = transdate
            };
        }
    }
}
