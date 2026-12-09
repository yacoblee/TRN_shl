using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace SEMThailand
{
    public partial class UiCtrl_EESMode : UserControl
    {
        public enum MODE { OFFLINE, TRACKIN, RMS }

        public event TEvent OfflineChecked;
        public event TEvent TrackinChecked;
        public event TEvent RMSChecked;

        private readonly Color ON = Color.Lime;
        private readonly Color OFF = Color.Transparent;

        private RadioButton1 uiOFFLINE;
        private RadioButton1 uiTRACKIN;
        private RadioButton1 uiRMS;

        public UiCtrl_EESMode()
        {
            InitializeComponent();

            uiOFFLINE = new RadioButton1();
            uiOFFLINE.Appearance = System.Windows.Forms.Appearance.Button;
            uiOFFLINE.BackColor = System.Drawing.Color.Lime;
            uiOFFLINE.Dock = System.Windows.Forms.DockStyle.Fill;
            uiOFFLINE.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            uiOFFLINE.Font = new System.Drawing.Font( "Monaco", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( (byte)( 0 ) ) );
            uiOFFLINE.Location = new System.Drawing.Point( 0, 0 );
            uiOFFLINE.Margin = new System.Windows.Forms.Padding( 0 );
            uiOFFLINE.Name = "uiOFFLINE";
            uiOFFLINE.Size = new System.Drawing.Size( 97, 29 );
            uiOFFLINE.TabIndex = 1;
            uiOFFLINE.TabStop = true;
            uiOFFLINE.Text = "OFFLINE";
            uiOFFLINE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            uiOFFLINE.UseVisualStyleBackColor = false;
            uiOFFLINE.CheckedChanged += new System.EventHandler( this.uiOFFLINE_CheckedChanged );

            uiTRACKIN = new RadioButton1();
            uiTRACKIN.Appearance = System.Windows.Forms.Appearance.Button;
            uiTRACKIN.Dock = System.Windows.Forms.DockStyle.Fill;
            uiTRACKIN.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            uiTRACKIN.Font = new System.Drawing.Font( "Monaco", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( (byte)( 0 ) ) );
            uiTRACKIN.Location = new System.Drawing.Point( 97, 0 );
            uiTRACKIN.Margin = new System.Windows.Forms.Padding( 0 );
            uiTRACKIN.Name = "uiTRACKIN";
            uiTRACKIN.Size = new System.Drawing.Size( 97, 29 );
            uiTRACKIN.TabIndex = 1;
            uiTRACKIN.TabStop = true;
            uiTRACKIN.Text = "TRACKIN";
            uiTRACKIN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            uiTRACKIN.UseVisualStyleBackColor = true;
            uiTRACKIN.CheckedChanged += new System.EventHandler( this.uiTRACKIN_CheckedChanged );

            uiRMS = new RadioButton1();
            uiRMS.Appearance = System.Windows.Forms.Appearance.Button;
            uiRMS.Dock = System.Windows.Forms.DockStyle.Fill;
            uiRMS.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            uiRMS.Font = new System.Drawing.Font( "Monaco", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( (byte)( 0 ) ) );
            uiRMS.Location = new System.Drawing.Point( 97, 0 );
            uiRMS.Margin = new System.Windows.Forms.Padding( 0 );
            uiRMS.Name = "uiRMS";
            uiRMS.Size = new System.Drawing.Size( 97, 29 );
            uiRMS.TabIndex = 1;
            uiRMS.TabStop = true;
            uiRMS.Text = "RMS";
            uiRMS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            uiRMS.UseVisualStyleBackColor = true;
            uiRMS.CheckedChanged += new System.EventHandler( this.uiRMS_CheckedChanged );

            tableLayoutPanel1.Controls.Add( uiOFFLINE, 0, 0 );
            tableLayoutPanel1.Controls.Add( uiTRACKIN, 1, 0 );
            tableLayoutPanel1.Controls.Add( uiRMS, 2, 0 );

            uiOFFLINE.Checked = true;
        }

        public void SetMode( SV.EES eesmode )
        {
            try
            {
                BeginInvoke( new Action( () =>
                {
                    switch( eesmode )
                    {
                        case SV.EES.OFFLINE:
                            uiOFFLINE.Checked = true;
                            uiOFFLINE.BackColor = ON;
                            uiTRACKIN.BackColor = OFF;
                            uiRMS.BackColor = OFF;
                            break;
                        case SV.EES.TRACKIN:
                            uiTRACKIN.Checked = true;
                            uiOFFLINE.BackColor = OFF;
                            uiTRACKIN.BackColor = ON;
                            uiRMS.BackColor = OFF;
                            break;
                        case SV.EES.RMS:
                            uiRMS.Checked = true;
                            uiOFFLINE.BackColor = OFF;
                            uiTRACKIN.BackColor = OFF;
                            uiRMS.BackColor = ON;
                            break;
                    }
                } ) );
            }
            catch(Exception ex )
            {
                //MES.//SemtMesLogger.Error( ex );
            }
        }

        private void uiOFFLINE_CheckedChanged( object sender, EventArgs e )
        {
            if( uiOFFLINE.Checked )
            {
                OfflineChecked?.BeginInvoke( this, null, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }

        private void uiTRACKIN_CheckedChanged( object sender, EventArgs e )
        {
            if( uiTRACKIN.Checked )
            {
                TrackinChecked?.BeginInvoke( this, null, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }

        private void uiRMS_CheckedChanged( object sender, EventArgs e )
        {
            if( uiRMS.Checked )
            {
                RMSChecked?.BeginInvoke( this, null, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }
    }

    public class RadioButton1 : RadioButton
    {
        protected override void OnClick( EventArgs e )
        {
            var dialogresult = MessageBox.Show($"Would you change the EES Mode to \"{Text}\"?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if( dialogresult == DialogResult.No )
                return;
            base.OnClick( e );
        }
    }
}
