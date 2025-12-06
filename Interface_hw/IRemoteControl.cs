using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_hw
{
    interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannnel(int channel);
    }

    class TvRemoteControl : IRemoteControl
    {
        public void SetChannnel(int channel)
        {
            Console.WriteLine($"Телевизор настроен на {channel} канал");
        }

        public void TurnOff()
        {
            Console.WriteLine("Телевизор выключен !");
        }

        public void TurnOn()
        {
            Console.WriteLine("Включён телевизор !");
        }
    }

    class RadioRemoteControl : IRemoteControl
    {
        public void SetChannnel(int channel)
        {
            Console.WriteLine($"Радио настроено на {channel} MHz");
        }

        public void TurnOff()
        {
            Console.WriteLine("Радио выключено !");
        }

        public void TurnOn()
        {
            Console.WriteLine("Радио включено !");
        }
    }
}
