namespace MyMvcApp.MyLogging
{
    public class LogToFile:IMyLogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Log To File");
        }
    }
}