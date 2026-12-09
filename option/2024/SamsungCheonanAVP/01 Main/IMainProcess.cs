using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SamsungCheonanAVP
{
    public interface IMainProcess
    {
        Task<bool?> AskPermissionToCreateRecipe(JOB jobData);
        Task<bool?> AskPermissionToModifyRecipe(JOB jobData);
        Task<bool?> AskPermissionToDeleteRecipe(JOB jobData);
    }
}
