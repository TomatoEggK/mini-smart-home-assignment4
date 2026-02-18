using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSmartHomeLib
{
    public abstract class SmartDevice
    {
        public string DeviceId { get; }
        public string Name { get; private set; }
        public PowerModule Power { get; }
        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new ArgumentException("Device name cannot be null or whitespace.", nameof(newName));
            }

            Name = newName;
        }
        public virtual void SetOnline(bool online)
        {
            Power.SetOnline(online);
        }
        public virtual void TurnOn()
        {
            Power.TurnOn();
        }
        public virtual void TurnOff()
        {
            Power.TurnOff();
        }
        public abstract string GetStatus();
        protected SmartDevice(string deviceId, string name)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                throw new ArgumentException("Device ID cannot be null or whitespace.", nameof(deviceId));
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Device name cannot be null or whitespace.", nameof(name));
            }
            DeviceId = deviceId;
            Name = name;
            Power = new PowerModule();
        }
    }
}
