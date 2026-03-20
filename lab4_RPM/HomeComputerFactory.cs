using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_RPM
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i5-13400")
                .WithRAM(16)
                .WithGPU("NVIDIA GTX 1660")
                .WithComponent("Wi-Fi адаптер")
                .WithComponent("Bluetooth")
                .Build();
        }
    }
}
