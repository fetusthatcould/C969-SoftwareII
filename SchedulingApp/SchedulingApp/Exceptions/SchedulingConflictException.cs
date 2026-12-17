using System;

namespace SchedulingApp.Exceptions
{
    public class SchedulingConflictException : Exception
    {
        public SchedulingConflictException(string message) : base(message)
        {
        }
    }
}
