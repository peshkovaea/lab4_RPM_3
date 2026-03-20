using System;
using System.Collections.Generic;

namespace lab4_RPM
{
    public class Computer : ICloneable
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; }

        public Computer()
        {
            AdditionalComponents = new List<string>();
        }

        // Приватный конструктор для глубокого копирования
        private Computer(string cpu, int ram, string gpu, List<string> components)
        {
            CPU = cpu;
            RAM = ram;
            GPU = gpu;
            AdditionalComponents = new List<string>(components);
        }

        public void Display()
        {
            Console.WriteLine($"CPU: {CPU}");
            Console.WriteLine($"RAM: {RAM} ГБ");
            Console.WriteLine($"GPU: {GPU}");
            Console.WriteLine("Доп. компоненты: " +
                (AdditionalComponents.Count > 0 ? string.Join(", ", AdditionalComponents) : "нет"));
            Console.WriteLine(new string('-', 30));
        }

        // Поверхностное копирование
        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        // Глубокое копирование
        public Computer DeepCopy()
        {
            return new Computer(this.CPU, this.RAM, this.GPU, this.AdditionalComponents);
        }

        public object Clone()
        {
            return DeepCopy();
        }
    }
}