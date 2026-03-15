using System;

namespace ArendaApp.Models
{
    public class User
    {
        public int       Id             { get; set; }
        public string    Login          { get; set; } = string.Empty;
        public string    PasswordHash   { get; set; } = string.Empty;
        public int       RoleId         { get; set; }
        public string    RoleName       { get; set; } = string.Empty;
        public bool      IsBlocked      { get; set; }
        public int       FailedAttempts { get; set; }
        public DateTime? LastLoginAt    { get; set; }
        public bool      IsFirstLogin   { get; set; }
        public DateTime  CreatedAt      { get; set; }

        public bool IsAdmin => RoleName == "Администратор";
    }
}
