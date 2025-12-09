namespace laundry.Authentication
{
    public class UserSession
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; } // "admin" atau "karyawan"
    }
}