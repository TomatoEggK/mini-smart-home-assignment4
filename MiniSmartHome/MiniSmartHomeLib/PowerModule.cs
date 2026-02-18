using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSmartHomeLib
{
    public class PowerModule
    {
        public bool IsOnline { get; private set; }
        public bool IsPoweredOn { get; private set; }
        public void SetOnline(bool online)
        {
            IsOnline = online;
        }
        public void TurnOn()
        {
            if (!IsOnline)
            {
                throw new InvalidOperationException("Cannot turn on the power module when it is offline.");
            }
            IsPoweredOn = true;
        }
        public void TurnOff()
        {
            IsPoweredOn = false;
        }
    }
}
