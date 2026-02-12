using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab5
{
    public partial class InputDialog : Form
    {
        public string InputValue => textBox1.Text;
        public InputDialog()
        {
            InitializeComponent();
        }
    }
}
