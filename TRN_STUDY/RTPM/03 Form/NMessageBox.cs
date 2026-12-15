using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RTPM.Controls
{
    public class NMessageBox
    {
        delegate int HookProc ( int code, IntPtr wParam, IntPtr lParam );

        [DllImport( "user32.dll", SetLastError = true )]
        static extern IntPtr SetWindowsHookEx ( int hook, HookProc callback, IntPtr hMod, uint dwThreadId );

        [DllImport( "user32.dll" )]
        static extern bool UnhookWindowsHookEx ( IntPtr hhk );

        [DllImport( "user32.dll" )]
        static extern int CallNextHookEx ( IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam );

        [DllImport( "user32.dll" )]
        static extern IntPtr GetDlgItem ( IntPtr hDlg, DialogResult nIDDlgItem );

        [DllImport( "user32.dll" )]
        static extern bool SetDlgItemText ( IntPtr hDlg, DialogResult nIDDlgItem, string lpString );

        [DllImport( "kernel32.dll" )]
        static extern uint GetCurrentThreadId ();

        static IntPtr g_hHook;

        static string yes;
        static string ok;
        static string cancel;
        static string no;

        public static DialogResult Show ( string text, string caption, string yes, string no, string cancel )
        {
            return Show( null, text, caption, yes, no, cancel );
        }

        public static DialogResult Show ( IWin32Window owner, string text, string caption, string yes, string no, string cancel )
        {
            NMessageBox.yes = yes;
            NMessageBox.cancel = cancel;
            NMessageBox.no = no;
            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
            return MessageBox.Show( owner, text, caption, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question );
        }

        public static DialogResult Show ( string text, string caption, string ok, string cancel, MessageBoxIcon icon )
        {
            return Show( null, text, caption, MessageBoxButtons.OKCancel, icon );
        }

        public static DialogResult Show ( IWin32Window owner, string text, string caption, string ok, string cancel, MessageBoxIcon icon )
        {
            NMessageBox.ok = ok;
            NMessageBox.cancel = cancel;
            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
            return MessageBox.Show( owner, text, caption, MessageBoxButtons.OKCancel, icon );
        }

        public static DialogResult Show ( string text, string caption, NMessageBoxButtons button, MessageBoxIcon icon )
        {
            return Show( null, text, caption, MessageBoxButtons.OKCancel, icon );
        }

        public static DialogResult Show ( IWin32Window owner, string text, string caption, NMessageBoxButtons button, MessageBoxIcon icon )
        {
            if ( button.Equals( NMessageBoxButtons.OKCancel ) )
            {
                NMessageBox.ok = Langs.BUTTON_OK;
                NMessageBox.cancel = Langs.BUTTON_CANCEL;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.OKCancel, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.APPLYCancel ) )
            {
                NMessageBox.ok = Langs.BUTTON_APPLY;
                NMessageBox.cancel = Langs.BUTTON_CANCEL;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.OKCancel, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.OK ) )
            {
                NMessageBox.ok = Langs.BUTTON_OK;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.OK, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.YesNo ) )
            {
                NMessageBox.yes = Langs.BUTTON_YES;
                NMessageBox.no = Langs.BUTTON_NO;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.YesNo, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.YesNoCancel ) )
            {
                NMessageBox.yes = Langs.BUTTON_YES;
                NMessageBox.no = Langs.BUTTON_NO;
                NMessageBox.cancel = Langs.BUTTON_CANCEL;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.YesNoCancel, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.APPLY ) )
            {
                NMessageBox.ok = Langs.BUTTON_APPLY;
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.OK, icon );
            }
            else if ( button.Equals( NMessageBoxButtons.RetryCancel ) )
            {
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.RetryCancel, icon );
            }
            else
            {
                g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
                return MessageBox.Show( owner, text, caption, MessageBoxButtons.AbortRetryIgnore, icon );
            }
        }

        public static DialogResult Show ( string text, string caption, MessageBoxButtons button, MessageBoxIcon icon )
        {
            return Show( null, text, caption, MessageBoxButtons.OKCancel, icon );
        }

        public static DialogResult Show ( IWin32Window owner, string text, string caption, MessageBoxButtons button, MessageBoxIcon icon )
        {
            if ( button.Equals( MessageBoxButtons.OKCancel ) )
            {
                NMessageBox.ok = Langs.BUTTON_OK;
                NMessageBox.cancel = Langs.BUTTON_CANCEL;
            }
            g_hHook = SetWindowsHookEx( 5, new HookProc( HookWndProc ), IntPtr.Zero, GetCurrentThreadId() );
            return MessageBox.Show( owner, text, caption, MessageBoxButtons.OKCancel, icon );
        }

        static int HookWndProc ( int nCode, IntPtr wParam, IntPtr lParam )
        {
            IntPtr hChildWnd;

            if ( nCode == 5 )
            {
                hChildWnd = wParam;

                if ( GetDlgItem( hChildWnd, DialogResult.OK ) != null )
                    SetDlgItemText( hChildWnd, DialogResult.OK, NMessageBox.ok );

                if ( GetDlgItem( hChildWnd, DialogResult.Yes ) != null )
                    SetDlgItemText( hChildWnd, DialogResult.Yes, NMessageBox.yes );

                if ( GetDlgItem( hChildWnd, DialogResult.No ) != null )
                    SetDlgItemText( hChildWnd, DialogResult.No, NMessageBox.no );

                if ( GetDlgItem( hChildWnd, DialogResult.Cancel ) != null )
                    SetDlgItemText( hChildWnd, DialogResult.Cancel, NMessageBox.cancel );

                UnhookWindowsHookEx( g_hHook );
            }
            else
                CallNextHookEx( g_hHook, nCode, wParam, lParam );

            return 0;
        }
    }

    public enum NMessageBoxButtons
    {
        OK = 0,
        OKCancel = 1,
        AbortRetryIgnore = 2,
        YesNoCancel = 3,
        YesNo = 4,
        RetryCancel = 5,
        APPLY = 6,
        APPLYCancel = 7
    }
}
