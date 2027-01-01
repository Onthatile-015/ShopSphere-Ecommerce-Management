using System;
using System.Collections.Generic;
using System.Text;

namespace ShopSphere.Application.Exceptions
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
