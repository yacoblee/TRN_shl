using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using ADOX;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections;
using RTPM.Controls;

namespace RTPM
{

    public class SQLManager
    {
        private OleDbConnection dbConnection;

        private string jobName = "defualt";
        private static string PASS_WORD = "0000";

        public static string TABLE_NAME = "SPCRecipes";

        public static string[] TABLE_COLUMN_NAMES = { "VAL_MIN0", "VAL_MAX0", "VAL0", "PWI0", "DESIRED_VAL0", "UCL0", "LCL0", "N0", "TOT_VAL0", "TOT_VAL_XSQ0", "AVG_N0", "STDEVP0", "CP0", "CPK0",
                                                                "VAL_MIN1", "VAL_MAX1", "VAL1", "PWI1", "DESIRED_VAL1", "UCL1", "LCL1", "N1", "TOT_VAL1", "TOT_VAL_XSQ1", "AVG_N1", "STDEVP1", "CP1", "CPK1",
                                                                "VAL_MIN2", "VAL_MAX2", "VAL2", "PWI2", "DESIRED_VAL2", "UCL2", "LCL2", "N2", "TOT_VAL2", "TOT_VAL_XSQ2", "AVG_N2", "STDEVP2", "CP2", "CPK2",
                                                                "VAL_MIN3", "VAL_MAX3", "VAL3", "PWI3", "DESIRED_VAL3", "UCL3", "LCL3", "N3", "TOT_VAL3", "TOT_VAL_XSQ3", "AVG_N3", "STDEVP3", "CP3", "CPK3",
                                                                "VAL_MIN4", "VAL_MAX4", "VAL4", "PWI4", "DESIRED_VAL4", "UCL4", "LCL4", "N4", "TOT_VAL4", "TOT_VAL_XSQ4", "AVG_N4", "STDEVP4", "CP4", "CPK4",
                                                                "VAL_MIN5", "VAL_MAX5", "VAL5", "PWI5", "DESIRED_VAL5", "UCL5", "LCL5", "N5", "TOT_VAL5", "TOT_VAL_XSQ5", "AVG_N5", "STDEVP5", "CP5", "CPK5"};

        public SQLManager ( string jobName )
        {
            this.jobName = jobName;
            if ( createDataBaseIfNull() )
            {
                createTablesIfNull();
            }
        }

        public string SetJobName
        {
            get
            {
                return jobName;
            }
            set
            {
                if ( !jobName.Equals( value ) )
                {
                    jobName = value;
                    closeDB();
                    if ( createDataBaseIfNull() )
                    {
                        createTablesIfNull();
                    }
                }
            }
        }

        public bool removeDataBase ()
        {
            return removeDataBase( true );
        }

        public bool removeDataBase ( bool showMessage )
        {
            FileInfo fdbfile = new FileInfo( getDataBaseName( jobName ) );
            if ( fdbfile.Exists )
            {
                if ( !showMessage || DialogResult.OK == NMessageBox.Show( fdbfile.FullName + "\n" + Langs.MESSAGE_DO_YOU_WANT_SPC_DATA_DELETE, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question ) )
                {
                    closeDB();
                    try
                    {
                        fdbfile.Delete();

                        if ( createDataBaseIfNull() )
                        {
                            createTablesIfNull();
                        }
                        return true;
                    }
                    catch ( Exception e )
                    {
                        MessageBox.Show( e.ToString(), "Error1" );
                    }
                }
            }
            return false;
        }

        public bool createDataBaseIfNull ()
        {
            FileInfo fdbfile = new FileInfo( getDataBaseName( jobName ) );
            if ( !fdbfile.Exists )
            {
                try
                {
                    ADOX.CatalogClass PoseDB = new ADOX.CatalogClass();
                    PoseDB.Create( getOleDbConnectionCommand( fdbfile.FullName ) );
                    PoseDB = null;
                    return true;
                }
                catch ( Exception e )
                {
                    MessageBox.Show( e.ToString(), "Error1" );
                }
            }
            return false;
        }

        public static string getDataBaseName ( string jobName )
        {
            return MainForm.GetSPCDirectory() + "\\" + jobName + "_SPC.mdb";
        }

        private static string getOleDbConnectionCommand ( string fullfileName )
        {
            //Console.WriteLine("check fullfileName : " + fullfileName);
            return @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fullfileName +
                   @";Jet OLEDB:Database password=" + PASS_WORD;
        }

        public static string getCreateTableQuery ( string dbname )
        {
            List<String> columns = new List<String>( TABLE_COLUMN_NAMES );
            string command = string.Join( " double, ", columns.ToArray() );
            return @"CREATE TABLE " + dbname +
                   @"(PCBCOUNT int identity(1,1), DATES DateTime, " + command +
                   @" double, PRIMARY KEY(PCBCOUNT))";
        }

