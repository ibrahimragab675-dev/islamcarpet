using System.Numerics;

Console.WriteLine(" Islam's Carpet Cleaning service ");
Console.WriteLine(" charges: ");
Console.WriteLine(" $250 per small carpet ");
Console.WriteLine(" $350 per large carpet ");
Console.WriteLine(" sales tax rate is 14% ");
Console.WriteLine("please enter the number of small carpet");
int? numberofsmallcarpet = Convert.ToInt16(Console.ReadLine());
Console.WriteLine("please enter the number of large carpet");
int? numberoflarecarpet = Convert.ToInt16(Console.ReadLine());
Console.WriteLine($"price per small carpets :   {numberofsmallcarpet*250} ");
Console.WriteLine($"price per large carpets :   {numberoflarecarpet * 350}");
Console.WriteLine($"Cost : {numberofsmallcarpet*250+numberoflarecarpet*350}");
Console.WriteLine($"Tax  :{(numberofsmallcarpet * 250 + numberoflarecarpet * 350)*.14}");
Console.WriteLine("==========================================================================");
Console.WriteLine($"Total Estimate : {numberofsmallcarpet * 250 + numberoflarecarpet * 350 + (numberofsmallcarpet * 250 + numberoflarecarpet * 350) * .14} ");
Console.WriteLine("This Estimate is valid for 30 days ");




