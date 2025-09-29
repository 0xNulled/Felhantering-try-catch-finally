namespace Program
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello World!");
            StreamReader streamReader = null;

            try
            {
                streamReader = new StreamReader("test.txt");
                string content = streamReader.ReadToEnd();
                Console.WriteLine($"Filinehåll: \n{content}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ett fel uppstod: {ex.Message}");
            }
            finally
            {
                if (streamReader != null)
                {
                    streamReader.Close();
                    Console.WriteLine("Filen har stängts i finally blocket");
                }
            }
        }
    }
}