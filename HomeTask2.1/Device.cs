using System;
using System.Collections.Generic;
using System.Text;

namespace HomeTask2._1
{
    internal class Device
    {
        public string Brand;
        public string Model;
        public int ScreenSize;
        public int BatteryLevel;
        public int Price;
        public int SalePrice;
        public int DiscountPercentage;
        public int SaleCount;

        public void MetodlarCalculateProfit()
        {
            int profit = SalePrice - Price;
            Console.WriteLine($"Profit: {profit}");
        }

        public void DisplayBatteryLevel()
        {
            Console.WriteLine($"Battery Level: {BatteryLevel}%");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Brand: {Brand} Model: {Model} Screen Size: {ScreenSize}");
        }

    }
}
