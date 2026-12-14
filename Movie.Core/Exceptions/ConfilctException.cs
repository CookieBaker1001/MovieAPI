using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Exceptions;

public class ConflictException : ApiException
{
    public ConflictException(string message) : base(message)
    {

    }
}
