using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton_prob2
{
    public sealed class AppConfig
    {
        private static readonly AppConfig instance = new AppConfig();
        public string AppName { get; private set; }

        // Private constructor so no one can create new instance
        private AppConfig()
        {
            AppName = "Costrategix Portal";
        }

        // Global access point
        public static AppConfig Instance
        {
            get { return instance; }
        }
    }
}
