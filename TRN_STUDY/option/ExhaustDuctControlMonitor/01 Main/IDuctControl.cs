using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExhaustDuctControl
{
    public interface IExhaustDuctControlMain
    {
        void WritePressureUcl(int id, decimal value);
        void WritePressureLcl(int id, decimal value);

        void WriteDuctOpeningDegreeSv(int id, decimal value);
        void WriteDuctStartSpeed(int id, decimal value);
        void WriteDuctMaxSpeed(int id, decimal value);
        void WriteDuctAccelerationTime(int id, decimal value);
        void WriteDuctDecelerationTime(int id, decimal value);

        //void WriteResetAll(int id);
        //void WriteEmergencyStop(int id);
        void WriteReturnOrigin(int id);
        void WriteResetAlarm(int id);
    }
}
