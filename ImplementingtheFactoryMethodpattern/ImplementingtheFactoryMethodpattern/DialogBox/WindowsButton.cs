using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementingtheFactoryMethodpattern.DialogBox
{
    public class WindowsButton : IButton
    {
        public string GetName()
        {
            return "Windows Button";
        }
    }
}
