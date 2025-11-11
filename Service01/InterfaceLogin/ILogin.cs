using Service01.ViewModels;

namespace Service01.InterfaceLogin
{
    public interface ILogin
    {
        LoginAuthVM<AccountVM> loginAuth(string username, string password);
    }
}
