namespace PixelApp.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public bool IsGuest
        {
            get { return RoleName == "Гость"; }
        }

        public bool IsAdmin
        {
            get { return RoleName == "Администратор"; }
        }

        public bool IsManager
        {
            get { return RoleName == "Менеджер"; }
        }

        public bool CanManageCatalog
        {
            get { return IsAdmin || IsManager; }
        }
    }
}
