using lab5.modules;
using System;
using System.Diagnostics;

namespace lab5
{
    public partial class Form1 : Form
    {
        private List<ModuleIF> modules = new List<ModuleIF>();
        private ModuleFactoryIF factory = new ModuleFactory();
        private Label label = new Label();
        private static double currentValue = 0;

        public static double CurrentValue { get => currentValue; set
            {
                currentValue = value;
                if (Application.OpenForms["Form1"] is Form1 f) f.updateLabel();
            }
        }

        public Form1()
        {
            InitializeComponent();

            this.createModules();
            for (int i = 0; i < modules.Count; i++)
            {
                int index = i;
                Button moduleButton = (Button)modules[index];
                moduleButton.Text = modules[index].GetType().Name;
                moduleButton.Width = 100;
                moduleButton.Height = 30;
                moduleButton.Left = 40;
                moduleButton.Top = 40 + (index * 40);
                moduleButton.Click += (s, ev) =>
                {
                    modules[index].calculate();
                };
                this.Controls.Add(moduleButton);
            }

            label.Left = 400;
            label.Top = 40;
            label.AutoSize = true;
            label.Font = new Font(label.Font.FontFamily, 24, FontStyle.Bold);
            this.Controls.Add(label);
            this.updateLabel();
        }

        private void createModules()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, @"../../../"));
            string fullPath = Path.Combine(projectRoot, "modules.txt");
            StreamReader reader = File.OpenText(fullPath);
            string line = reader.ReadLine();
            int i = 0;
            while (line != null)
            {
                ModuleIF module = factory.createModule(line);
                modules.Add(module);
                line = reader.ReadLine();
            }
            reader.Close();
        }

        private void updateLabel()
        {
            label.Text = Math.Round(CurrentValue, 2).ToString();
        }
    }
}