        public bool openDB ()
        {
            try
            {
                if ( dbConnection == null || dbConnection.State == ConnectionState.Closed )
                {
                    dbConnection = new OleDbConnection( getOleDbConnectionCommand( getDataBaseName( jobName ) ) );
                }
                if ( dbConnection != null && dbConnection.State == ConnectionState.Closed )
                {
                    dbConnection.Open();
                }
                return dbConnection.State == ConnectionState.Open;
            }
            catch ( Exception e )
            {
                removeDataBase( false );
                MessageBox.Show( e.ToString(), "Error2" );
            }
            return false;
        }

        public void closeDB ()
        {
            try
            {
                if ( dbConnection != null )
                {
                    dbConnection.Close();
                    dbConnection = null;
                }
            }
            catch ( Exception  )
            {
            };
        }

        public void createTablesIfNull ()
        {
            if ( openDB() )
            {
                OleDbDataAdapter dbAdapter = new OleDbDataAdapter();
                try
                {
                    dbAdapter.SelectCommand = new OleDbCommand();
                    dbAdapter.SelectCommand.Connection = dbConnection;
                    dbAdapter.SelectCommand.CommandText = getCreateTableQuery( TABLE_NAME );
                    dbAdapter.SelectCommand.ExecuteNonQuery();
                    dbAdapter.Dispose();
                }
                catch ( Exception e )
                {
                    dbAdapter.Dispose();
                    MessageBox.Show( e.ToString(), "Error3" );
                }
            }
            else
            {
                MessageBox.Show( "데이터베이스에 연결할 수 없습니다.", "Error4" );
            }
        }

        public double GetDouble ( double d )
        {
            if ( Double.IsInfinity( d ) || Double.IsNaN( d ) )
            {
                return 0;
            }
            return d;
        }

        public bool insertTable ( DateTime time, List<double> values )
        {
            if ( openDB() )
            {
                string query = "Insert into " + TABLE_NAME + "(DATES";
                for ( int j = 0; j < TABLE_COLUMN_NAMES.Length; j++ )
                {
                    query += ", " + TABLE_COLUMN_NAMES[j];
                }
                query += ")";

                query += " values(" + "\"" + time + "\"";
                for ( int j = 0; j < values.Count; j++ )
                {
                    query += ", " + GetDouble( values[j] );
                }
                query += ")";
                OleDbCommand comm = new OleDbCommand( query, dbConnection );
                comm.ExecuteNonQuery();
                comm.Dispose();

                return true;
            }
            return false;
        }

        public int SetInit ( double[] vals )
        {
            if ( openDB() )
            {
                string query = "Select TOP 1 PCBCOUNT, TOT_VAL0, TOT_VAL_XSQ0," +
                                                   " TOT_VAL1, TOT_VAL_XSQ1," +
                                                   " TOT_VAL2, TOT_VAL_XSQ2," +
                                                   " TOT_VAL3, TOT_VAL_XSQ3," +
                                                   " TOT_VAL4, TOT_VAL_XSQ4," +
                                                   " TOT_VAL5, TOT_VAL_XSQ5" +
                " from " + TABLE_NAME + " ORDER BY PCBCOUNT desc";
                //Console.WriteLine(query);
                OleDbCommand comm = new OleDbCommand( query, dbConnection );
                OleDbDataReader reader = comm.ExecuteReader();
                int pcbcount = 0;
                while ( reader.Read() )
                {
                    pcbcount = (int) reader[0];
                    for ( int i = 1; i < reader.FieldCount; i++ )
                    {
                        //Console.WriteLine(i + " : " + reader[i]);
                        vals[i - 1] = (double) reader[i];
                    }
                }
                reader.Close();
                comm.Dispose();
                return pcbcount;
            }
            return 0;
        }

        public Hashtable Getables ( int maxcount )
        {
            Hashtable ret = null;
            if ( openDB() )
            {
                int min = 0;
                string query = "Select TOP 1 PCBCOUNT, DATES  from " + TABLE_NAME + " where PCBCOUNT = 1";
                OleDbCommand comm = new OleDbCommand( query, dbConnection );
                OleDbDataReader reader = comm.ExecuteReader();
                while ( reader.Read() )
                {
                    if ( ret == null )
                    {
                        ret = new Hashtable();
                    }
                    ret.Add( min = (int) reader[0], reader[1] );
                }

                query = "Select TOP 1 PCBCOUNT, DATES from " + TABLE_NAME + " ORDER BY PCBCOUNT desc";
                reader.Close();
                comm.CommandText = query;
                reader = comm.ExecuteReader();
                int max = 100;
                while ( reader.Read() )
                {
                    max = (int) reader[0];
                    if ( !ret.ContainsKey( max ) )
                    {
                        ret.Add( max, reader[1] );
                    }
                }

                int def = ( max / maxcount );
                //Console.WriteLine(max + " :" + maxcount + " :" + def + " :" + (max % maxcount) + " : " + (max / maxcount));
                if ( def > 0 )
                {
                    query = "Select PCBCOUNT, DATES from " + TABLE_NAME +
                              " where PCBCOUNT MOD " + def + " = 0 OR PCBCOUNT = " + min + " OR PCBCOUNT = " + max + " ORDER BY PCBCOUNT";
                    reader.Close();
                    comm.CommandText = query;
                    reader = comm.ExecuteReader();
                    int count = 0;
                    while ( reader.Read() )
                    {
                        if ( !ret.ContainsKey( reader[0] ) )
                        {
                            ret.Add( reader[0], reader[1] );
                            count++;
                            if ( count >= maxcount )
                            {
                                break;
                            }
                        }
                    }
                }
                reader.Close();
                comm.Dispose();
            }
            return ret;
        }

