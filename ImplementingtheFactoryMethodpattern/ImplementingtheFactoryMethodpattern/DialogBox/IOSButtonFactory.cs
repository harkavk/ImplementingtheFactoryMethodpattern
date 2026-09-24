using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementingtheFactoryMethodpattern.DialogBox
{
    public class IOSButtonFactory : DialogBox
    {
        public override IButton CreateButton()
        {
            return new IOSButton();
        }
    }
}
