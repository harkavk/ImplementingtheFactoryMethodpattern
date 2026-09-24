using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImplementingtheFactoryMethodpattern.DialogBox;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbPlatform.Items.Add("Windows");
            cmbPlatform.Items.Add("Android");
            cmbPlatform.Items.Add("iOS");

            cmbPlatform.SelectedIndex = 0;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            DialogBox factory;

            switch (cmbPlatform.SelectedItem.ToString())
            {
                case "Windows":
                    factory = new WindowsButtonFactory();
                    break;

                case "Android":
                    factory = new AndroidButtonFactory();
                    break;

                case "iOS":
                    factory = new IOSButtonFactory();
                    break;

                default:
                    return;
            }

            IButton button = factory.CreateButton();

            lblResult.Text = "Результат: " + button.GetName();
        }
    }
}
