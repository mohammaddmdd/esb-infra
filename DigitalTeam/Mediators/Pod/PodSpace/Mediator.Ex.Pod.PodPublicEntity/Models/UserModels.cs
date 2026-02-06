namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Name { get; set; }
        public long? SsoId { get; set; }
        public string Avatar { get; set; }
        public string[] Roles { get; set; }
        public static User Set(PersonResponse person)
        {
            if (person == null)
                return null;

            return new User
            {
                Username = person.Username,
                Name = person.Name,
                SsoId = person.SsoId.GetValueOrDefault(0),
                Avatar = person.Avatar,
                Roles = person.Roles
            };
        }
    }
}