        public object[] Getables ( bool min, DateTime dates )
        {
            object[] ret = null;
            if ( openDB() )
            {
                string query = "Select TOP 1 PCBCOUNT, DATES  from " + TABLE_NAME + " where CDATE(DATES) " + ( min ? " > " : " < " ) + "CDATE(\'" + dates + "\') Order By PCBCOUNT " + ( min ? "ASC" : "DESC" );
                Console.WriteLine( query );
                OleDbCommand comm = new OleDbCommand( query, dbConnection );
                OleDbDataReader reader = comm.ExecuteReader();
                while ( reader.Read() )
                {
                    if ( ret == null )
                    {
                        ret = new object[2];
                    }
                    ret[0] = reader[0];
                    ret[1] = reader[1];
                }
                reader.Close();
                comm.Dispose();
            }
            return ret;
        }

        public int SetSeries ( int maxcount, int min, int max, Chart[] charts )
        {
            int max1 = -1;
            int pcbc = -1;
            if ( openDB() && maxcount > 1 )
            {

                maxcount = maxcount - 1;
                string query = null;

                OleDbCommand comm = null;// new OleDbCommand(query, dbConnection);
                OleDbDataReader reader = null;

                if ( max - min > maxcount )
                {
                    int def = ( max - min ) / maxcount;
                    int mod = min % maxcount;
                    query = "Select TOP " + maxcount + " * from " + TABLE_NAME +
                               " where (PCBCOUNT >= " + min + " AND PCBCOUNT <= " + max +
                                " AND PCBCOUNT MOD " + def + " = " + 0 + ") OR (PCBCOUNT = " + min + ") ORDER BY PCBCOUNT";
                    comm = new OleDbCommand( query, dbConnection );
                    reader = comm.ExecuteReader();

                    for ( int i = 0; i < charts.Length; i++ )
                    {
                        if ( charts[i] != null )
                        {
                            charts[i].Series[0].Points.Clear();
                            charts[i].Series[1].Points.Clear();
                            charts[i].Series[2].Points.Clear();
                            charts[i].Series[3].Points.Clear();
                            charts[i].Series[4].Points.Clear();
                            charts[i].Series[5].Points.Clear();
                        }
                    }

                    pcbc = 0;
                    while ( reader.Read() )
                    {
                        pcbc = (int) reader[0];

                        for ( int i = 0; i < charts.Length; i++ )
                        {
                            if ( charts[i] != null )
                            {
                                charts[i].Series[0].Points.AddXY( pcbc, reader[i * 9 + 5] );//pwi
                                charts[i].Series[1].Points.AddXY( pcbc, reader[i * 9 + 4] );//val
                                charts[i].Series[2].Points.AddXY( pcbc, 100, -100 );//pwi range
                                charts[i].Series[3].Points.AddXY( pcbc, reader[i * 9 + 3], reader[i * 9 + 2] );//val range
                                charts[i].Series[4].Points.AddXY( pcbc, reader[i * 9 + 14] );//cp
                                charts[i].Series[5].Points.AddXY( pcbc, reader[i * 9 + 15] );//cpk
                            }
                        }
                    }
                    if ( pcbc == 0 )
                    {
                        reader.Close();
                        query = null;
                    }
                }
                if ( query == null )
                {
                    query = "Select TOP " + maxcount + " * from " + TABLE_NAME +
                                       " where PCBCOUNT >= " + min + " AND PCBCOUNT <= " + max +
                                       " ORDER BY PCBCOUNT";

                    if ( comm == null )
                    {
                        comm = new OleDbCommand( query, dbConnection );
                    }
                    else
                    {
                        comm.CommandText = query;
                    }
                    reader = comm.ExecuteReader();

                    for ( int i = 0; i < charts.Length; i++ )
                    {
                        if ( charts[i] != null )
                        {
                            charts[i].Series[0].Points.Clear();
                            charts[i].Series[1].Points.Clear();
                            charts[i].Series[2].Points.Clear();
                            charts[i].Series[3].Points.Clear();
                            charts[i].Series[4].Points.Clear();
                            charts[i].Series[5].Points.Clear();
                        }
                    }

                    pcbc = 0;
                    while ( reader.Read() )
                    {
                        pcbc = (int) reader[0];

                        for ( int i = 0; i < charts.Length; i++ )
                        {
                            if ( charts[i] != null )
                            {
                                charts[i].Series[0].Points.AddXY( pcbc, reader[i * 9 + 5] );//pwi
                                charts[i].Series[1].Points.AddXY( pcbc, reader[i * 9 + 4] );//val
                                charts[i].Series[2].Points.AddXY( pcbc, 100, -100 );//pwi range
                                charts[i].Series[3].Points.AddXY( pcbc, reader[i * 9 + 3], reader[i * 9 + 2] );//val range
                                charts[i].Series[4].Points.AddXY( pcbc, reader[i * 9 + 14] );//cp
                                charts[i].Series[5].Points.AddXY( pcbc, reader[i * 9 + 15] );//cpk
                            }
                        }
                    }
                }

                if ( max1 != -1 && max1 < max )
                {
                    query = "Select * from " + TABLE_NAME +
                                    " where PCBCOUNT = " + max;
                    reader.Close();
                    comm.CommandText = query;
                    reader = comm.ExecuteReader();
                    pcbc = 0;
                    while ( reader.Read() )
                    {
                        pcbc = (int) reader[0];

                        for ( int i = 0; i < charts.Length; i++ )
                        {
                            if ( charts[i] != null )
                            {
                                charts[i].Series[0].Points.AddXY( pcbc, reader[i * 9 + 5] );//pwi
                                charts[i].Series[1].Points.AddXY( pcbc, reader[i * 9 + 4] );//val
                                charts[i].Series[2].Points.AddXY( pcbc, 100, -100 );//pwi range
                                charts[i].Series[3].Points.AddXY( pcbc, reader[i * 9 + 3], reader[i * 9 + 2] );//val range
                                charts[i].Series[4].Points.AddXY( pcbc, reader[i * 9 + 14] );//cp
                                charts[i].Series[5].Points.AddXY( pcbc, reader[i * 9 + 15] );//cpk
                            }
                        }
                    }
                }
                //series.Points.DataBindXY(reader, "PCBCOUNT", reader, "PWI");
                reader.Close();
                comm.Dispose();

            }
            return pcbc;
        }

