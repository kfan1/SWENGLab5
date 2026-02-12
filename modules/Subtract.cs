using System;
using System.Collections.Generic;
using System.Text;

namespace lab5.modules
{
    internal class Subtract : Button, ModuleIF
    {
        public void calculate()
        {
            using (var dlg = new InputDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Form1.CurrentValue = Form1.CurrentValue - double.Parse(dlg.InputValue);
                }
            }
        }
    }
}
