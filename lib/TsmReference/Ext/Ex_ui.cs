using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    public static class Ex_ui
    {
        public static void ResizeFont(this Label s)
        {
            using (Graphics g = s.CreateGraphics())
            {
                Font font = s.Font;
                SizeF textSize = TextRenderer.MeasureText(s.Text, font);
                SizeF controlSize = s.Size;

                Single factorX = controlSize.Width / textSize.Width;
                Single factorY = controlSize.Height / textSize.Height;
                Single factor;
                if (factorY > factorX)
                    factor = factorX;
                else
                    factor = factorY;

                Single emSize = factor * font.Size - 0.5f;
                if (emSize < 5)
                {
                    emSize = 7;
                }
                else if (emSize >= 9)
                {
                    emSize = 9;
                }
                s.Font = new Font(font.FontFamily, emSize, font.Style);
            }
        }
        public static void ResizeFont(this TextBox s)
        {
            using (Graphics g = s.CreateGraphics())
            {
                Font font = s.Font;
                SizeF textSize = TextRenderer.MeasureText(s.Text, font);
                SizeF controlSize = s.Size;

                Single factorX = controlSize.Width / textSize.Width;
                Single factorY = controlSize.Height / textSize.Height;
                Single factor;
                if (factorY > factorX)
                    factor = factorX;
                else
                    factor = factorY;

                Single emSize = factor * font.Size - 0.5f;
                if (emSize < 7)
                {
                    emSize = 7;
                }
                else if (emSize >= Single.MaxValue)
                {
                    emSize = Single.MaxValue - 0.5f;
                }
                s.Font = new Font(font.FontFamily, emSize, font.Style);
            }
        }
        public static bool IsOpened(this Form form)
        {
            var formType = form.GetType();

            for (int i = 0; i < Application.OpenForms.Count; i++)
            {
                if (Application.OpenForms[i].GetType().Name == formType.Name)
                    return true;
            }
            return false;
        }
        public static bool CanDispose(this Control control)
        {
            return control != null && control.IsHandleCreated && !control.IsDisposed;
        }
        public static void ToCenterPosition(this UserControl uc)
        {
            if (uc == null || uc.Parent == null)
                return;
            uc.Left = (uc.Parent.Width - uc.Width) / 2;
            uc.Top = (uc.Parent.Height - uc.Height) / 2;
        }
        public static void DoubleBuffered(this DataGridView dgv, bool setting)
        {

            Type dgvType = dgv.GetType();

            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

            pi.SetValue(dgv, setting, null);
        }
        public static Point GetLocationInMainMonitor(this Form s)
        {
            var formSize = s.Size;
            var formLocation = s.Location;

            if (formLocation.X < 0)
                formLocation.X = 0;

            if (formLocation.Y < 0)
                formLocation.Y = 0;

            if (formLocation.X > Screen.PrimaryScreen.Bounds.Width - formSize.Width)
                formLocation.X = Screen.PrimaryScreen.Bounds.Width - formSize.Width;

            if (formLocation.Y > Screen.PrimaryScreen.Bounds.Height - formSize.Height)
                formLocation.Y = Screen.PrimaryScreen.Bounds.Height - formSize.Height;

            return formLocation;
        }
        public static Point GetCenterLocation(this Control parent, Control child)
        {
            if (parent == null || child == null)
                return default;

            var x = (parent.Width - child.Width) / 2m;
            var y = (parent.Height - child.Height) / 2m;

            return new Point((int)(x + 0.5m), (int)(y + 0.5m));
        }
        
    }
}
