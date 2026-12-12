using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmenianLebaneseTranslator
{
    public class User
    {
        public string FirstName;
        public string LastName;
        public string Email;
        private string Password; 

        private static List<User> Users = new List<User>();

        public User(string firstName, string lastName, string email, string password)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
        }

        static User()
        {
            LoadUsers("Users.csv");
        }

        public static void LoadUsers(string filePath)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');

                        if (parts.Length >= 4)
                        {
                            string firstName = parts[0];
                            string lastName = parts[1];
                            string email = parts[2];
                            string password = parts[3];
                            Users.Add(new User(firstName, lastName, email, password));
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"File not found: {filePath}");
            }
            
        }
        public static void AddUser(User user)
        {
            Users.Add(user);
            SaveUsers("Users.csv");
        }

       public static void SaveUsers(string filePath)
       {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine("FirstName,LastName,Email,Password");
                    foreach (var user in Users)
                    {
                        sw.WriteLine($"{user.FirstName},{user.LastName},{user.Email},{user.Password}");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The file could not be written");
                Console.WriteLine(e.Message);
            }
        }
        public static bool Login(string email, string password, out User user)
        {
            user = null;
            foreach (var u in Users)
            {
                if (u.Email == email && u.Password == password)
                {
                    user = u;
                    return true;
                }
            }
            return false;
        }
    }
}
