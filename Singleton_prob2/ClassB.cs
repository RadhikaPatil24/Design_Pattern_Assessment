using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton_prob2
{
    public class ClassB
    {
        public void PrintAppName()
        {
            Console.WriteLine("App Name: " + AppConfig.Instance.AppName);
        }
    }
}
