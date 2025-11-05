using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MixMixer.Helper
{
    public static class DragDropHelper
    {
        private static ListBox? sourceListBox;

        public static void SetSourceListBox(ListBox listBox)
        {
            sourceListBox = listBox;
        }

        public static ListBox GetSourceListBox()
        {
            if (sourceListBox == null)
            {
                throw new InvalidOperationException("Source ListBox is not set.");
            }
            return sourceListBox;
        }
    }
}
