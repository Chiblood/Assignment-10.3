using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Data
{
    // Static class to hold a shared instance of CarContext
    // Globally accessible throughout the application (instantiate in the main method)
    internal class Records
    {
        public static CarContext context;
    }
}
