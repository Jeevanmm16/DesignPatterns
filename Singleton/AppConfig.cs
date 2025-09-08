using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public sealed class AppConfig
    {
        private static readonly Lazy<AppConfig>  instance = new Lazy<AppConfig>(() => new AppConfig());
      //  public static int count;

        public static AppConfig Instance 
        { 
            get
            { 
                return instance.Value; 
            } 
        }
        // Property: App Name
        public string AppName 
        {

              get; private set; 
        }

        // Private constructor prevents "new"
        private AppConfig()
        {
           // count++;
            AppName = "Costrategix Portal";
        }

    }
}
