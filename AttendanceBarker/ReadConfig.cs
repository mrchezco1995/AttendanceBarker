using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AttendanceBarker
{
    internal class ReadConfig
    {
        public static void readConfig()
        {
            IConfiguration config = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddIniFile("config.ini", optional: false, reloadOnChange: true).Build();
            Debug.Write(config["Sample:Hello"]);
        }
    }
}
