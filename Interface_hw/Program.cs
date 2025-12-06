using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_hw
{
    class Program
    {
        static void Main(string[] args)
        {
            //     1


            IRemoteControl tv = new TvRemoteControl();
            tv.TurnOn();
            tv.SetChannnel(7);
            tv.TurnOff();
            
            IRemoteControl radio = new RadioRemoteControl();
            radio.TurnOn();
            radio.SetChannnel(102);
            radio.TurnOff();



            //     2


            IValidator emailValidator = new EmailValidator();
            Console.WriteLine(emailValidator.Validate("admin@gmail.com"));
            Console.WriteLine(emailValidator.Validate("admingmailcom"));

            IValidator passwordValidator = new PasswordValidator();
            Console.WriteLine(passwordValidator.Validate("Abc123"));
            Console.WriteLine(passwordValidator.Validate("a#c123"));

        }
    }
}
