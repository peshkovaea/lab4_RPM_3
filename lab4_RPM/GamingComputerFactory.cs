using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_RPM
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Create()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 7800X3D")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4080")
                .WithComponent("Игровая мышь")
                .WithComponent("Механическая клавиатура")
                .WithComponent("RGB подсветка")
                .Build();
        }
    }
}
