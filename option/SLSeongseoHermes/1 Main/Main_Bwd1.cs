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
        #region Bwd1

        private void DisposeBwd1()
        {
            if (_bwd1 != null)
            {
                _bwd1.Stop();
                _bwd1.Dispose();
                _bwd1 = null;
            }
        }
        
        private void InitializeBwd1()
        {
            if (_bwd1 == null)
            {
                _bwd1 = new HermesBwdSL(_rf, 1, "Settings\\HermesBwd1.ini"/*, "HermesBwd1"*/);
                _bwd1.CommandReceived += _bwd1_CommandReceived;
                _bwd1.ConnectedChanged += _bwd1_ConnectedChanged;
                _bwd1.BwdMachineReadyChanged += _bwd1_BwdMachineReadyChanged;
            }
        }

        private void _bwd1_BwdMachineReadyChanged(object s, bool ready)
        {
            uiFormHermesStatus.UpdateMachineReady(true, false, ready);
            _fwd1.ChangeBwdMachineReady(ready);
        }

        private void _bwd1_ConnectedChanged(object s, bool connected)
        {
            uiFormHermesStatus.UpdateConnection(true, false, connected);
        }

        private void _bwd1_CommandReceived(object s, Command cmd)
        {
            if(cmd.CommandNo == (int)CMD.LockInputConveyor)
            {
                // 뒷 장비에서 투입 차단을 요청함.
                _fwd1.ChangeBwdMachineReady(false);
            }
            else if(cmd.CommandNo == (int)CMD.UnlockInputConveyor)
            {
                // 뒷 장비에서 투입 차단 해제를 요청함.
                _fwd1.ChangeBwdMachineReady(true && _bwd1.IsBwdMachineReady);
            }
            else if(cmd.CommandNo == (int)CMD.RequestPause)
            {
                _fwd1.ChangeBwdMachineReady(false);
            }
            else if(cmd.CommandNo == (int)CMD.ResumeOperation)
            {
                _fwd1.ChangeBwdMachineReady(true && _bwd1.IsBwdMachineReady);
            }
        }

        #endregion

        #region Bwd2

        private void DisposeBwd2()
        {
            if (_bwd2 != null)
            {
                _bwd2.Stop();
                _bwd2.Dispose();
                _bwd2 = null;
            }
        }
        private void InitializeBwd2()
        {
            if (_bwd2 == null)
            {
                _bwd2 = new HermesBwdSL(_rf, 2, "Settings\\HermesBwd2.ini"/*, "HermesBwd2"*/);
                _bwd2.CommandReceived += _bwd2_CommandReceived;
                _bwd2.ConnectedChanged += _bwd2_ConnectedChanged;
                _bwd2.BwdMachineReadyChanged += _bwd2_BwdMachineReadyChanged;
            }
        }

        private void _bwd2_BwdMachineReadyChanged(object s, bool ready)
        {
            uiFormHermesStatus.UpdateMachineReady(false, false, ready);
            _fwd2.ChangeBwdMachineReady(ready);
        }

        private void _bwd2_ConnectedChanged(object s, bool connected)
        {
            uiFormHermesStatus.UpdateConnection(false, false, connected);
        }

        private void _bwd2_CommandReceived(object s, Command cmd)
        {
            if (cmd.CommandNo == (int)CMD.LockInputConveyor)
            {
                _fwd2.ChangeBwdMachineReady(false);
            }
            else if (cmd.CommandNo == (int)CMD.UnlockInputConveyor)
            {
                _fwd2.ChangeBwdMachineReady(true && _bwd2.IsBwdMachineReady);
            }
            else if (cmd.CommandNo == (int)CMD.RequestPause)
            {
                _fwd2.ChangeBwdMachineReady(false);
            }
            else if (cmd.CommandNo == (int)CMD.ResumeOperation)
            {
                _fwd2.ChangeBwdMachineReady(true && _bwd2.IsBwdMachineReady);
            }
        }


        #endregion


    }
}
