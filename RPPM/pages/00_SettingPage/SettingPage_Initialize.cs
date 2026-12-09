using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using System.IO;
using System.IO.Ports;
using System.Collections;
using RPPM.Language;
using TsmReference;

namespace RPPM
{
    public partial class SettingPage
    {
        private void InitializeAll()
        {
            InitializeZoneSettingGroup();

            InitializePlcSerialPortList();

            InitializeSettingUI();

            InitializeZoneNumberUI();

            MoveControlsToCenter();

            SetRppmSerialPortState( true );
        }

        private void InitializeZoneSettingGroup()
        {
            int x = uiZoneNamesLabel.Location.X + uiZoneNamesLabel.Width;
            int y = uiZoneNamesLabel.Location.Y;
            for( int i = 0; i < uiZoneNames.Length; i++ )
            {
                uiZoneSettingPanel.Controls.Add( uiZoneNames[i] = GetTextBox( x, y ) );
                x += ZONE_NAME_SIZE;
            }

            x = uiZoneLengthLabel.Location.X + uiZoneLengthLabel.Width;
            y = uiZoneLengthLabel.Location.Y;
            for( int i = 0; i < uiZoneLengths.Length; i++ )
            {
                uiZoneSettingPanel.Controls.Add( uiZoneLengths[i] = GetNTextBox( x, y ) );
                x += ZONE_NAME_SIZE;
            }

            x = uiZoneValuesLabel.Location.X + uiZoneValuesLabel.Width;
            y = uiZoneValuesLabel.Location.Y;
            for( int i = 0; i < uiZoneValues.Length; i++ )
            {
                uiZoneSettingPanel.Controls.Add( uiZoneValues[i] = GetNTextBox( x, y ) );
                x += ZONE_NAME_SIZE;
            }

            x = label25.Location.X + label25.Width;
            y = label25.Location.Y;
            for( int i = 0; i < uiZoneEnableds.Length; i++ )
            {
                uiZoneEnableds[i] = new CheckBox()
                {
                    Size = new Size( 20, 20 ),
                    Location = new Point( 15, 0 ),
                };
                uiZoneEnableds[i].CheckedChanged += uiZoneEnableds_CheckedChanged;

                uiZoneEnabledLabels[i] = new Label()
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Size = new Size( ZONE_NAME_SIZE, 21 ),
                    Location = new Point( x, y ),
                };
                uiZoneEnabledLabels[i].Controls.Add( uiZoneEnableds[i] );

                uiZoneSettingPanel.Controls.Add( uiZoneEnabledLabels[i] );

                x += ZONE_NAME_SIZE;
            }

            x = uiMaxDensitiesLabel.Location.X + uiMaxDensitiesLabel.Width;
            y = uiMaxDensitiesLabel.Location.Y;
            for( int i = 0; i < uiZoneMaxDensityValues.Length; i++ )
            {
                uiZoneMaxDensityValues[i] = GetNTextBox( x, y );
                uiZoneMaxDensityValues[i].SetMax = 10000;

                uiZoneSettingPanel.Controls.Add( uiZoneMaxDensityValues[i] );

                x += ZONE_NAME_SIZE;
            }

            x = uiMinDensitiesLabel.Location.X + uiMaxDensitiesLabel.Width;
            y = uiMinDensitiesLabel.Location.Y;
            for( int i = 0; i < uiZoneMinDensityValues.Length; i++ )
            {
                uiZoneMinDensityValues[i] = GetNTextBox( x, y );
                uiZoneMinDensityValues[i].SetMax = 10000;

                uiZoneSettingPanel.Controls.Add( uiZoneMinDensityValues[i] );

                x += ZONE_NAME_SIZE;
            }

            x = uiSensorNamesLabel.Location.X + uiSensorNamesLabel.Width;
            y = uiSensorNamesLabel.Location.Y;
            for( int i = 0; i < uiSensorNames.Length; i++ )
            {
                uiSensorNames[i] = GetTextBox( x, y );

                uiZoneSettingPanel.Controls.Add( uiSensorNames[i] );

                x += ZONE_NAME_SIZE;
            }


            x = 0;
            y = 0;
            for( int i = 0; i < uiAutoRotationEnableds.Length; i++ )
            {
                uiAutoRotationEnableds[i] = new CheckBox()
                {
                    Appearance = Appearance.Button,
                    BackColor = Color.Gray,
                    Size = new Size( ZONE_NAME_SIZE, 21 ),
                    Location = new Point( x, y ),
                };
                uiAutoRotationEnableds[i].CheckedChanged += new EventHandler( this.uiAutoRotationEnableds_CheckedChanged );

                uiPnl_AutoRot.Controls.Add( uiAutoRotationEnableds[i] );

                x += ZONE_NAME_SIZE;
            }
        }

