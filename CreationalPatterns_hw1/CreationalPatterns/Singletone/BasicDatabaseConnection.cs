namespace CreationalPatterns.Singletone
{
    public sealed class BasicDatabaseConnection
    {
        private static BasicDatabaseConnection? _instance;
        private bool _connected;

        private BasicDatabaseConnection()
        {
        }

        public static BasicDatabaseConnection GetInstance()
        {
            _instance ??= new BasicDatabaseConnection();

            return _instance;
        }

        public void Connect()
        {
            if (!_connected)
            {
                _connected = true;
                Console.WriteLine("Connected to the database");
                return;
            }

            Console.WriteLine("Connection is already active");
        }
    }
}
