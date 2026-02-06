using System;

namespace UserModel
{
    public interface IRequest { }
    public class UserModel: IRequest
    {
        public string UnivercityName { get; set; }
        public int Grade { get; set; }
    }
    public class UserProfile
    {
        public int Id { get; set; }
    }
}
