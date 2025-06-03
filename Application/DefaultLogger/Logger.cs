namespace Application.DefaultLogger
{
    public static class Logger
    {
        public static string path = @"C:\Users\ADMIN\OneDrive\Desktop\BankNestApp\Application\DefaultLogger\Log.txt";
        public static void Log(string user,string action)
        {
            string logEntry = $"{DateTime.Now} | User: {user} | Action: {action}";
            File.AppendAllText(path,Environment.NewLine+logEntry+Environment.NewLine) ;
        }
    }
}
