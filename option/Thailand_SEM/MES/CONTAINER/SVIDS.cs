using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class SVIDS
    {
        protected static SVIDS _SVIDS;
        protected static object _Lock = new object();
        protected static string _FilePath = @".\SEMT\SVID.json";

        public static SVIDS Get()
        {
            if( _SVIDS == null )
            {
                lock( _Lock )
                {
                    if( System.IO.File.Exists( _FilePath ) )
                    {
                        JSON.FrJsonFile( out _SVIDS, _FilePath );
                    }
                    else
                    {
                        _SVIDS = new SVIDS();
                    }
                }
            }
            return _SVIDS;
        }

        public static void Set()
        {
            lock( _Lock )
            {
                if( _SVIDS == null )
                {
                    _SVIDS = new SVIDS();
                }
                JSON.ToJsonFile( _SVIDS, _FilePath );
            }
        }

        public Dictionary<string, SVID> SVIDs;

        public SVIDS()
        {
            SVIDs = new Dictionary<string, SVID>();

            SVIDs.Add( "TotalEnergy", new SVID( "TotalEnergy", 0, 0, "kW", "PV" ) );
            SVIDs.Add( "InstaEnergy", new SVID( "InstaEnergy", 0, 0, "kWh", "PV" ) );
            SVIDs.Add( "TotalFlow", new SVID( "TotalFlow", 0, 0, "kl", "PV" ) );
            SVIDs.Add( "InstaFlow", new SVID( "InstaFlow", 0, 0, "l/min", "PV" ) );

            for( int i = 0; i < 32; i++ )
            {
                SVIDs.Add( $"TMP_SV{i}", new SVID( $"TMP_SV{i}", 0, 350, "degrees C", "SV" ) );
                SVIDs.Add( $"TMP_PV{i}", new SVID( $"TMP_PV{i}", 0, 350, "degrees C", "PV" ) );
            }

            for( int i = 0; i < 5; i++ )
            {
                SVIDs.Add( $"BMS_SV{i}", new SVID( $"BMS_SV{i}", 15, 45, "Hz", "SV" ) );
                SVIDs.Add( $"BMS_PV{i}", new SVID( $"BMS_PV{i}", 15, 45, "Hz", "PV" ) );
            }

            for( int i = 0; i < 2; i++ )
            {
                SVIDs.Add( $"CVS_SV{i}", new SVID( $"CVS_SV{i}", 30, 160, "m/min", "SV" ) );
                SVIDs.Add( $"CVS_PV{i}", new SVID( $"CVS_PV{i}", 30, 160, "m/min", "PV" ) );
            }

            for( int i = 0; i < 2; i++ )
            {
                SVIDs.Add( $"CVW_SV{i}", new SVID( $"CVW_SV{i}", 50, 250, "mm", "SV" ) );
                SVIDs.Add( $"CVW_PV{i}", new SVID( $"CVW_PV{i}", 50, 250, "mm", "PV" ) );
            }

            SVIDs.Add( "PPM_SV", new SVID( "PPM_SV", 0, 9999, "PPM", "SV" ) );
            SVIDs.Add( "PPM_PV", new SVID( "PPM_PV", 0, 9999, "PPM", "PV" ) );

            //for( int i = 0; i < 32; i++ )
            //{
                //SVIDs.Add( $"TMP_ERR_UCL{i}", new SVID( $"TMP_ERR_UCL{i}", 0, 400, "degrees C", "SV" ) );
                //SVIDs.Add( $"TMP_ERR_LCL{i}", new SVID( $"TMP_ERR_LCL{i}", 0, 400, "degrees C", "SV" ) );
                //SVIDs.Add( $"TMP_WRN_UCL{i}", new SVID( $"TMP_WRN_UCL{i}", 0, 400, "degrees C", "SV" ) );
                //SVIDs.Add( $"TMP_WRN_LCL{i}", new SVID( $"TMP_WRN_LCL{i}", 0, 400, "degrees C", "SV" ) );
            //}

            for( int i = 0; i < 16; i++ )
            {
                SVIDs.Add( $"RPPM_SENSOR{i}", new SVID( $"RPPM_SENSOR{i}", 0, 0, "ppm", "PV" ) );
            }

            for( int i = 0; i < 32; i++ )
            {
                SVIDs.Add( $"RTPM_SENSOR{i}", new SVID( $"RTPM_SENSOR{i}", 0, 0, "degrees C", "PV" ) );
            }

            for( int i = 0; i < 9; i++ )
            {
                SVIDs.Add( $"RTPM_CH{i}_1STSOAK_TIM", new SVID( $"RTPM_CH{i}_1STSOAK_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_1STSOAK_PWI", new SVID( $"RTPM_CH{i}_1STSOAK_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_1STSOAK_SLP", new SVID( $"RTPM_CH{i}_1STSOAK_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_PREHEAT_TIM", new SVID( $"RTPM_CH{i}_PREHEAT_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_PREHEAT_PWI", new SVID( $"RTPM_CH{i}_PREHEAT_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_PREHEAT_SLP", new SVID( $"RTPM_CH{i}_PREHEAT_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_2NDSOAK_TIM", new SVID( $"RTPM_CH{i}_2NDSOAK_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_2NDSOAK_PWI", new SVID( $"RTPM_CH{i}_2NDSOAK_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_2NDSOAK_SLP", new SVID( $"RTPM_CH{i}_2NDSOAK_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_REFLOW_TIM", new SVID( $"RTPM_CH{i}_REFLOW_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_REFLOW_PWI", new SVID( $"RTPM_CH{i}_REFLOW_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_COOLING_TIM", new SVID( $"RTPM_CH{i}_COOLING_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_COOLING_PWI", new SVID( $"RTPM_CH{i}_COOLING_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_COOLING_SLP", new SVID( $"RTPM_CH{i}_COOLING_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_PEAKTMP_TMP", new SVID( $"RTPM_CH{i}_PEAKTMP_TMP", 0, 0, "degrees C", "PV" ) );
                SVIDs.Add( $"RTPM_CH{i}_PEAKTMP_PWI", new SVID( $"RTPM_CH{i}_PEAKTMP_PWI", 0, 0, "%", "PV" ) );
            }

            for( int i = 0; i < 9; i++ )
            {
                SVIDs.Add( $"RTPM_TC{i}_1STSOAK_TIM", new SVID( $"RTPM_TC{i}_1STSOAK_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_1STSOAK_PWI", new SVID( $"RTPM_TC{i}_1STSOAK_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_1STSOAK_SLP", new SVID( $"RTPM_TC{i}_1STSOAK_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_PREHEAT_TIM", new SVID( $"RTPM_TC{i}_PREHEAT_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_PREHEAT_PWI", new SVID( $"RTPM_TC{i}_PREHEAT_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_PREHEAT_SLP", new SVID( $"RTPM_TC{i}_PREHEAT_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_2NDSOAK_TIM", new SVID( $"RTPM_TC{i}_2NDSOAK_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_2NDSOAK_PWI", new SVID( $"RTPM_TC{i}_2NDSOAK_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_2NDSOAK_SLP", new SVID( $"RTPM_TC{i}_2NDSOAK_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_REFLOW_TIM", new SVID( $"RTPM_TC{i}_REFLOW_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_REFLOW_PWI", new SVID( $"RTPM_TC{i}_REFLOW_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_COOLING_TIM", new SVID( $"RTPM_TC{i}_COOLING_TIM", 0, 0, "seconds", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_COOLING_PWI", new SVID( $"RTPM_TC{i}_COOLING_PWI", 0, 0, "%", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_COOLING_SLP", new SVID( $"RTPM_TC{i}_COOLING_SLP", 0, 0, "degrees C/second", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_PEAKTMP_TMP", new SVID( $"RTPM_TC{i}_PEAKTMP_TMP", 0, 0, "degrees C", "PV" ) );
                SVIDs.Add( $"RTPM_TC{i}_PEAKTMP_PWI", new SVID( $"RTPM_TC{i}_PEAKTMP_PWI", 0, 0, "%", "PV" ) );
            }
        }
    }
}
