using Service01.CommenEnum;

namespace Service01.Models
{
    public class Account
    {
        public string username {  get; set; }
        public string password { get; set; }
        public Role role { get; set; }
    }
}
