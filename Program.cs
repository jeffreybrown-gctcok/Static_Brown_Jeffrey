namespace Static_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //call methods from Calculate
            Console.WriteLine($"Integer Operations: \n Add: (4,5) = {Calculate.Add(4,5)} \n Subtract: (9,7) = {Calculate.Subtract(9,7)} \n Multiply: (2,5) = {Calculate.Multiply(2,5)} \n Divide: (6,3) = {Calculate.Divide(6,3)}");
            Console.WriteLine($"Float Operations: \n Add: (4.3f, 5.8f) = {Calculate.Add(4.3f, 5.8f)} \n Subtract: (9.1f, 7.3f) = {Calculate.Subtract(9.1f, 7.3f)} \n Multiply: (2.2f, 5.9f) = {Calculate.Multiply(2.2f, 5.9f)} \n Divide: (6.7f, 3.5f) = {Calculate.Divide(6.7f, 3.5f)}");
        }
    }
}
