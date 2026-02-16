using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserValidationApp
{
    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"Имя: {FirstName}\r\n" +
                   $"Фамилия: {LastName}\r\n" +
                   $"Возраст: {Age}\r\n" +
                   $"Email: {Email}";
        }
    }
}
