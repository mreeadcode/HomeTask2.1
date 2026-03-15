using HomeTask2._1;

class Program
{
       static void Main(string[] args)
    {
        Device device1 = new Device
        {
            Brand = "Apple",
            Model = "iPhone 14 Pro Max",
            ScreenSize = 6,
            BatteryLevel = 100,
            Price = 1200,
            SalePrice = 1000,
            DiscountPercentage = 20,
            SaleCount = 50
        };

        Laptop device2 = new Laptop
        {
            Brand = "Dell",
            Model = "XPS 15",
            ScreenSize = 15,
            BatteryLevel = 80,
            Price = 1500,
            SalePrice = 1200,
            DiscountPercentage = 20,
            SaleCount = 30
        };

        Phone device3 = new Phone
        {
            Brand = "Samsung",
            Model = "Galaxy S21",
            ScreenSize = 6,
            BatteryLevel = 90,
            Price = 900,
            SalePrice = 750,
            DiscountPercentage = 16,
            SaleCount = 40
        };

        device1.MetodlarCalculateProfit();
        device1.DisplayBatteryLevel();
        device1.DisplayDetails();
    }

}