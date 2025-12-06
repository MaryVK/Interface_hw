using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_hw
{
    interface IValidator
    {
        bool Validate(string input);
    }

    class EmailValidator : IValidator
    {
        public bool Validate(string email)
        {
            bool hasAt = false;
            bool hasDotAfterAt = false;
            

            for (int i = 0; i < email.Length; i++)
            {
                if (email[i] == '@')
                {
                    hasAt = true;
                }
                else if (email[i] == '.' && hasAt)
                {
                    hasDotAfterAt = true;
                }
            }
            return hasAt && hasDotAfterAt;
        }
    }

    class PasswordValidator : IValidator
    {
        public bool Validate(string password)
        {
            bool hasLetter = false;
            bool hasDigit = false;

            if (password.Length < 6)
            {
                return false;
            }

            for (int i = 0; i < password.Length; i++)
            {
                if ((password[i] >= 65 && password[i] <= 90) || (password[i] >= 97 && password[i] <= 122))
                {
                    hasLetter = true;
                }
                else if (password[i] >= 48 && password[i] <= 57)
                {
                    hasDigit = true;
                }
                else
                {
                    return false;
                }
                
            }

            return hasLetter && hasDigit;

        }
    }
}
