using System;

namespace ExaminationManagementSystem
{
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string message) : base(message) {}
    }
}