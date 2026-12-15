using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace TsmReference
{
    public class TMessageBox
    {
        delegate int HookProc( int code, IntPtr wParam, IntPtr lParam );

        #region DLL import
        [DllImport( "user32.dll", SetLastError = true )]
        static extern IntPtr SetWindowsHookEx( int hook, HookProc callback, IntPtr hMod, uint dwThreadId );

        [DllImport( "user32.dll" )]
        static extern bool UnhookWindowsHookEx( IntPtr hhk );

        [DllImport( "user32.dll" )]
        static extern int CallNextHookEx( IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam );

        [DllImport( "user32.dll" )]
        static extern IntPtr GetDlgItem( IntPtr hDlg, DialogResult nIDDlgItem );

        [DllImport( "user32.dll" )]
        static extern bool SetDlgItemText( IntPtr hDlg, DialogResult nIDDlgItem, string lpString );

        [DllImport( "kernel32.dll" )]
        static extern uint GetCurrentThreadId();

        [DllImport( "user32.dll", EntryPoint = "SetWindowTextW", CharSet = CharSet.Unicode )]
        private static extern bool SetWindowText( IntPtr hWnd, string lpString ); 
        #endregion

        static IntPtr g_hHook;
        static string _B1;
        static string _B2;
        static string _B3;

        static int HookWndProc( int nCode, IntPtr wParam, IntPtr lParam )
        {
            if( nCode == 5 )
            {

                var hChildWnd = wParam;

                var hB1_1 = GetDlgItem( hChildWnd, DialogResult.OK );
                if( hB1_1 != IntPtr.Zero )
                    SetWindowText( hB1_1, _B1 );

                var hB1_2 = GetDlgItem( hChildWnd, DialogResult.Yes );
                if( hB1_2 != IntPtr.Zero )
                    SetWindowText( hB1_2, _B1 );

                var hB2 = GetDlgItem( hChildWnd, DialogResult.No );
                if( hB2 != IntPtr.Zero )
                    SetWindowText( hB2, _B2 );

                var hB3 = GetDlgItem( hChildWnd, DialogResult.Cancel );
                if( hB3 != IntPtr.Zero )
                    SetWindowText( hB3, _B3 );

                UnhookWindowsHookEx( g_hHook );
            }
            else
            {
                CallNextHookEx( g_hHook, nCode, wParam, lParam );
            }

            return 0;
        }

        // -----

        public static DialogResult Show1Btn( IWin32Window owner, string text, string caption, MessageBoxIcon icon, string B1 = "OK" )
        {
            _B1 = B1;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( owner, text, caption, MessageBoxButtons.OK, icon );
        }

        public static DialogResult Show2Btn( IWin32Window owner, string text, string caption, MessageBoxIcon icon, string B1 = "Yes", string B2 = "No" )
        {
            _B1 = B1;
            _B2 = B2;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( owner, text, caption, MessageBoxButtons.YesNo, icon );
        }

        public static DialogResult Show3Btn( IWin32Window owner, string text, string caption, MessageBoxIcon icon, string B1 = "Yes", string B2 = "No", string B3 = "Cancel" )
        {
            _B1 = B1;
            _B2 = B2;
            _B3 = B3;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( text, caption, MessageBoxButtons.YesNoCancel, icon );
        }

        public static DialogResult Show1Btn( string text, string caption, MessageBoxIcon icon, string B1 = "OK" )
        {
            _B1 = B1;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( text, caption, MessageBoxButtons.OK, icon );
        }

        public static DialogResult Show2Btn( string text, string caption, MessageBoxIcon icon, string B1 = "Yes", string B2 = "No" )
        {
            _B1 = B1;
            _B2 = B2;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( text, caption, MessageBoxButtons.YesNo, icon );
        }

        public static DialogResult Show3Btn( string text, string caption, MessageBoxIcon icon, string B1 = "Yes", string B2 = "No", string B3 = "Cancel" )
        {
            _B1 = B1;
            _B2 = B2;
            _B3 = B3;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( text, caption, MessageBoxButtons.YesNoCancel, icon );
        }

        public static DialogResult Show3Btn2( string text, string caption, MessageBoxIcon icon, string B1 = "Abort", string B2 = "Retry", string B3 = "Ignore" )
        {
            _B1 = B1;
            _B2 = B2;
            _B3 = B3;

            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );

            return MessageBox.Show( text, caption, MessageBoxButtons.AbortRetryIgnore, icon );
        }
    }
}
