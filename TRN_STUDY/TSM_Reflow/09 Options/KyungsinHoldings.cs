using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow.opt.Kyungsin
{
    public class KyungsinHoldings
    {
        public enum Mode { DEFAULT }

        Mode _mode = Mode.DEFAULT;

        List<string> _okBarcodes = new List<string>();

        int COMPARE_POS = 0;
        int COMPARE_NUM = 2;

        public KyungsinHoldings( Mode mode, int compare_pos, int compare_num )
        {
            this._mode = mode;
            this.COMPARE_POS = compare_pos;
            this.COMPARE_NUM = compare_num;
        }

        public void RegisterOkBarcode( string fileName )
        {
            if( string.IsNullOrEmpty( fileName ) )
                return;
            string withoutExtender = fileName;
            string[] splitWords = withoutExtender.Split( '_' );
            _okBarcodes.Clear();
            for( int i = 0; i < splitWords.Length; i++ )
            {
                AddOkBarcode( splitWords[i].ToUpper().Trim().Substring( 0, 2 ) );
            }
        }

        public bool CheckBarcode( string barcode )
        {
            string comparingWords = SeparateComparingWords( barcode, COMPARE_POS, COMPARE_NUM );
            if( comparingWords == null )
            {
                return false;
            }

            for( int i = 0; i < _okBarcodes.Count; i++ )
            {
                if( string.Equals( _okBarcodes[i], barcode ) )
                {
                    return true;
                }
            }
            return false;
        }

        void AddOkBarcode( string barcode )
        {
            if( string.IsNullOrEmpty( barcode ) )
                return;
            _okBarcodes.Add( barcode );
        }

        string SeparateComparingWords( string barcode, int startPos, int digit )
        {
            if( string.IsNullOrEmpty( barcode ) )
            {
                return null;
            }
            return barcode.Substring( startPos, digit );
        }
    }
}
