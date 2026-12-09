using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using TsmReference;

namespace LgitClient
{
    public interface IBCR
    {
        event TEvent<string> BarcodeChanged;
        event TEvent<bool> ConnectedChanged;
        event TEvent<bool> BCRUsedChanged;

        Point   StateViewLocation { get; }

        bool    BCRUSed { get; }

        void Start();

        void Stop();

        void Dispose();

        void ShowDialog_Settings();

        void SetSMEMA(bool on);

        void SetTrigger(bool on);
    }
}
