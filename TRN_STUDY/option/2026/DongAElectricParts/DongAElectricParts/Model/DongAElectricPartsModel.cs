using DongAElectricParts.Config;
using DongAElectricParts.View;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DongAElectricParts.Model
{
    public class DongAElectricPartsModel : IDisposable
    {
        public event EventHandler<string> LogOccurred;
        public event EventHandler<bool> MesStateChanged;
        public event EventHandler<List<string>> RecipeFound;

        public DongAElectricPartsCognexModel CognexModel { get; set; }

        public CultureInfo CultureInfo { get; set; }

        public DongAElectricPartsModel()
        {
            CognexModel = new DongAElectricPartsCognexModel();
            CognexModel.LogOccurred += CognexModel_LogOccurred;
            CognexModel.ModelCodeChanged += CognexModel_ModelCodeChanged;
        }

        public void UseMesStateChange(bool used)
        {
            OnMesStateChanged(used);
        }
        private void OnMesStateChanged(bool used)
        {
            MesStateChanged?.Invoke(this, used);
        }

        private void CognexModel_ModelCodeChanged(object sender, string modelCode)
        {
            Processing(modelCode);
        }
        private void Processing(string modelCode)
        {
            if (!DongAElectricPartsConfig.Get.UseMes) { return; }

            OnLogOccurred($"Model Code: {modelCode}");
            if (modelCode == "NG") { return; }

            // CG12 2606050468 -> CG12
            string[] spliteTempBarcodeArray = modelCode.Split(' ');
            modelCode = spliteTempBarcodeArray[0];

            // 261019 jdh 레시피 목록을 찾게 변경
            // 모델명을 가지고있는 레시피 찾기
            //string recipeName = FindRecipe(modelCode);
            List<string> recipeNames = FindRecipe(modelCode);
            if (recipeNames.Count <= 0)
            {
                // 레시피를 찾지 못함
                OnLogOccurred($"Recipe Not Found.");
            }
            else
            {
                // 레시피를 찾음
                OnLogOccurred($"Found Recipe Name: {string.Join(",", recipeNames)}");
                OnRecipeFound(recipeNames);
            }
        }
        private void OnRecipeFound(List<string> recipeNames)
        {
            RecipeFound?.Invoke(this, recipeNames);
        }

        private List<string> FindRecipe(string barcode)
        {
            List<string> recipeNames = new List<string>();
            var recipeModelList = RecipeModelConfig.Get.RecipeModelList;
            for (int i = 0; i < recipeModelList.Count; i++)
            {
                for (int j = 0; j < recipeModelList[i].ModelNameList.Count; j++)
                {
                    if (barcode == recipeModelList[i].ModelNameList[j])
                    {
                        recipeNames.Add(recipeModelList[i].RecipeName);
                        break;
                    }
                }
            }
            return recipeNames;
        }

        private void CognexModel_LogOccurred(object sender, string msg)
        {
            OnLogOccurred(msg);
        }
        private void OnLogOccurred(string msg)
        {
            LogOccurred?.Invoke(this, msg);
        }

        public void Dispose()
        {
            CognexModel.Dispose();
        }

    }
}
