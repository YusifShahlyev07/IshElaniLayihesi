using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class AppException : Exception
    {
        public AppException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
