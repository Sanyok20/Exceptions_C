namespace Practical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter string of symbols from 0 to 9 : ");
                string str = Console.ReadLine()!;
                int num = int.Parse(str);
                Console.WriteLine($"Number = {num}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid format");
            }
            catch(OverflowException)
            {
                Console.WriteLine("Too large number or too small");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            
            Console.WriteLine("---------------------------------------------");


            try
            {
                Console.Write("Enter math expression like 3*2*1*4 : ");
                string input_str = Console.ReadLine()!;
                string[] numbers = input_str.Split('*');
                int res = 1;
                foreach(string num in numbers)
                {
                    res *= int.Parse(num);
                }
                Console.WriteLine($"Res = {res}");
            }
            catch(FormatException)
            {
                Console.WriteLine("Invalid format");
            }
            catch(OverflowException)
            {
                Console.WriteLine("Too large number");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
