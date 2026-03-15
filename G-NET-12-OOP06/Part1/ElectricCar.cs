using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP06.Part1
{
    class ElectricCar : Vehicle
    {
        public override void Start() => Console.WriteLine("ElectricCar: motor started by supplying battery power.");
        public override void Stop() => Console.WriteLine("ElectricCar: motor stopped by disconnecting battery.");
    }
}
