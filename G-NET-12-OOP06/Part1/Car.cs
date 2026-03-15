using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP06.Part1
{
    internal class Car : Vehicle
    {
        public override void Start() => Console.WriteLine("Car: engine started by igniting fuel.");
        public override void Stop() => Console.WriteLine("Car: engine stopped by cutting fuel.");
    }
}
