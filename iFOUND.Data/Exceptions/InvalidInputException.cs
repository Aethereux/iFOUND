using System;

namespace iFOUND.Data
{
    // Thrown for input the user has to fix (IT1811 03). Forms catch it and show ex.Message as is,
    // so the message must be written for the user.
    public class InvalidInputException : Exception
    {
        public InvalidInputException(string message)
            : base(message)
        {
        }
    }
}
