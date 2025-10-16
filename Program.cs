using System;

public class Program
{
    // PRECONDITION: The user is prompted to input an amount in euros.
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
    // POSTCONDITION: 'dollars' contains the converted amount, and it is displayed.

}