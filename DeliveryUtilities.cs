namespace SmartDeliverySystem
{
    #region 7 - Static Class
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=', int length = 42)
        {
            Console.WriteLine(new string(symbol, length));
        }

        // Prints a framed title (default: the system title)
        public static void PrintSystemTitle(string title = "Smart Delivery Management System", char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }
    #endregion
}
