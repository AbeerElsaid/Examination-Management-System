using System;
using System.Collections.Generic;

namespace ExaminationManagementSystem
{
    public class AuthenticationService
    {
        private List<User> Users { get; set; }

        public AuthenticationService()
        {
            Users = new List<User>();
        }

        public string Register(User user)
        {
            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].Id == user.Id)
                {
                    throw new AuthenticationException("ID already exists.");
                }

                if (Users[i].Email == user.Email)
                {
                    throw new AuthenticationException("Email already exists.");
                }
            }
            Users.Add(user);
            return "User registered successfully.";
        }

        public User Login(string email, string password)
        {
            for (int i = 0; i < Users.Count; i++)
            {
                if (Users[i].Email == email)
                {
                    if (Users[i].Password == password)
                    {
                        return Users[i];
                    }
                    throw new AuthenticationException("Wrong password.");
                }
            }
            throw new AuthenticationException("User not found.");
        }
    }
}