using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LINQBasicDemo
{
    internal class Heater
    {
        private int Id;
        public string Room;
        public double Temperature;
        public bool IsOn;

        public Heater(int id, string room, double temperature, bool isOn)
        {
            Id = id;
            Room = room;
            Temperature = temperature;
            IsOn = isOn;
        }
    }
}
