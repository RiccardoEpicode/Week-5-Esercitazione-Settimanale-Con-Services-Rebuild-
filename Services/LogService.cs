namespace Library.Services
{
    public class LogService
    {
        //CONSTRUCTOR
        public LogService() 
        {

        }
        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}");
        }
    }
}
