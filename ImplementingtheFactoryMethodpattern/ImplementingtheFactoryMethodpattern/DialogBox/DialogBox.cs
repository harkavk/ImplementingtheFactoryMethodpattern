using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementingtheFactoryMethodpattern.DialogBox
{
    public abstract class DialogBox
    {
        public abstract IButton CreateButton();

        public void Render()
        {
            IButton button = CreateButton();

            System.Console.WriteLine(
                "Створено: " + button.GetName()
            );
        }
    }
}
