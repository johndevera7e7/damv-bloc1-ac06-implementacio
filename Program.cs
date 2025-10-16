using System;

public class Program
{
    public static void Main()
    {
        const string MSG_INPUT1 = "Enter temperature in Celsius: ";
        const string MSG_RESULT = "Temperature in Kelvin ";
        float celsius = 0;
        float kelvin = 0;

        Console.WriteLine(MSG_INPUT1);
        celsius = float.Parse(Console.ReadLine());
        kelvin = celsius + 273.15f;
        Console.WriteLine(MSG_RESULT + kelvin);
    }
}