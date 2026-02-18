using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSmartHomeLib
{
    public class DeviceGroup
    {
        private List<SmartDevice> devices = new List<SmartDevice>();
        public void AddDevice(SmartDevice device)
        {
            if (device == null)
            {
                throw new ArgumentNullException(nameof(device), "Device cannot be null.");
            }
            foreach (var dev in devices)
            {
                if (dev.DeviceId == device.DeviceId)
                {
                    throw new ArgumentException("A Device with ID {device.DeviceId} already exists in the group.");
                }
            }
            devices.Add(device);
        }
        public void TurnOffAll()
        {
            foreach (var device in devices)
            {
                device.TurnOff();
            }
        }
        public void PrintStatus()
        {
            foreach (var device in devices)
            {
                Console.WriteLine(device.GetStatus());
            }
        }
    }
}
