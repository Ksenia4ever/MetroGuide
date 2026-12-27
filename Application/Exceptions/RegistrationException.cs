namespace MetroGuide.Application.Exceptions
{
    public class RegistrationException : Exception
    {
        public IEnumerable<string> Errors { get; }

        public RegistrationException(
            IEnumerable<string> errors)
            : base("Registration failed.")
        {
            Errors = errors.ToArray();
        }
    }
}