using System;
using System.Collections.Generic;
using System.Text;

namespace lab5.modules
{
    internal class Log : Button, ModuleIF
    {
        public void calculate()
        {
            Form1.CurrentValue = Math.Log(Form1.CurrentValue);
        }
    }
}
