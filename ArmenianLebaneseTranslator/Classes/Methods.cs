using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmenianLebaneseTranslator
{
    public static class Methods
    {
        public static bool IsLetters(char letter)
        {
            if (letter >= 'a' && letter <= 'z' || letter >= 'A' && letter <= 'Z')
            {
                return true;
            }
            return false;
        }
        public static bool IsDigits(char digit)
        {
            if (digit >= '0' && digit <= '9')
            {
                return true;
            }
            return false;
        }
        public static bool LettersOrDigits(char letter_digit)
        {
            if (IsLetters(letter_digit) || IsDigits(letter_digit))
            {
                return true;
            
            }
            return false;
        }

        public static bool IsUppers(char upper)
        {
            if (upper >= 'A' && upper <= 'Z')
            {
                return true;
            }
            return false;
        }

        public static bool ValidateEmail(string email)
        {
            if (email.Count(c => c == '@') == 1 && email.EndsWith(".com"))
            {
                string[] parts = email.Split('@');
                if (parts.Length == 2)
                {
                    string domain = parts[1].ToLower();
                    if (domain == "gmail.com" || domain == "yahoo.com" || domain == "outlook.com" || domain == "hotmail.com")
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        public static bool ValidatePassword(string password)
        {
            if (password.Length < 8)
            {
                return false;
            }

            bool hasUpperCase = false;
            bool hasDigit = false;
            bool hasSymbol = false;

            foreach (char c in password)
            {
                if (Methods.IsLetters(c))
                {
                    hasUpperCase = true;
                }
                else if (Methods.IsDigits(c))
                {
                    hasDigit = true;
                }
                else if (!(Methods.LettersOrDigits(c)))
                {
                    hasSymbol = true;
                }
            }
            return hasUpperCase && hasDigit && hasSymbol;
        }


    }
}
