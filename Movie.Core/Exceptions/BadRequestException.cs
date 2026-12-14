using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Exceptions;

public class BadRequestException : ApiException
{
    public BadRequestException(string message) : base(message)
    {

    }
}
