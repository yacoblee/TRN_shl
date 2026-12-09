using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HermesLib;
using TsmReference;
using System.Windows.Forms;
using HermesLib.Forms;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SLSeongseoHermes
{
    public partial class HermesMain
    {
        #region FWD1

        private void DisposeFwd1()
        {
            if (_fwd1 != null)
            {
                _fwd1.Stop();
                _fwd1.Dispose();
                _fwd1 = null;
            }
        }

        private void InitializeFwd1()
        {
            if (_fwd1 == null)
            {
                _fwd1 = new HermesFwdSL(_rf, 1, "Settings\\HermesFwd1.ini"/*, "HermesFwd1"*/);
                _fwd1.BoardForecastReceived += _fwd1_BoardForecastReceived;
                _fwd1.CommandReceived += _fwd1_CommandReceived;
                _fwd1.ConnectedChanged += _fwd1_ConnectedChanged;
                _fwd1.MachineReadyChanged += _fwd1_MachineReadyChanged;
                _fwd1.SendBoardAvailableToBwd += _fwd1_SendBoardAvailableToBwd;
            }
        }

        private async void _fwd1_SendBoardAvailableToBwd(object s, BoardAvailable ba)
        {
            // 앞 장비에서 BA가 다른 WORK ORDER ID (JOB NAME)을 보내오면
            // JOB CHANGE 후 안정화가 되면 뒷 장비로 BA를 정보를 보내주고,
            // REVOKE를 5초 후에 보낸다.
            _bwd1?.SendBoardAvailable(ba);
            _bwd2?.SendBoardAvailable(ba);

            await Task.Delay(5000);

            _bwd1?.SendRevokeBoardAvailable();
            _bwd2?.SendRevokeBoardAvailable();
        }

        private void _fwd1_MachineReadyChanged(object s, bool ready)
        {
            uiFormHermesStatus.UpdateMachineReady(true, true, ready);
        }

        private void _fwd1_ConnectedChanged(object s, bool connected)
        {
            uiFormHermesStatus.UpdateConnection(true, true, connected);
        }

        private void _fwd1_CommandReceived(object s, Command cmd)
        {
            if (cmd.CommandNo == (int)CMD.RequestPause)
            {
                _fwd1.ChangeBwdMachineReady(false);
            }
            else if (cmd.CommandNo == (int)CMD.ResumeOperation)
            {
                _fwd1.ChangeBwdMachineReady(true && _bwd1.IsBwdMachineReady);
            }
        }

        private void _fwd1_BoardForecastReceived(object s, BoardForecast data)
        {
            _bwd1?.SendBoardForecast(data);
        }

        #endregion

        #region FWD2

        private void DisposeFwd2()
        {
            if (_fwd2 != null)
            {
                _fwd2.Stop();
                _fwd2.Dispose();
                _fwd2 = null; 
            }
        }

        private void InitializeFwd2()
        {
            if (_fwd2 == null)
            {
                _fwd2 = new HermesFwdSL(_rf, 2, "Settings\\HermesFwd2.ini"/*, "HermesFwd2"*/);
                _fwd2.BoardForecastReceived += _fwd2_BoardForecastReceived;
                _fwd2.CommandReceived += _fwd2_CommandReceived;
                _fwd2.ConnectedChanged += _fwd2_ConnectedChanged;
                _fwd2.MachineReadyChanged += _fwd2_MachineReadyChanged;
                _fwd2.SendBoardAvailableToBwd += _fwd2_SendBoardAvailableToBwd; 
            }
        }

        private async void _fwd2_SendBoardAvailableToBwd(object s, BoardAvailable ba)
        {
            // 앞 장비에서 BA가 다른 WORK ORDER ID (JOB NAME)을 보내오면
            // JOB CHANGE 후 안정화가 되면 뒷 장비로 BA를 정보를 보내주고,
            // REVOKE를 5초 후에 보낸다.
            _bwd1?.SendBoardAvailable(ba);
            _bwd2?.SendBoardAvailable(ba);

            await Task.Delay(5000);

            _bwd1?.SendRevokeBoardAvailable();
            _bwd2?.SendRevokeBoardAvailable();
        }

        private void _fwd2_MachineReadyChanged(object s, bool ready)
        {
            uiFormHermesStatus.UpdateMachineReady(false, true, ready);
        }

        private void _fwd2_ConnectedChanged(object s, bool connected)
        {
            uiFormHermesStatus.UpdateConnection(false, true, connected);
        }

        private void _fwd2_CommandReceived(object s, Command cmd)
        {
            if (cmd.CommandNo == (int)CMD.RequestPause)
            {
                _fwd2.ChangeBwdMachineReady(false);
            }
            else if (cmd.CommandNo == (int)CMD.ResumeOperation)
            {
                _fwd2.ChangeBwdMachineReady(true && _bwd2.IsBwdMachineReady);
            }
        }

        private void _fwd2_BoardForecastReceived(object s, BoardForecast data)
        {
            _bwd2.SendBoardForecast(data);
        }

        #endregion

    }
}
