namespace Clinecal_Managment.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode { get; set; }

        public AppException(string message, int statusCode) : base(message) 
        {
            StatusCode = statusCode;
        }
        public AppException(string message ,int statusCode , Exception exception) : base(message,exception) 
        {
            StatusCode = statusCode;
        }
    }
}
