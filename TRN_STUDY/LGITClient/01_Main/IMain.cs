using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitClient
{
    public interface IMain
    {
        Form This { get; }

        // 260622 jdh
        void SetSvValue(SvidPs svid, string value);

        // 260622 jdh
        void SetSvValue(SvidFs svid, string value);

        void StartECChangedByOperator();

        void RestartGemSocket();

        void RestartBCR();

        void ShowDialog_BcrSettings(BCRTYPE bcrType);

        void InitializeGemSocket();

        void DisposeGemSocket();
    }
}
