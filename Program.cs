using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("input Bill total: ");
        double bill = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter tip percentage: (e.g., 20 for 20%): ");
        double tipPercentage = Convert.ToDouble(Console.ReadLine());

        //Converting tip percentage to decimal fraction 
        double tipamount = tipPercentage / 100;

        //calculate
        double tiptotal = bill * tipamount;

        double grandtotal = bill + tipamount; //print grand total

        Console.WriteLine($"\nBill: {bill:C}");
        Console.WriteLine($"Tip rate: {tipamount:C}");
        Console.WriteLine($"Tipamount: {tiptotal:C}");
        Console.WriteLine($"Grand total: {grandtotal:C}");

    }
}

