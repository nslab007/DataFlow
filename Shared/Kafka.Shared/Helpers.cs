using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kafka.Shared
{
    public static class Helpers
    {
        public static bool IsClassAndNotString<T>()
        {
            if (typeof(T).IsClass && typeof(T) != typeof(string))
            {
                return true;
            }
            return false;
        }
    }
}
