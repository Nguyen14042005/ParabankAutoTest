using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace ParabankAutoTest.Utilities
{
    internal class JsonHelper
    {
        public static dynamic ReadJson(string path)
        {
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject(json);
        }
    }
}
