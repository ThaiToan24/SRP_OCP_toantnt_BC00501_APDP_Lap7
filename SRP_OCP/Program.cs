namespace SRP_OCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape square = new Shape (new Square(5));
            Console.WriteLine($"Shape: {square.ShapeName}, Area: {square.Area()}");
            Shape circle = new Shape (new Circle(3));
            Console.WriteLine($"Shape: {circle.ShapeName}, Area: {circle.Area()}");
            Shape rectangle = new Shape (new Rectangle(4, 6));
            Console.WriteLine($"Shape: {rectangle.ShapeName}, Area: {rectangle.Area()}");
            ILogger fileLogger = new FileLogger();
            ILogger databaseLogger = new DatabaseLogger();

            Logger fileLoggerClient = new Logger(fileLogger);
            Logger databaseLoggerClient = new Logger(databaseLogger);

            fileLoggerClient.Log("This is a log message to a file.");
            databaseLoggerClient.Log("This is a log message to a database.");

            PaymentGateway paypalGateway = new PaymentGateway(new PayPalPayment());
            paypalGateway.MakePayment(100.00m);
        }
    }
}
