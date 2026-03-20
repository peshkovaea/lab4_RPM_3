using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_RPM
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

       
        private readonly Dictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            Console.WriteLine("Инициализация реестра прототипов (вызывается 1 раз)");
            _prototypes = new Dictionary<string, Computer>();

           
            _prototypes["office"] = new OfficeComputerFactory().Create();
            _prototypes["gaming"] = new GamingComputerFactory().Create();
            _prototypes["home"] = new HomeComputerFactory().Create();

            _prototypes["workstation"] = new ComputerBuilder()
                .WithCPU("AMD Ryzen Threadripper")
                .WithRAM(128)
                .WithGPU("NVIDIA RTX A6000")
                .WithComponent("ECC RAM")
                .WithComponent("10Gb Ethernet")
                .Build();
        }

        public static PrototypeRegistry Instance => _instance.Value;
        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var prototype))
            {
                return prototype.DeepCopy();
            }
            throw new KeyNotFoundException($"Прототип с ключом '{key}' не найден");
        }

        public void DisplayAllPrototypes()
        {
            Console.WriteLine("\n ОРИГИНАЛЫ в реестре (неизменяемые)");
            foreach (var kvp in _prototypes)
            {
                Console.Write($"[{kvp.Key}] ");
                kvp.Value.Display();
            }
        }

        public void DisplayPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var prototype))
            {
                Console.Write($"Оригинал [{key}]: ");
                prototype.Display();
            }
        }
    }
}
