using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TsmReference;

namespace DongAElectricParts.Config
{
    // 레시피에서 레시피 <-> 모델명 매칭을 위해 사용
    public class RecipeModelConfig
    {
        private static readonly object setLocker = new object();
        private static readonly object getLocker = new object();
        private static readonly string filePath = @"Settings\DongAElectricParts\RecipeModel.cfg";
        private static RecipeModelConfig _dat;

        public List<RecipeModelInfo> RecipeModelList { get; set; } = new List<RecipeModelInfo>();

        public static RecipeModelConfig Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (getLocker)
                    {
                        JSON.FrJsonFile(out _dat, filePath);

                        if (_dat == null) { _dat = new RecipeModelConfig(); }
                        if (_dat.RecipeModelList == null) { _dat.RecipeModelList = new List<RecipeModelInfo>(); }
                    }
                }
                return _dat;
            }
        }

        public static void Set()
        {
            if (_dat != null)
            {
                lock (setLocker)
                {
                    JSON.ToJsonFile(_dat, filePath);
                }
            }
        }

    }

    public class RecipeModelInfo
    {
        public string RecipeName { get; set; }
        public List<string> ModelNameList { get; set; }

        public RecipeModelInfo()
        {
            ModelNameList = new List<string>();
        }
    }

}
