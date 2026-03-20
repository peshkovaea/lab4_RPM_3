
using System;
using System.Threading.Tasks;

namespace lab4_RPM
{
    class Program
    {
        static void Main(string[] args)
        {
           
            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;

            Console.WriteLine("Проверка Singleton:");
            Console.WriteLine($"registry1 и registry2 - один объект? {ReferenceEquals(registry1, registry2)}");
            Console.WriteLine($"HashCode registry1: {registry1.GetHashCode()}");
            Console.WriteLine($"HashCode registry2: {registry2.GetHashCode()}");

            
            registry1.DisplayAllPrototypes();

           
            Console.WriteLine("\nПОЛУЧАЕМ ПРОТОТИП 'gaming' И МОДИФИЦИРУЕМ");
            Computer gamingPC = registry1.GetPrototype("gaming");

            Console.WriteLine("До модификации (копия):");
            gamingPC.Display();

            gamingPC.CPU = "AMD Ryzen 9 7950X3D (разогнанный)";
            gamingPC.RAM = 64;
            gamingPC.AdditionalComponents.Add("Дополнительный SSD 2TB");
            gamingPC.AdditionalComponents.Add("Водяное охлаждение");

            Console.WriteLine("После модификации (копия):");
            gamingPC.Display();

            Console.WriteLine("\nПОВТОРНЫЙ ЗАПРОС ПРОТОТИПА 'gaming'");
            Computer gamingPCCopy2 = registry1.GetPrototype("gaming");
            Console.WriteLine("Прототип из реестра (оригинал не изменился!):");
            gamingPCCopy2.Display();

            registry1.DisplayPrototype("gaming");

            Console.WriteLine("\n ПРОВЕРКА ПОТОКОБЕЗОПАСНОСТИ");
            Console.WriteLine("Запуск 5 параллельных задач, обращающихся к Instance...");

            Parallel.For(0, 5, i =>
            {
                var reg = PrototypeRegistry.Instance;
                Console.WriteLine($"Поток {i} получил реестр: {reg.GetHashCode()}");
            });

            Console.WriteLine("\n РАБОТА С ДРУГИМИ ПРОТОТИПАМИ");
            Computer officePC = registry1.GetPrototype("office");
            Console.WriteLine("Офисный ПК (копия):");
            officePC.Display();

            officePC.AdditionalComponents.Add("Принтер");
            Console.WriteLine("Офисный ПК после добавления принтера (копия):");
            officePC.Display();

            Console.WriteLine("Оригинал офисного ПК в реестре:");
            registry1.DisplayPrototype("office");

        }
    }
}