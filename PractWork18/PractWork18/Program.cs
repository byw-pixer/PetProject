class program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Тестирование 8-битного сумматора");

        byte op1 = 127;
        byte op2 = 1;

        byte result = (byte)(op1 + op2);

        Console.WriteLine($"{op1} + {op2} = {result} "); 
        Console.WriteLine($"Двоичный вид: {Convert.ToString(op1,2).PadLeft(8,'0')} + {Convert.ToString(op2,2).PadLeft(8,'0')} = {Convert.ToString(result,2).PadLeft(8,'0')}");

        Console.ReadKey();
    }
}