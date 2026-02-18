using MiniSmartHomeLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSmartHomeConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Mini Smart Home Console!");

            var g1 = new DeviceGroup();
            var l1 = new SmartLight("L1","Living Room Light");
            g1.AddDevice(l1);

            try
            {
                l1.TurnOn();
            }

            catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
            }

            l1.Rename("Living Room Main Light");
            l1.SetOnline(true);
            l1.TurnOn();
            l1.SetBrightness(50);

            g1.PrintStatus();

            g1.TurnOffAll();
        }
    }
}
