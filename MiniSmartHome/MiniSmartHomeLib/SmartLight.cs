using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSmartHomeLib
{
    public class SmartLight : SmartDevice
    {
        private int Brightness;

        public SmartLight(string deviceId, string name) : base(deviceId, name)
        {
            Brightness = 0;
        }
        public void SetBrightness(int value)
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Brightness must be between 0 and 100.");
            }
            if (!Power.IsOnline)
            {
                throw new InvalidOperationException("Cannot set brightness when the light is offline.");
            }
            Brightness = value;
        }
        public override string GetStatus()
        {
            return "SmartLight: " + Name + " (ID: " + DeviceId + ") - " + (Power.IsOnline ? "Online" : "Offline") + ", " + (Power.IsPoweredOn ? "On" : "Off") + ", Brightness: " + Brightness + "%";
        }
    }
}
