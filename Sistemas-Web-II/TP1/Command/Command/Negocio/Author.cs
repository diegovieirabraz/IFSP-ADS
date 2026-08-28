
using System.Globalization;

namespace Command.Negocio
{
    public class Author
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public char Gender { get; set; }

        public Author(string name, string email, char gender)
        {
            Name = name;
            Email = email;
            Gender = gender;
        }

        public string GetName() => Name;
        public string GetEmail() => Email;
        public char GetGender() => Gender;

        public override string ToString()
        {
            return $"Author[name={Name},email={Email},gender={Gender}]";
        }
    }
}
