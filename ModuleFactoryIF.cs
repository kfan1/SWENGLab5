using System;
using System.Collections.Generic;
using System.Text;

namespace lab5
{
    internal interface ModuleFactoryIF
    {
        public ModuleIF createModule(string module);
    }
}
