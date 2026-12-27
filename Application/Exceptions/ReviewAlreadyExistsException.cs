namespace MetroGuide.Application.Exceptions
{
    public class ReviewAlreadyExistsException : Exception
    {
        public ReviewAlreadyExistsException()
            : base("You have already reviewed this tour.")
        {
        }
    }
}