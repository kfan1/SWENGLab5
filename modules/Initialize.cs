using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace lab5.modules
{
    internal class Initialize : Button, ModuleIF
    {
        public void calculate()
        {
           using (var dlg = new InputDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Form1.CurrentValue = double.Parse(dlg.InputValue);
                }
            }
        }
    }
}
