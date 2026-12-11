using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Exceptions;

public class NotFoundException : ApiException
{
    public NotFoundException(string message) : base(message)
    {

    }
}
