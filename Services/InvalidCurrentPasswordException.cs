using System;

namespace AuthApi.Services
{
    public sealed class InvalidCurrentPasswordException : Exception
    {
        public InvalidCurrentPasswordException(string message) : base(message)
        {
        }
    }
}