        private void InitializePlcSerialPortList()
        {
            string[] ports = SerialPort.GetPortNames();
            if( ports == null )
                return;

            var selPortName1 = uiPlcSerialPortList.SelectedItem;
            var selPortName2 = uiProfilerPortList.SelectedItem;

            uiPlcSerialPortList?.Items?.Clear();
            uiProfilerPortList?.Items?.Clear();

            foreach( string port in ports )
            {
                uiPlcSerialPortList.Items.Add( port );
                uiProfilerPortList.Items.Add( port );
            }

            uiPlcSerialPortList.SelectedItem = selPortName1;
            uiProfilerPortList.SelectedItem = selPortName2;
        }

        private void InitializeSettingUI()
        {
            uiPlcSerialPortList.SelectedItem = properties.SetSequencer;
            uiProfilerPortList.SelectedItem = properties.SetSequencer2;
            uiProfilerList.SelectedItem = properties.SetProfilerModel;

            uiConveyorLength.Value = properties.SetCVLength;

            textFTPHostIP.Text = properties.SetIpAddress;
            textPort.Text = Convert.ToString(properties.SetPort);
            textUser.Text = properties.SetUserName;
            textPassword.Text = properties.SetPassword;
            textEquipment.Text = properties.SetEquipment;

            uiGlobalLanguageList.SelectedItem = properties.SetLanguage;

            InitializeGlobalLanguage();

            uiLogInterval.Value = properties.SetDataSaveTime;

            uiSensorNumber.Value = properties.SetN2SensorNo;
            uiSensorReadingDelayTime.Value = properties.SetN2SensorFRQ;
            uiSensorReadingTime.Value = properties.SetN2DataReadTime;
            uiSensorReadingEndTime.Value = properties.SetN2DataReadEndTime;
            uiAllAutoRotationEnabled.Checked = !properties.SetUseAutoChange;
            _rotationValue = properties.SetAutoRotateValue;
            uiLaneNumber.Value = properties.SetPcbSensorNo;

            uiSensorOrigin.Value = properties.SetDistanceSensor;
            uiSensorInterval.Value = properties.SetDistanceTCandTC;
            uiZoneOrigin.Value = properties.SetDistanceTCandZone;
            uiZoneNumber.Value = properties.SetZoneSize;

            for (int i = 0; i < uiZoneLengths.Length; i++)
            {
                uiZoneLengths[i].SetValue(properties.SetZoneDistance[i]);
                uiZoneValues[i].SetValue(properties.SetZoneTemps[i]);
                uiZoneNames[i].Text = properties.SetZoneNames[i];
                uiZoneEnableds[i].Checked = properties.SetZoneUseMMITemps[i];

                if (i < uiZoneMaxDensityValues.Length)
                {
                    uiZoneMaxDensityValues[i].SetValue(properties.SetZoneMaxPPM[i]);
                    uiZoneMinDensityValues[i].SetValue(properties.SetZoneMinPPM[i]);
                    uiSensorNames[i].Text = properties.SetZoneNameByTables[i];
                }
            }

            for (int i = 0; i < uiAutoRotationEnableds.Length; i++)
            {
                uiAutoRotationEnableds[i].Checked = properties.SetUseAutoRotChecks[i];
            }

            LoadPREF();

            SetAutoRotMode();
        }



        private void InitializeZoneNumberUI()
        {
            _zoneNumber = Convert.ToInt32( uiZoneNumber.Value );

            for( int i = 0; i < uiZoneNames?.Length; i++ )
            {
                var visible = i < _zoneNumber;

                uiZoneNames[i].Visible = visible;
                uiZoneValues[i].Visible = visible;
                uiZoneLengths[i].Visible = visible;
                uiZoneEnabledLabels[i].Visible = visible;
            }
        }

        public void InitializeGlobalLanguage()
        {
            if( uiGlobalLanguageList.SelectedItem == null )
            {
                uiGlobalLanguageList.SelectedItem = "Korean";
            }
            var selectedLanguage = uiGlobalLanguageList.SelectedItem.ToString();

            main.InitializeGlobalLanguages( selectedLanguage );

            ChangeGlobalLanguage( selectedLanguage );
        }
    }
}
