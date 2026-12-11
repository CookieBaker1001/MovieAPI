using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(string message) : base(message)
    {

    }
}
