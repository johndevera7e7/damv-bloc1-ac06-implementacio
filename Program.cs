using System;

public class Program
{
    public static void Main()
    {
        const string MSG_INPUT = "Enter amount in euros: ";
        const string MSG_RESULT = "Amount in dollars: ";
        const float EXCHANGE_RATE = 1.12f;
        float euros = 0;
        float dollars = 0;

        Console.WriteLine(MSG_INPUT);
        euros = float.Parse(Console.ReadLine());
        dollars = euros * EXCHANGE_RATE;
        Console.WriteLine(MSG_RESULT + dollars);
    }
}