        public void SetSeries ( int maxcount, int pcbcount, Chart[] charts )
        {
            if ( openDB() )
            {
                string query = query = "Select TOP " + maxcount + " * from " + TABLE_NAME +
                             " where PCBCOUNT >= " + ( pcbcount - maxcount + 1 ) + " ORDER BY PCBCOUNT";
                OleDbCommand comm = new OleDbCommand( query, dbConnection );
                OleDbDataReader reader = comm.ExecuteReader();

                for ( int i = 0; i < charts.Length; i++ )
                {
                    if ( charts[i] != null )
                    {
                        charts[i].Series[0].Points.Clear();
                        charts[i].Series[1].Points.Clear();
                        charts[i].Series[2].Points.Clear();
                        charts[i].Series[3].Points.Clear();
                        charts[i].Series[4].Points.Clear();
                        charts[i].Series[5].Points.Clear();
                    }
                }

                int pcbc = 0;
                while ( reader.Read() )
                {
                    pcbc = (int) reader[0];

                    for ( int i = 0; i < charts.Length; i++ )
                    {
                        if ( charts[i] != null )
                        {
                            charts[i].Series[0].Points.AddXY( pcbc, reader[i * 14 + 5] );//pwi
                            charts[i].Series[1].Points.AddXY( pcbc, reader[i * 14 + 4] );//val
                            charts[i].Series[2].Points.AddXY( pcbc, 100, -100 );//pwi range
                            charts[i].Series[3].Points.AddXY( pcbc, reader[i * 14 + 3], reader[i * 14 + 2] );//val range
                            charts[i].Series[4].Points.AddXY( pcbc, reader[i * 14 + 14] );//cp
                            charts[i].Series[5].Points.AddXY( pcbc, reader[i * 14 + 15] );//cpk
                        }
                    }
                }

                for ( int i = 0; i < charts.Length; i++ )
                {
                    if ( charts[i] != null && charts[i].Series[0].Points.Count > 0 )
                    {
                        DataPoint p = charts[i].Series[0].Points[0];
                        charts[i].ChartAreas[0].AxisX.Minimum = p.XValue;
                        charts[i].ChartAreas[0].AxisX.Maximum = pcbc;
                    }
                }
                //series.Points.DataBindXY(reader, "PCBCOUNT", reader, "PWI");
                reader.Close();
                comm.Dispose();
            }
        }
    }
}

