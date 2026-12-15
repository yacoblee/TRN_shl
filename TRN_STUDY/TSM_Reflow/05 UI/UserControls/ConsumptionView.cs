using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.SubPanel
{
    public partial class ConsumptionView : UserControl
    {
        public event Action PowerChanged;
        public event Action FlowChanged;

        protected void OnPowerChanged()
        {
            if( PowerChanged == null )
                return;

            PowerChanged();
        }
        protected void OnFlowChanged()
        {
            if( FlowChanged == null )
                return;

            FlowChanged();
        }

        private double totalElectricEnergy;
        private double currentElectricEnergy;
        private double totalFlux;
        private double currentFlux;
        private int fluxunitIndex;

        public ConsumptionView( bool energy, bool flux, int fluxunit )
        {
            InitializeComponent();
            this.fluxunitIndex = fluxunit;
            if( !(energy && flux) ) {
                labelTotalTime.Height = 31;
                labelTotalTimeValue.Height = 31;
                int y = labelTotalTimeValue.Height;
                if( energy ) {
                    labelE1.Location = new Point( labelE1.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelE1.Height = 62;

                    labelE2.Location = new Point( labelE2.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelE2.Height = 31;

                    labelE3.Location = new Point( labelE3.Location.X, labelE2.Location.Y + labelE2.Height + 1 );
                    labelE3.Height = 31;

                    labelTE.Location = new Point( labelTE.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelTE.Height = 31;

                    labelCE.Location = new Point( labelCE.Location.X, labelTE.Location.Y + labelTE.Height + 1 );
                    labelCE.Height = 31;

                    labelF1.Visible = false;
                    labelF2.Visible = false;
                    labelF3.Visible = false;

                    labelTF.Visible = false;
                    labelCF.Visible = false;
                }
                else if( flux ) {
                    labelF1.Location = new Point( labelF1.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelF1.Height = 62;

                    labelF2.Location = new Point( labelF2.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelF2.Height = 31;

                    labelF3.Location = new Point( labelF3.Location.X, labelF2.Location.Y + labelF2.Height + 1 );
                    labelF3.Height = 31;


                    labelTF.Location = new Point( labelTF.Location.X, labelTotalTimeValue.Location.Y + labelTotalTimeValue.Height + 1 );
                    labelTF.Height = 31;

                    labelCF.Location = new Point( labelCF.Location.X, labelTF.Location.Y + labelTF.Height + 1 );
                    labelCF.Height = 31;

                    labelE1.Visible = false;
                    labelE2.Visible = false;
                    labelE3.Visible = false;

                    labelTE.Visible = false;
                    labelCE.Visible = false;
                }
            }
        }

        public void SetTotalTime( string s )
        {
            labelTotalTimeValue.Text = s + "h";
        }

        public string LabelText {
            get {
                return labelTotalTime.Text;
            }
            set {
                labelTotalTime.Text = value;
            }
        }

        public void SetLabelTotal( string v )
        {
            labelE2.Text = v;
            labelF2.Text = v;
        }

        public void SetLabelCurrent( string v )
        {
            labelE3.Text = v;
            labelF3.Text = v;
        }

        public void SetLabelEnergyFlow( string energy, string flow )
        {
            labelE1.Text = energy;
            labelF1.Text = flow;
        }

        public void SetTotalElectricEnergy( ulong value )
        {
            double v = value * 0.1d;
            if( v != totalElectricEnergy ) {
                totalElectricEnergy = v;
                labelTE.Text = totalElectricEnergy.ToString() + "kWh";

                OnPowerChanged();
                PV.Get.AccPower = (float)totalElectricEnergy;
            }
        }

        public void SetCurrentElectricEnergy( ulong value )
        {
            double v = value * 0.01d;
            if( v != currentElectricEnergy ) {
                currentElectricEnergy = v;
                labelCE.Text = Math.Round( currentElectricEnergy, 1 ).ToString() + "kW";

                OnPowerChanged();
                PV.Get.CurPower = (float)currentElectricEnergy;
            }
        }

        public double GetTotalElectricEnergy()
        {
            return totalElectricEnergy;
        }

        public double GetCurrentElectricEnergy()
        {
            return currentElectricEnergy;
        }

        public string SetTotalFlux( ulong value )
        {
            double v = value / 1000d;
            v = FluxFactorValue( v );
            if( v != totalFlux ) {
                totalFlux = v;
                labelTF.Text = totalFlux.ToString() + FluxUnitString();

                OnFlowChanged();
                PV.Get.AccFlow = (float)totalFlux;
            }
            return labelTF.Text;
        }

        public string SetCurrentFlux( ulong value )
        {
            double v = value;
            v = FluxCurrentFactorValue( v );
            if( v != currentFlux ) {
                currentFlux = v;
                labelCF.Text = currentFlux.ToString() + FluxCurrentUnitString();

                OnFlowChanged();
                PV.Get.CurFlow = (float)currentFlux;
            }
            return labelCF.Text;
        }

        private string FluxUnitString()
        {
            if( fluxunitIndex == 0 ) {
                return "㎘";
            }
            else if( fluxunitIndex == 1 ) {
                return "㎥/h";
            }
            return "SCFH";
        }

        private double FluxFactorValue( double v )
        {
            if( fluxunitIndex == 1 ) {
                return Math.Round( v * 0.06d, 1 );
            }
            else if( fluxunitIndex == 2 ) {
                return Math.Round( v * 2.11888d, 1 );
            }
            return Math.Round( v, 1 );
        }

        private string FluxCurrentUnitString()
        {
            if( fluxunitIndex == 0 ) {
                return "ℓ/min";
            }
            else if( fluxunitIndex == 1 ) {
                return "㎥/h";
            }
            return "SCFH";
        }

        private double FluxCurrentFactorValue( double v )
        {// ℓ/min
            if( fluxunitIndex == 1 ) {
                return Math.Round( v * 0.06d * 1000, 1 );
            }
            else if( fluxunitIndex == 2 ) {
                return Math.Round( v * 2.11888d * 1000, 1 );
            }
            return Math.Round( v, 1 );
        }

        public double GetTotalFlux()
        {
            return totalFlux;
        }

        public double GetCurrentFlux()
        {
            return currentFlux;
        }
    }
}
