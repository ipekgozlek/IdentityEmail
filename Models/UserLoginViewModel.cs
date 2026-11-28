namespace IdentityEmail.Models
{
    public class UserLoginViewModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public bool lockoutOnFailure { get; set; }
    }
}
