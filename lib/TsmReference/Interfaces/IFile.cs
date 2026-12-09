using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public interface IFile
    {
        bool Load( string filePath );
        bool Save( string filePath );
        bool Delete( string filePath );
    }
}
