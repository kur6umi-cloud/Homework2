string roomNumber;
string hasCar;

double roomPrice;
double waterUnit;
double electricUnit;

double waterCost = 0;
double electricCost = 0;
double parkingCost = 0;
double totalRent = 0;

Console.WriteLine("Enter room number:");
roomNumber = Console.ReadLine();

Console.WriteLine("Enter room price:");
roomPrice = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter water unit:");
waterUnit = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter electric unit:");
electricUnit = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Does the room have a car parking space? (yes/no)");
hasCar = Console.ReadLine();

if (waterUnit > 0)
{
    waterCost = waterUnit * 15; 
}
else  if (electricUnit > 0)
{
    electricCost = electricUnit * 7;
}

if (hasCar.ToLower() == "yes")
{
    parkingCost = 500;
}
else
{
    parkingCost = 0;
}
var totalRent = roomPrice + waterCost + electricCost + parkingCost;

Console.WriteLine("Room number : " + roomNumber);
Console.WriteLine("Room price : " + roomPrice);
Console.WriteLine("Water cost : " + waterCost);
Console.WriteLine("Electric cost : " + electricCost);
Console.WriteLine("Parking cost : " + parkingCost);
Console.WriteLine("Total rent : " + totalRent);