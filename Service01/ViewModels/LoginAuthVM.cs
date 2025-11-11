namespace Service01.ViewModels
{
    public class LoginAuthVM<T>
    {
        public bool isLogin { get; set; } = false;

        public T data { get; set; }

        public string message { get; set; }
    }
}
