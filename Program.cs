using System;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    // PRECONDITION: The user is prompted to input a value.
    public static void Main()
    {
        const string MSG_INPUT = "Enter a value to check if it's a natural number:";
        string MSG_RESULT;
        int value;
        bool isNatural;
        bool isInteger;

        Console.WriteLine(MSG_INPUT);
        isInteger = Int32.TryParse(Console.ReadLine(),out value);

        if (isInteger)
        {
            isNatural = value >= 0;
            if (isNatural)
            {
                isNatural = true;
                MSG_RESULT = (value + " is a natural number.");
            }
            else
            {
                isNatural = false;
                MSG_RESULT = (value + " is not a natural number.");
            }

        }
        else
        {
            MSG_RESULT = ("El valor intoduït no és correcte.");

        }
        Console.WriteLine(MSG_RESULT);
   
        

    }
    //POSTCONDITION: The program checks if the value is a natural number or not.
}