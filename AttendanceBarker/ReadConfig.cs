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
        public string readMySql()
        {
            IConfiguration config = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddIniFile("config.ini", optional: false, reloadOnChange: true).Build();
            string conn =   "Server=" + config["MySQL:Server"] + 
                            ";Port=" + config["MySQL:Port"] +
                            ";Database=" + config["MySQL:Database"] + 
                            ";Uid=" + config["MySQL:UserID"] + 
                            ";Password=" + config["MySQL:Password"] + ";";
            return conn;
        }
    }
}
