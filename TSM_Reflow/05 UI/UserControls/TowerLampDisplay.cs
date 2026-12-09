using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace TSM_Reflow.SubPanel
{
    public partial class LampMonitor : UserControl
    {
        [Flags]
        public enum LAMP : short
        {
            None = 0,
            R = 1,
            Y = 2,
            G = 4
        }

        public event TEvent<LAMP> LampChanged;
        public event EventHandler<ValueChangedEventArgs> ValueChanged;

        private void OnLampChanged(LAMP lamp)
        {
            if (_lampState != lamp)
            {
                _lampState = lamp;
                LampChanged?.BeginInvoke(this, _lampState, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent<LAMP>;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }

        private const int BACK_ALPHA = 25;

        private Label[] _color;
        private Label[] _backcolor;
        private LAMP _lampState = LAMP.None;
        private int _lightColor = 0;

        public LampMonitor()
        {
            InitializeComponent();

            _color = new Label[3];
            _color[0] = labelLightError;
            _color[1] = labelLightAlarm;
            _color[2] = labelLightOk;

            label3.Visible = true;
            label2.Visible = true;
            label1.Visible = true;

            label3.BackColor = Color.FromArgb(BACK_ALPHA, labelLightError.BackColor.R, labelLightError.BackColor.G, labelLightError.BackColor.B);
            label2.BackColor = Color.FromArgb(BACK_ALPHA, labelLightAlarm.BackColor.R, labelLightAlarm.BackColor.G, labelLightAlarm.BackColor.B);
            label1.BackColor = Color.FromArgb(BACK_ALPHA, labelLightOk.BackColor.R, labelLightOk.BackColor.G, labelLightOk.BackColor.B);

            _backcolor = new Label[3];

            _backcolor[0] = label3;
            _backcolor[1] = label2;
            _backcolor[2] = label1;
            InitSize();
        }

        public int LightColor
        {
            get
            {
                return _lightColor;
            }
            set
            {
                _lightColor = value;
            }
        }

        public void SetColor(int lampColor, bool isTurnOn)
        {
            SetLampR(REF.IsOn(lampColor, Main.LAMP_R) && isTurnOn);
            SetLampY(REF.IsOn(lampColor, Main.LAMP_Y) && isTurnOn);
            SetLampG(REF.IsOn(lampColor, Main.LAMP_G) && isTurnOn);

            if (LightColor != lampColor)
            {
                OnValueChanged(lampColor);
            }
            var lamp = LAMP.None;
            if (REF.IsOn(lampColor, Main.LAMP_R)) lamp |= LAMP.R;
            if (REF.IsOn(lampColor, Main.LAMP_Y)) lamp |= LAMP.Y;
            if (REF.IsOn(lampColor, Main.LAMP_G)) lamp |= LAMP.G;
            OnLampChanged(lamp);

            LightColor = lampColor;
        }

        private void SetLampY(bool b)
        {
            if (labelLightAlarm.Visible != b)
            {
                labelLightAlarm.Visible = b;
            }
        }

        private void SetLampR(bool b)
        {
            if (labelLightError.Visible != b)
            {
                labelLightError.Visible = b;
            }
        }

        private void SetLampG(bool b)
        {
            if (labelLightOk.Visible != b)
            {
                labelLightOk.Visible = b;
            }
        }

        private void InitSize()
        {
            int width = this.Width;
            int height = this.Height / _color.Length;
            int h = 0;
            for (int i = 0; i < _color.Length; i++)
            {
                _color[i].Size = new Size(width, height);
                _color[i].Location = new Point(0, h);

                _backcolor[i].Size = new Size(width, height);
                _backcolor[i].Location = new Point(0, h);

                h += height;
            }
        }

        private void LightPanel_Resize(object sender, EventArgs e)
        {
            InitSize();
        }

        private void OnValueChanged(int i)
        {
            if (ValueChanged == null)
                return;
            ValueChanged(this, new ValueChangedEventArgs(i));
        }

        public class ValueChangedEventArgs : EventArgs
        {
            public int lightStatus;

            public ValueChangedEventArgs(int i)
            {
                lightStatus = i;
            }
        }
    }
}
