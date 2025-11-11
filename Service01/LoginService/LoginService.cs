using Service01.CommenEnum;
using Service01.InterfaceLogin;
using Service01.Models;
using Service01.ViewModels;

namespace Service01.LoginService
{
    public class LoginService : ILogin
    {
        public LoginAuthVM<AccountVM> loginAuth(string username, string password)
        {
            try
            {

                var acc = new List<Account>
                {
                    new Account
                    {
                        username = "admin123",
                        password = "admin123",
                        role = CommenEnum.Role.Admin
                    },
                    new Account
                    {
                        username = "user123",
                        password = "user123",
                        role = CommenEnum.Role.User
                    }
                };


                var valueAcc = acc.FirstOrDefault(x => x.username == username && x.password == password);

                if (valueAcc != null)
                {
                    return new LoginAuthVM<AccountVM>
                    {
                        isLogin = true,
                        data = new AccountVM
                        {
                            username = username,
                            role = valueAcc.role.ToString()
                        },
                        message = "success login"
                    };
                }
                else
                {
                    var guestRole = Role.Guest.ToString();
                    return new LoginAuthVM<AccountVM>
                    {
                        isLogin = false,
                        data = new AccountVM
                        {
                            username = "Guest",
                            role = guestRole
                        },
                        message = "failed login, you are guest"
                    };
                }

            }catch (Exception x)
            {
                return new LoginAuthVM<AccountVM>
                {
                    isLogin = false,
                    data = new AccountVM
                    {
                        username = null
                    },
                    message = "error"
                };
            }
        }
    }
}
