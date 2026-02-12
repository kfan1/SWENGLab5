using lab5.modules;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace lab5
{
    internal class ModuleFactory : ModuleFactoryIF
    {
        public ModuleIF createModule(string module)
        {
            Type t = Type.GetType("lab5.modules." + module);
            object instance = Activator.CreateInstance(t);
            return (ModuleIF)instance;
        }
    }
}
