using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public partial class RECIPE
    {
        public enum AMODE { O2, N2 }
        public enum AUNIT { PPM, PCT }

        public List<float> Heaters = new List<float>();
        public List<float> Inverters = new List<float>();
        public List<float> CvSpeeds = new List<float>();
        public List<float> CvWidths = new List<float>();
        public List<float> Acws = new List<float>();

        public AMODE AirType = AMODE.O2;
        public AUNIT AirUnit = AUNIT.PPM;
        public float AirValue = 0;

        public float[] Flowrate = new float[5];

        public int PcbStopCheckTime = 0;
        public int SmemaInterval = 0;
        public int N2BlockingTime = 0;
        public bool SubFanUse = false;

        public int[] UpperTmpErrs = new int[32];
        public int[] LowerTmpErrs = new int[32];

        public RECIPE() { }

        public string GetRecipeNames()
        {
            var recipenames = "";
            for( int i = 0; i < Heaters?.Count; i++ )
            {
                recipenames += $"Heater{i};";
            }
            for( int i = 0; i < Inverters?.Count; i++ )
            {
                recipenames += $"Inverter{i};";
            }
            for( int i = 0; i < CvSpeeds?.Count; i++ )
            {
                recipenames += $"CvSpeed{i};";
            }
            for( int i = 0; i < CvWidths?.Count; i++ )
            {
                recipenames += $"CvWidth{i};";
            }
            for( int i = 0; i < Acws?.Count; i++ )
            {
                recipenames += $"Acw{i};";
            }
            recipenames += "AirType;";
            recipenames += "AirUnit;";
            recipenames += "AirValue;";

            for( int i = 0; i < Flowrate?.Length; i++ )
            {
                recipenames += $"Flowrate{i};";
            }
            recipenames += "PcbStopCheckTime;";
            recipenames += "SmemaInterval;";
            recipenames += "N2BlockingTime;";
            recipenames += "SubFanUse;";

            for( int i = 0; i < UpperTmpErrs?.Length; i++ )
            {
                recipenames += $"UpperTmpErrs{i};";
            }
            for( int i = 0; i < LowerTmpErrs?.Length; i++ )
            {
                recipenames += $"LowerTmpErrs{i};";
            }

            return recipenames.RemoveLast();
        }

        public string GetRecipeValues()
        {
            var recipevalues = "";
            for( int i = 0; i < Heaters?.Count; i++ )
            {
                recipevalues += $"{Heaters[i]};";
            }
            for( int i = 0; i < Inverters?.Count; i++ )
            {
                recipevalues += $"{Inverters[i]};";
            }
            for( int i = 0; i < CvSpeeds?.Count; i++ )
            {
                recipevalues += $"{CvSpeeds[i]};";
            }
            for( int i = 0; i < CvWidths?.Count; i++ )
            {
                recipevalues += $"{CvWidths[i]};";
            }
            for( int i = 0; i < Acws?.Count; i++ )
            {
                recipevalues += $"{Acws[i]};";
            }
            recipevalues += $"{AirType};";
            recipevalues += $"{AirUnit};";
            recipevalues += $"{AirValue};";

            for( int i = 0; i < Flowrate?.Length; i++ )
            {
                recipevalues += $"{Flowrate[i]};";
            }
            recipevalues += $"{PcbStopCheckTime};";
            recipevalues += $"{SmemaInterval};";
            recipevalues += $"{N2BlockingTime};";
            recipevalues += $"{SubFanUse};";

            for( int i = 0; i < UpperTmpErrs?.Length; i++ )
            {
                recipevalues += $"{UpperTmpErrs[i]};";
            }
            for( int i = 0; i < LowerTmpErrs?.Length; i++ )
            {
                recipevalues += $"{LowerTmpErrs[i]};";
            }

            return recipevalues.RemoveLast();
        }

        public void SetRecipeValues( string names, string values )
        {
            try
            {
                var splitNames = names.Split(';');
                var splitValues = values.Split(';');

                if( splitNames.Length != splitValues.Length )
                    return;

                Array.Clear( Flowrate, 0, Flowrate.Length );
                Array.Clear( UpperTmpErrs, 0, UpperTmpErrs.Length );
                Array.Clear( LowerTmpErrs, 0, LowerTmpErrs.Length );

                for( int j = 0; j < splitNames?.Length; j++ )
                {
                    if( splitNames[j].StartsWith( "Heaters" ) )
                    {
                        var i = splitNames[j].Replace( "Heaters", "" ).ToInt();
                        if( i < Heaters.Count )
                        {
                            Heaters[i] = splitValues[j].ToFloat();
                        }
                        else
                        {
                            Heaters.Add( splitValues[j].ToFloat() );
                        }
                    }
                    else if( splitNames[j].StartsWith( "Inverter" ) )
                    {
                        var i = splitNames[j].Replace( "Inverter", "" ).ToInt();
                        if( i < Inverters.Count )
                        {
                            Inverters[i] = splitValues[j].ToFloat();
                        }
                        else
                        {
                            Inverters.Add( splitValues[j].ToFloat() );
                        }
                    }
                    else if( splitNames[j].StartsWith( "CvSpeed" ) )
                    {
                        var i = splitNames[j].Replace( "CvSpeed", "" ).ToInt();
                        if( i < CvSpeeds.Count )
                        {
                            CvSpeeds[i] = splitValues[j].ToFloat();
                        }
                        else
                        {
                            CvSpeeds.Add( splitValues[j].ToFloat() );
                        }
                    }
                    else if( splitNames[j].StartsWith( "CvWidth" ) )
                    {
                        var i = splitNames[j].Replace( "CvWidth", "" ).ToInt();
                        if( i < CvWidths.Count )
                        {
                            CvWidths[i] = splitValues[j].ToFloat();
                        }
                        else
                        {
                            CvWidths.Add( splitValues[j].ToFloat() );
                        }
                    }
                    else if( splitNames[j].StartsWith( "Acw" ) )
                    {
                        var i = splitNames[j].Replace( "Acw", "" ).ToInt();
                        if( i < Acws.Count )
                        {
                            Acws[i] = splitValues[j].ToFloat();
                        }
                        else
                        {
                            Acws.Add( splitValues[j].ToFloat() );
                        }
                    }
                    else if( splitNames[j].StartsWith( "AirType" ) )
                    {
                        Enum.TryParse( splitValues[j], out AirType );
                    }
                    else if( splitNames[j].StartsWith( "AirUnit" ) )
                    {
                        Enum.TryParse( splitValues[j], out AirUnit );

                    }
                    else if( splitNames[j].StartsWith( "AirValue" ) )
                    {

                        AirValue = splitValues[j].ToFloat();
                    }
                    else if( splitNames[j].StartsWith( "Flowrate" ) )
                    {
                        var i = splitNames[j].Replace( "Flowrate", "" ).ToInt();
                        if( i < Flowrate.Length )
                        {
                            Flowrate[i] = splitValues[j].ToFloat();
                        }
                    }
                    else if( splitNames[j].StartsWith( "PcbStopCheckTime" ) )
                    {
                        PcbStopCheckTime = splitValues[j].ToInt();
                    }
                    else if( splitNames[j].StartsWith( "SmemaInterval" ) )
                    {
                        SmemaInterval = splitValues[j].ToInt();
                    }
                    else if( splitNames[j].StartsWith( "N2BlockingTime" ) )
                    {
                        N2BlockingTime = splitValues[j].ToInt();
                    }
                    else if( splitNames[j].StartsWith( "SubFanUse" ) )
                    {
                        SubFanUse = splitValues[j].ToBool();
                    }
                    else if( splitNames[j].StartsWith( "UpperTmpErrs" ) )
                    {
                        var i = splitNames[j].Replace( "UpperTmpErrs", "" ).ToInt();
                        if( i < UpperTmpErrs.Length )
                        {
                            UpperTmpErrs[i] = splitValues[j].ToInt();
                        }
                    }
                    else if( splitNames[j].StartsWith( "LowerTmpErrs" ) )
                    {
                        var i = splitNames[j].Replace("LowerTmpErrs", "").ToInt();
                        if( i < LowerTmpErrs.Length )
                        {
                            LowerTmpErrs[i] = splitValues[j].ToInt();
                        }
                    }
                }
            }
            catch( Exception ex )
            {
                throw ex;
            }
        }

        public MESSAGE.RecipeBodyList GetRecipeBodyList()
        {
            var body = new MESSAGE.RecipeBodyList();

            var names = GetRecipeNames().Split(';');
            var values = GetRecipeValues().Split(';');

            body.SetRecipeBodyList( names.ToList(), values.ToList() );

            return body;
        }
    }

    public partial class RECIPE
    {
        private static RECIPE _rcp;
        private static object _lock = new object();

        public static RECIPE Get()
        {
            if( _rcp == null )
            {
                lock( _lock )
                    _rcp = new RECIPE();
            }
            return _rcp;
        }

        public static void Load( string filePath )
        {
            if( !string.IsNullOrEmpty( filePath ) && System.IO.File.Exists( filePath ) )
            {
                lock( _lock )
                    try { JSON.FrJsonFile( out _rcp, filePath ); }
                    catch { _rcp = null; }
            }
        }

        public static void Save( string filePath )
        {
            if( _rcp != null && !string.IsNullOrEmpty( filePath ) )
            {
                lock( _lock )
                    try { JSON.ToJsonFile( _rcp, filePath ); }
                    catch { }
            }
        }
    }
}
