using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public static class WinCmd
    {
        public static void RunNetworkAdapterWindow()
        {
            try
            {
                System.Diagnostics.Process.Start( @"C:\Windows\System32\ncpa.cpl" );
            }
            catch
            {

            }
        }
    }
}
