using System;

namespace PasswordManager.Models
{
    public class PasswordEntry
    {
        public string Website { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public override string ToString()
        {
            return $"{Website} - {Username}";
        }
    }
}