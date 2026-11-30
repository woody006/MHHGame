namespace DGame
{
    public class ResourceLogger : YooAsset.ILogger
    {
        public void Log(string message)
        {
            DLogger.Info(message);
        }

        public void LogWarning(string message)
        {
            DLogger.Warning(message);
        }

        public void LogError(string message)
        {
            DLogger.Error(message);
        }

        public void LogException(System.Exception exception)
        {
            DLogger.Fatal(exception.Message);
        }
    }
}
