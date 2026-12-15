using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using System.Collections;
using TsmReference;

namespace RTPM.Recipe
{
    public partial class RecipeSettingView : UserControl
    {
        private MainForm main;
        private CheckBox uiRamp1Criterion;
        private Label uiRamp1TimeHint;
        private bool updatingRamp1Criterion;
        private bool ramp1TimeCriterion;
        private decimal ramp1SlopeLcl = 1m;
        private decimal ramp1SlopeUcl = 3m;
        private decimal ramp1TimeLcl = 30m;
        private decimal ramp1TimeUcl = 120m;
        private string ramp1SlopeTitle;

        private Label[,] uitextWarningLimits = new Label[1, 2];

        private TextBox[,] uiRecipeTitles = new TextBox[Pv.SECTION_COUNT, 2];

        private Panel[] uiRecipePanels = new Panel[Pv.SECTION_COUNT];
        private CheckBox[] uiRecipeItemEnableds = new CheckBox[Pv.SECTION_COUNT];
        private CheckBox[] uiWarningLimitEnableds = new CheckBox[Pv.SECTION_COUNT];
        private NNumberUpDown[] uiRecipeMinTemps = new NNumberUpDown[Pv.SECTION_COUNT];
        private NNumberUpDown[] uiRecipeMaxTemps = new NNumberUpDown[Pv.SECTION_COUNT];
        private NNumberUpDown[] uiRecipeMinTimes = new NNumberUpDown[Pv.SECTION_COUNT];
        private NNumberUpDown[] uiRecipeMaxTimes = new NNumberUpDown[Pv.SECTION_COUNT];
        private NNumberUpDown[,] uiRcpSval1 = new NNumberUpDown[Pv.SECTION_COUNT, 2];
        private NNumberUpDown[,] uiRcpSval2 = new NNumberUpDown[Pv.SECTION_COUNT, 2];
        private NNumberUpDown[,] uiRecipeWarningLimits = new NNumberUpDown[Pv.SECTION_COUNT, 2];

        private bool[] recipeCheckBools = new bool[Pv.SECTION_COUNT];
        private double[,] RcpSval1s = new double[Pv.SECTION_COUNT, 2];
        private double[,] RcpSval2s = new double[Pv.SECTION_COUNT, 2];
        private string[,] recipeMinMaxTitles = new string[Pv.SECTION_COUNT, 2];

        public static string[,] KoreanRecipeTitles =
        {
            { "1차 승온 온도", "1차 승온 온도(기울기)" },
            { "예열 온도", "예열 시간"},
            { "2차 승온 온도", "2차 승온 온도(기울기)" },
            { "가열 온도", "가열 시간" },
            { "최고 온도", ""},
            { "냉각 온도", "냉각 온도(기울기)" }
        };

        public static string[,] EnglishRecipeTitles =
        {
            { "Soak Rising Temp", "Soak Rising Slope" },
            { "Soak Temp", "Soak Time"},
            { "Ramp Up Temp", "Ramp Up Slope" },
            { "Reflow Temp", "Reflow Time" },
            { "Max Temp", ""},
            { "Cooling Down Temp", "Cooling Down Slope" }
        };

        public int PwiLimitWithPercent => uiPwiLimitTxt.Value.ToInt();

        public RecipeSettingView(MainForm main)
        {
            InitializeComponent();

            MappingControlWithMembers();

            this.main = main;
            this.Dock = DockStyle.Fill;

            InitializeAll();

            InitImage();
        }

        public void MoveMainPanelToCenter()
        {
            var halfWidth = splitContainer1.Panel1.Width / 2;
            var halfHeight = splitContainer1.Panel1.Height / 2;

            uiRecipeSettingPanel.Location = new Point(halfWidth - (uiRecipeSettingPanel.Width / 2), halfHeight - (uiRecipeSettingPanel.Height / 2));
        }

        public void UpdateUI()
        {
            var recipe = main.Recipe;
            var unit = main.UiSettingPage.GetConveyorUnit();

            uiCvsTxt.Value = Convert.ToDecimal(MainForm.NotifyCVSValue(unit, recipe.SetCVSpeed));
            uiConveyorSpeedUnit.Text = CFG.GetCvsUnitString(unit);
            uiConveyorSpeedLimit.Value = recipe.SetCVLimit;
            uiPwiLimitTxt.Value = recipe.SetPWIPercent;

            for (int i = 0; i < uiRecipeItemEnableds.Length; i++)
            {
                uiRecipeItemEnableds[i].Checked = recipe.IsCheckRecipe[i];
            }

            for (int i = 0; i < uiRcpSval1.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval1.GetLength(1); j++)
                {
                    if (uiRcpSval1[i, j] != null)
                    {
                        uiRcpSval1[i, j].Value = recipe.SetRecipeTemps[i, j].ToDecimal();
                    }
                }
            }

            for (int i = 0; i < uiRcpSval2.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval2.GetLength(1); j++)
                {
                    if (uiRcpSval2[i, j] != null)
                    {
                        uiRcpSval2[i, j].Value = recipe.SetRecipeTimes[i, j].ToDecimal();
                    }
                }
            }

            for (int i = 0; i < uiRecipeTitles.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeTitles.GetLength(1); j++)
                {
                    if (uiRecipeTitles[i, j] != null)
                    {
                        uiRecipeTitles[i, j].Text = recipe.SetRecipeTitles[i, j];
                    }
                }
            }

            for (int i = 0; i < uiRecipeWarningLimits.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeTitles.GetLength(1); j++)
                {
                    if (uiRecipeWarningLimits[i, j] != null)
                    {
                        uiRecipeWarningLimits[i, j].Value = recipe.SetRecipWarningLimits[i, j];
                    }
                }
            }

            for (int i = 0; i < uiWarningLimitEnableds.Length; i++)
            {
                uiWarningLimitEnableds[i].Checked = recipe.IsCheckWarningLimit[i];
            }

            chkUsePeakTemp_spec6.Checked = recipe.UseCoolingTmpLclAsPeakTmp;
            chkRamp2_UsePeak.Checked = recipe.UseRamp2PeakTemp;
            chkUseMaxSlope_spec6.Checked = recipe.IsCoolDownTemUseMaxSlope;
            chkRamp2_UseSoak2Temp.Checked = recipe.Use2ndSoakTmpUclAsReflowTmpLcl;

            LoadRamp1Criterion(recipe);

            if (main.UiRecipePage != null)
            {
                main.SetRecipeOldValues();
            }

            UpdateUI_SecsGemEnabled();
        }

        public void UpdateUI_SecsGemEnabled()
        {
            if (main.Cfg.UseSecsGem)
            {
                chkRamp2_UseSoak2Temp.Visible = false;
                chkRamp2_UseSoak2Temp.Checked = false;

                chkUsePeakTemp_spec6.Visible = false;
                chkUsePeakTemp_spec6.Checked = false;
            }
            else
            {
                chkRamp2_UseSoak2Temp.Visible = true;
                chkUsePeakTemp_spec6.Visible = true;
            }
        }

        public void UpdateData()
        {
            var unit = main.UiSettingPage.GetConveyorUnit();
            var recipe = main.Recipe;
            CacheRamp1Criterion();

            recipe.SelectedAnalysisType = main.Cfg.SelectedAnalysisType;
            recipe.SetCVSpeed = MainForm.ConvertToCmPerMin(unit, uiCvsTxt.Value.ToDouble()); // cm/min으로 저장.
            recipe.SetCVLimit = uiConveyorSpeedLimit.Value.ToInt();
            recipe.SetPWIPercent = PwiLimitWithPercent;

            for (int i = 0; i < uiRecipeItemEnableds.Length; i++)
            {
                recipe.IsCheckRecipe[i] = uiRecipeItemEnableds[i].Checked;
            }

            for (int i = 0; i < uiRcpSval1.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval1.GetLength(1); j++)
                {
                    var updown = uiRcpSval1[i, j];
                    if (updown != null)
                    {
                        recipe.SetRecipeTemps[i, j] = updown.Value.ToDouble();
                    }
                }
            }

            for (int i = 0; i < uiRcpSval2.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval2.GetLength(1); j++)
                {
                    var updown = uiRcpSval2[i, j];
                    if (updown != null)
                    {
                        recipe.SetRecipeTimes[i, j] = i == 0
                            ? (j == 0 ? ramp1SlopeLcl : ramp1SlopeUcl).ToDouble()
                            : updown.Value.ToDouble();
                    }
                }
            }

            for (int i = 0; i < uiRecipeTitles.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeTitles.GetLength(1); j++)
                {
                    var tb = uiRecipeTitles[i, j];
                    if (tb != null)
                    {
                        recipe.SetRecipeTitles[i, j] = i == 0 && j == 1 ? ramp1SlopeTitle : tb.Text;
                    }
                }
            }

            for (int i = 0; i < uiWarningLimitEnableds.Length; i++)
            {
                recipe.IsCheckWarningLimit[i] = uiWarningLimitEnableds[i].Checked;
            }

            for (int i = 0; i < uiRecipeWarningLimits.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeWarningLimits.GetLength(1); j++)
                {
                    var updown = uiRecipeWarningLimits[i, j];
                    if (updown != null)
                    {
                        recipe.SetRecipWarningLimits[i, j] = Convert.ToInt32(updown.Value);
                    }
                }
            }

            recipe.UseCoolingTmpLclAsPeakTmp = chkUsePeakTemp_spec6.Checked;
            recipe.UseRamp2PeakTemp = chkRamp2_UsePeak.Checked;
            recipe.Use2ndSoakTmpUclAsReflowTmpLcl = GetUseSect4TempAsUpperBoundAtSect3();
            recipe.UseRamp1TimeCriterion = ramp1TimeCriterion;
            recipe.Ramp1TimeLcl = ramp1TimeLcl.ToDouble();
            recipe.Ramp1TimeUcl = ramp1TimeUcl.ToDouble();

        }

        public void SetTemps(int i, int j, double v)
        {
            if (uiRcpSval1[i, j] != null)
            {
                uiRcpSval1[i, j].Value = v.ToDecimal();
            }
        }

        public void SetTimes(int i, int j, double v)
        {
            if (uiRcpSval2[i, j] != null)
            {
                uiRcpSval2[i, j].Value = v.ToDecimal();
            }
        }

        public void SetConveyorSpeedUnit(int unit)
        {
            var oldUnit = CFG.GetCvsUnit(uiConveyorSpeedUnit.Text);
            var v = MainForm.ConvertToCmPerMin(oldUnit, uiCvsTxt.Value.ToDouble());
            uiCvsTxt.Value = (decimal)MainForm.NotifyCVSValue(unit, v);
            uiConveyorSpeedUnit.Text = CFG.GetCvsUnitString(unit);
        }

        public void SetWarningLimitEnableds(bool isVisible)
        {
            for (int i = 0; i < Pv.SECTION_COUNT; i++)
            {
                for (int j = 0; j < uiRecipeWarningLimits.GetLength(1); j++)
                {
                    uiRecipeWarningLimits[i, j].Visible = isVisible;
                    if (i < uitextWarningLimits.GetLength(0))
                    {
                        uitextWarningLimits[i, j].Visible = isVisible;
                    }
                }
                uiWarningLimitEnableds[i].Visible = isVisible;
            }
        }

        public void SetGlobalLanguage()
        {
            uiCvsLbl.Text = Langs.RECIPE_CV_SPEED;
            uiConveyorSpeedLimitLabel.Text = Langs.RECIPE_CV_LIMIT;
            chkRamp2_UseSoak2Temp.Text = Langs.RECIPE_USE_TO_REFLOW_TEMP;
            chkUsePeakTemp_spec6.Text = main.UiSettingPage.GetSelectedLanguage() == 1 ? uiRecipeTitles[4, 0].Text + "의 Peak 온도로 설정" : "Set " + uiRecipeTitles[4, 0].Text + "'s Peak Value";
            chkUseMaxSlope_spec6.Text = Langs.RECIPE_MAX_SLOPE_IN_RANGE;
            uiPwiLimitLbl.Text = "PWI " + Langs.RECIPE_LIMIT;
            uiPwiRange.Text = "PWI " + Langs.RECIPE_RANGE;
            uiSaveButton.Text = Langs.SETTING_SAVE;
            uiDefaultButton.Text = Langs.RECIPE_DEFAULT_NAME;
            UpdateRamp1CriterionLabels();

            for (int i = 0; i < uitextWarningLimits?.GetLength(0); i++)
            {
                for (int j = 0; j < uitextWarningLimits?.GetLength(1); j++)
                {
                    if (uitextWarningLimits[i, j] != null)
                        uitextWarningLimits[i, j].Text = j == 0 ? Langs.RECIPE_1ST_WARNING : Langs.RECIPE_2ND_WARNING;
                }
            }
        }

        public void SetRecipeTitlesToDefault()
        {
            for (int i = 0; i < uiRecipeTitles.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeTitles.GetLength(1); j++)
                {
                    if (uiRecipeTitles[i, j] != null)
                    {
                        uiRecipeTitles[i, j].Text = main.UiSettingPage.GetSelectedLanguage() == 1 ?
                            KoreanRecipeTitles[i, j] :
                            EnglishRecipeTitles[i, j];
                    }
                }
            }
            ramp1SlopeTitle = main.UiSettingPage.GetSelectedLanguage() == 1
                ? KoreanRecipeTitles[0, 1] : EnglishRecipeTitles[0, 1];
            UpdateRamp1CriterionLabels();
        }

        /// <summary>
        /// 레시피/검증 항목이 "활성화" 상태인지 반환한다.
        ///
        /// 이 메서드는 내부적으로 RecipeSettingView의 체크박스 배열(uiRecipeItemEnableds[index])의
        /// Checked 값을 그대로 반환한다.
        ///
        /// 중요:
        /// - 이 Checked 값은 단순 옵션 플래그가 아니라,
        ///   실시간 모니터링 화면에서 해당 항목의 출력(표/컬럼/그래프/값 표시)을 켜고 끄는 스위치로 사용된다.
        /// - 따라서 코드에서 uiRecipeItemEnableds[index].Checked = true/false 로 값을 바꾸면,
        ///   사용자가 체크박스를 클릭한 것과 동일하게 화면 출력이 즉시 변경될 수 있다
        ///   (CheckedChanged 이벤트에 의해 UI 리프레시/재계산이 트리거될 수 있음).
        ///
        /// index:
        /// - 0 ~ uiRecipeItemEnableds.Length-1
        /// </summary>
        public bool IsRecipeItemEnabled(int index)
        {
            return uiRecipeItemEnableds[index].Checked;
        }

        public bool IsResipeLimitChecks(int i)
        {
            return uiWarningLimitEnableds[i].Checked;
        }

        public bool ChkRamp2UsePeakTemp()
        {
            return chkRamp2_UsePeak.Checked;
        }

        public bool GetUseSect5TempAsLowerBoundAtSect6()
        {
            return chkUsePeakTemp_spec6.Checked;
        }

        public bool GetUseSect4TempAsUpperBoundAtSect3()
        {
            return chkRamp2_UseSoak2Temp.Checked;
        }

        public bool[] IsRecipeCheckBools()
        {
            for (int i = 0; i < uiRecipeItemEnableds.Length; i++)
            {
                recipeCheckBools[i] = uiRecipeItemEnableds[i].Checked;
            }
            return recipeCheckBools;
        }

        public double GetDoubleValue(NNumberUpDown ud)
        {
            try
            {
                if (ud != null)
                {
                    return ud.Value.ToDouble();
                }
            }
            catch (Exception)
            {
            }

            return 0;
        }

        public double[,] GetRecipeTemps()
        {
            for (int i = 0; i < uiRcpSval1.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval1.GetLength(1); j++)
                {
                    RcpSval1s[i, j] = uiRcpSval1[i, j]?.Value.ToDouble() ?? 0;
                }
            }
            return RcpSval1s;
        }

        public double[,] GetRecipeTimes()
        {
            for (int i = 0; i < uiRcpSval2.GetLength(0); i++)
            {
                for (int j = 0; j < uiRcpSval2.GetLength(1); j++)
                {
                    RcpSval2s[i, j] = uiRcpSval2[i, j]?.Value.ToDouble() ?? 0;
                }
            }
            return RcpSval2s;
        }

        public double GetConveyorSpeed()
        {
            int oldUnit = CFG.GetCvsUnit(uiConveyorSpeedUnit.Text);
            return MainForm.ConvertToCmPerMin(oldUnit, Convert.ToDouble(uiCvsTxt.Value));
        }

        public string[,] GetRecipeSectionTitles()
        {
            for (int i = 0; i < uiRecipeTitles.GetLength(0); i++)
            {
                for (int j = 0; j < uiRecipeTitles.GetLength(1); j++)
                {
                    if (uiRecipeTitles[i, j] != null)
                    {
                        recipeMinMaxTitles[i, j] = uiRecipeTitles[i, j].Text;
                    }
                }
            }
            return recipeMinMaxTitles;
        }

        public double GetSectRow1Lcl(int idx)
        {
            return GetDoubleValue(uiRecipeMinTemps[idx]);
        }

        public double GetSectRow1Ucl(int idx)
        {
            return GetDoubleValue(uiRecipeMaxTemps[idx]);
        }

        public double GetSectRow2Ucl(int idx)
        {
            return GetDoubleValue(uiRecipeMaxTimes[idx]);
        }

        public double GetSectRow2Lcl(int idx)
        {
            return GetDoubleValue(uiRecipeMinTimes[idx]);
        }

        public Hashtable GetRecipeTempsByReciepeTitle(string name)
        {
            Hashtable ht = new Hashtable();
            for (int i = 0; i < Pv.SECTION_COUNT; i++)
            {
                if (IsRecipeItemEnabled(i) && main.UiProfileDataView.IsRecipeItemEnabled(i))
                {
                    if (uiRecipeTitles[i, 0] != null || uiRecipeTitles[i, 1] != null)
                    {
                        if (uiRecipeTitles[i, 0].Text.Equals(name) || (i != 4 && uiRecipeTitles[i, 1].Text.Equals(name)))
                        {
                            ArrayList values = null;
                            if (!ht.ContainsKey(name))
                            {
                                values = new ArrayList();
                            }
                            else
                            {
                                values = (ArrayList)ht[name];
                            }
                            values.Add((i == 4 ? "" :
                                        i == 2 && GetUseSect4TempAsUpperBoundAtSect3() ? uiRecipeMinTemps[i].Value.ToString() :
                                        i == 3 ? uiRecipeMinTemps[i].Value.ToString() :
                                        (i == 5 && GetUseSect5TempAsLowerBoundAtSect6() ? "Max" : uiRecipeMinTemps[i].Value.ToString()) + "-" + uiRecipeMaxTemps[i].Value) + (i != 4 ? GetRealTimeInspectionUnit(i, true) : ""));
                            values.Add(i == 4 ? uiRecipeMinTemps[i].Value : uiRecipeMinTimes[i].Value);
                            values.Add(i == 4 ? uiRecipeMaxTemps[i].Value : uiRecipeMaxTimes[i].Value);
                            values.Add(GetRealTimeInspectionUnit(i, false));
                            ht.Add(name, values);
                        }
                    }
                }
            }
            return ht;
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            MoveMainPanelToCenter();

            base.OnClientSizeChanged(e);
        }

        protected void uiBtnDefaultName_Click(object sender, EventArgs e)
        {
            if (MsgBox2.ShowDialog(null, "RTPM", Langs.WouldYouLikeToContinue, Langs.BUTTON_YES, Langs.BUTTON_NO) == Langs.BUTTON_NO)
            {
                return;
            }

            SetRecipeTitlesToDefault();
        }

        protected void uiSaveButton_Click(object sender, EventArgs e)
        {
            if (nbxCool_SlopeLcl.Value > nbxCool_SlopeUcl.Value)
            {
                MsgBox2.ShowDialog(this, "RTPM", Langs.msg001, Langs.BUTTON_OK);
                var value = nbxCool_SlopeLcl.Value;
                nbxCool_SlopeLcl.Value = nbxCool_SlopeUcl.Value;
                nbxCool_SlopeUcl.Value = value;
                return;
            }

            if (MsgBox2.ShowDialog(this, "RTPM", Langs.WouldYouLikeToContinue, Langs.BUTTON_YES, Langs.BUTTON_NO) == Langs.BUTTON_NO)
            {
                return;
            }

            ApplySettings();
        }

        protected void uiRecipeZoneEnableds_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is CheckBox)
            {
                CheckBox check = (CheckBox)sender;
                for (int i = 0; i < uiRecipeItemEnableds.Length; i++)
                {
                    if (check.Equals(uiRecipeItemEnableds[i]))
                    {
                        uiRecipePanels[i].Enabled = check.Checked;
                        return;
                    }
                }
            }
        }

        protected void uiSect5_Validated(object sender, EventArgs e)
        {
            if (chkUsePeakTemp_spec6.Checked)
            {
                //updownCoolDownTemp1.Value = updownMaxTemp2.Value;
            }
        }

        protected void uiSect1_ValueChanged(object sender, EventArgs e)
        {
            if (updatingRamp1Criterion || ramp1TimeCriterion)
                return;
            var max = uiSect1Lcl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((uiSect1Ucl1.Value - uiSect1Lcl1.Value) / uiSect1Lcl2.Value);
            var min = uiSect1Ucl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((uiSect1Ucl1.Value - uiSect1Lcl1.Value) / uiSect1Ucl2.Value);
            uiSect1Lcl3.Text = double.IsInfinity(min) ? "Infinity" : Math.Abs((int)min).ToString();
            uiSect1Ucl3.Text = double.IsInfinity(max) ? "Infinity" : Math.Abs((int)max).ToString();
        }

        protected void uiSect3_VisibleChanged(object sender, EventArgs e)
        {
            var max = nbxRamp2_SlopeLcl.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((nbxRamp2_TempUcl.Value - nbxRamp2_TempLcl.Value) / nbxRamp2_SlopeLcl.Value);
            var min = nbxRamp2_SlopeUcl.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((nbxRamp2_TempUcl.Value - nbxRamp2_TempLcl.Value) / nbxRamp2_SlopeUcl.Value);
            lblRamp2_TimeLcl.Text = double.IsInfinity(min) ? "Infinity" : Math.Abs((int)min).ToString();
            lblRamp2_TimeUcl.Text = double.IsInfinity(max) ? "Infinity" : Math.Abs((int)max).ToString();
        }

        protected void uiSect6_ValueChanged(object sender, EventArgs e)
        {
            var max = nbxCool_SlopeLcl.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((nbxCool_TempUcl.Value - nbxCool_TempLcl.Value) / nbxCool_SlopeLcl.Value);
            var min = nbxCool_SlopeUcl.Value == 0 ? double.PositiveInfinity : Convert.ToDouble((nbxCool_TempUcl.Value - nbxCool_TempLcl.Value) / nbxCool_SlopeUcl.Value);
            lblCool_TimeLcl.Text = double.IsInfinity(min) ? "Infinity" : Math.Abs((int)min).ToString();
            lblCool_TimeUcl.Text = double.IsInfinity(max) ? "Infinity" : Math.Abs((int)max).ToString();
        }

        protected void uiPeakZoneTitle_TextChanged(object sender, EventArgs e)
        {
            chkUsePeakTemp_spec6.Text = main.UiSettingPage.GetSelectedLanguage() == 1 ? "Peak 온도로 설정" : "Set Max Temp";
        }

        protected void uiPeakTempEnabled_CheckedChanged(object sender, EventArgs e)
        {
            nbxCool_TempLcl.Visible = !chkUsePeakTemp_spec6.Checked;
            lblCool_TempTilde.Visible = !chkUsePeakTemp_spec6.Checked;

        }

        protected void uiReflowTempEnabled_CheckedChanged(object sender, EventArgs e)
        {
            SetRampUpUseToReflowTemp();
        }

        private void chkRamp2UsePeak_CheckedChanged(object sender, EventArgs e)
        {
            var enabled = chkRamp2_UsePeak.Checked;

            lblRamp2_TempTilde.Text = enabled ? "℃" : "~";
            nbxRamp2_TempUcl.Visible = !enabled;
            lblRamp2_TempUnit.Visible = !enabled;

            lblRamp2_TimeLcl.Visible = !enabled;
            lblRamp2_TimeTilde.Visible = !enabled;
            lblRamp2_TimeUcl.Visible = !enabled;
            lblRamp2_TimeUnit.Visible = !enabled;
        }

        public void ApplySettings()
        {
            var oldCvSpeed = main.Recipe.SetCVSpeed;

            if (!main.SaveRecipe())
                return;
            RefreshAppliedSettings(oldCvSpeed);
        }

        internal void RefreshAppliedSettings(double oldCvSpeed)
        {
            // 2026-09-16 ssy: 검사 조건 적용과 상단 저장/다른 이름 저장이 같은 갱신 경로를 사용한다.
            // 저장 후 다음 온도 수신이나 탭 전환을 기다리지 않고 머릿글·그래프·판정을 먼저 갱신한다.
            main.UiProfileDataView.SetHeaderValueAndRecipeViewCheck();

            // 컨베이어 속도는 프로파일 X축 거리 계산에 직접 사용되므로, 속도 변경 시 X좌표를 다시 만든다.
            if (Math.Abs(oldCvSpeed - main.Recipe.SetCVSpeed) > 0.0001d)
            {
                main.UiProfileDataView.SetCalibrationDataAndEnabled(true, true);
            }
            // 좌표 재구성 뒤의 판정값만 외부로 전달한다. 변경 전 표의 값은 먼저 보내지 않는다.
            main.UiProfileDataView.UpdateProfileChartSeries2(true);
            main.UiLogPage.DisplayUiSpcTextData();
            // 탭 이동 시 누적 정보의 검사 항목과 제목도 갱신하도록 이전 조건 비교값은 유지한다.
        }

        private void InitializeAll()
        {
            InitializeRamp1Criterion();
            MoveMainPanelToCenter();
            SetWarningLimitEnableds(main.UiSettingPage.IsUseWarningLimits());
        }

        private void InitializeRamp1Criterion()
        {
            // 2026-09-16 ssy: 기존 기울기 입력/단위 위치는 유지하고 시간 기준을 별도 선택한다.
            // 체크 해제는 종전 기울기 판정이며, 시간값을 기울기로 환산해 덮어쓰지 않는다.
            uiRamp1Criterion = new CheckBox
            {
                Name = "uiRamp1Criterion",
                Location = new Point(3, 47),
                Size = new Size(132, 18),
                Font = uiSect1Lcl2.Font,
                UseVisualStyleBackColor = true,
                TabIndex = 13
            };
            uiRamp1Criterion.CheckedChanged += Ramp1CriterionChanged;
            uiRamp1ZonePanel.Controls.Add(uiRamp1Criterion);
            uiRamp1TimeHint = new Label
            {
                Location = new Point(137, 47),
                Size = new Size(238, 18),
                Font = uiSect1Lcl2.Font,
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = false
            };
            uiRamp1ZonePanel.Controls.Add(uiRamp1TimeHint);
            if (components == null)
                components = new Container();
            var tooltip = new ToolTip(components);
            tooltip.SetToolTip(uiRamp1Criterion,
                "Unchecked: original slope limits (℃/s). Checked: independent time limits (sec).\n" +
                "해제: 기존 기울기 기준(℃/s). 선택: 설정 온도 범위의 통과 시간 기준(sec).\n" +
                "Time judging applies in RTPM. Legacy FDC slope fields keep slope-based judging.\n" +
                "시간 판정은 RTPM 기준입니다. 기존 FDC 기울기 항목은 기울기 기준을 유지합니다.");
            UpdateRamp1CriterionLabels();
        }

        private void LoadRamp1Criterion(RTPMsCustomPattern recipe)
        {
            updatingRamp1Criterion = true;
            try
            {
                ramp1SlopeLcl = recipe.SetRecipeTimes[0, 0].ToDecimal();
                ramp1SlopeUcl = recipe.SetRecipeTimes[0, 1].ToDecimal();
                ramp1TimeLcl = recipe.Ramp1TimeLcl.ToDecimal();
                ramp1TimeUcl = recipe.Ramp1TimeUcl.ToDecimal();
                ramp1SlopeTitle = recipe.SetRecipeTitles[0, 1];
                ramp1TimeCriterion = recipe.UseRamp1TimeCriterion;
                uiRamp1Criterion.Checked = ramp1TimeCriterion;
                DisplayRamp1Criterion();
            }
            finally { updatingRamp1Criterion = false; }
            uiSect1_ValueChanged(this, EventArgs.Empty);
            main.UiProfileDataView?.NotifyRamp1CriterionChanged();
        }

        private void CacheRamp1Criterion()
        {
            if (updatingRamp1Criterion) return;
            if (ramp1TimeCriterion)
            {
                ramp1TimeLcl = uiSect1Lcl2.Value;
                ramp1TimeUcl = uiSect1Ucl2.Value;
            }
            else
            {
                ramp1SlopeLcl = uiSect1Lcl2.Value;
                ramp1SlopeUcl = uiSect1Ucl2.Value;
                ramp1SlopeTitle = uiSect1Lbl2.Text;
            }
        }

        private void Ramp1CriterionChanged(object sender, EventArgs e)
        {
            if (updatingRamp1Criterion) return;
            CacheRamp1Criterion();
            ramp1TimeCriterion = uiRamp1Criterion.Checked;
            updatingRamp1Criterion = true;
            try { DisplayRamp1Criterion(); }
            finally { updatingRamp1Criterion = false; }
            uiSect1_ValueChanged(this, EventArgs.Empty);
            main.UiProfileDataView?.NotifyRamp1CriterionChanged();
        }

        private void DisplayRamp1Criterion()
        {
            // The two ranges are independent; switching units never converts
            // or overwrites the user's original slope limits.
            // 2026-09-16 ssy: 시간 직접 입력 시에도 기존 기울기 소수 1자리 설정은 보존한다.
            uiSect1Lcl2.Value = ramp1TimeCriterion ? ramp1TimeLcl : ramp1SlopeLcl;
            uiSect1Ucl2.Value = ramp1TimeCriterion ? ramp1TimeUcl : ramp1SlopeUcl;
            uiSect1Lcl2.Increment = uiSect1Ucl2.Increment = ramp1TimeCriterion ? 1m : 0.1m;
            if (!ramp1TimeCriterion && ramp1SlopeTitle != null)
                uiSect1Lbl2.Text = ramp1SlopeTitle;
            UpdateRamp1CriterionLabels();
        }

        private void UpdateRamp1CriterionLabels()
        {
            if (uiRamp1Criterion == null) return;
            bool korean = main.UiSettingPage.GetSelectedLanguage() == 1;
            uiRamp1Criterion.Text = korean ? "시간 기준 사용" : "Use time limits";
            uiRamp1Criterion.AccessibleName = uiRamp1Criterion.Text;
            uiRamp1ZoneUnit2.Visible = true;
            uiRamp1ZoneUnit2.Text = ramp1TimeCriterion ? "sec" : "℃/s";
            uiSect1Lbl2.ReadOnly = ramp1TimeCriterion;
            if (ramp1TimeCriterion)
                uiSect1Lbl2.Text = korean ? "1차 승온 시간" : "Soak Rising Time";
            uiSect1Lcl3.Visible = uiSect1Ucl3.Visible = label12.Visible =
                uiRamp1ZoneUnit3.Visible = !ramp1TimeCriterion;
            uiRamp1TimeHint.Visible = ramp1TimeCriterion;
            uiRamp1TimeHint.Text = korean ? "설정 온도 범위의 통과 시간" : "Time through set temperature range";
        }

        public bool IsRamp1TimeCriterionEnabled()
        {
            return ramp1TimeCriterion;
        }

        public double GetRamp1SlopeLcl()
        {
            return (ramp1TimeCriterion ? ramp1SlopeLcl : uiSect1Lcl2.Value).ToDouble();
        }

        public double GetRamp1SlopeUcl()
        {
            return (ramp1TimeCriterion ? ramp1SlopeUcl : uiSect1Ucl2.Value).ToDouble();
        }

        public bool ValidateRamp1TimeCriterion()
        {
            if (!ramp1TimeCriterion || (uiSect1Lcl2.Value > 0 &&
                uiSect1Ucl2.Value > uiSect1Lcl2.Value && uiSect1Ucl1.Value > uiSect1Lcl1.Value))
                return true;
            string message = main.UiSettingPage.GetSelectedLanguage() == 1
                ? "승온 시간 기준은 0 < 최소 시간 < 최대 시간, 최소 온도 < 최대 온도로 설정하세요."
                : "For rising time, set 0 < minimum time < maximum time and minimum temperature < maximum temperature.";
            MsgBox2.ShowDialog(this, "RTPM", message, Langs.BUTTON_OK);
            return false;
        }

        private void MappingControlWithMembers()
        {
            uiRecipeItemEnableds[0] = uiSect1Enabled;
            uiRecipeItemEnableds[1] = uiSect2Enabled;
            uiRecipeItemEnableds[2] = uiSect3Enabled;
            uiRecipeItemEnableds[3] = uiSect4Enabled;
            uiRecipeItemEnableds[4] = uiSect5Enabled;
            uiRecipeItemEnableds[5] = uiSect6Enabled;

            uiRcpSval1[0, 0] = uiSect1Lcl1;
            uiRcpSval1[0, 1] = uiSect1Ucl1;
            uiRcpSval1[1, 0] = uiSect2Lcl1;
            uiRcpSval1[1, 1] = uiSect2Ucl1;
            uiRcpSval1[2, 0] = nbxRamp2_TempLcl;
            uiRcpSval1[2, 1] = nbxRamp2_TempUcl;
            uiRcpSval1[3, 0] = uiSect4Lcl1;
            uiRcpSval1[3, 1] = uiSect4Lcl1;
            uiRcpSval1[4, 0] = uiSect5Lcl1;
            uiRcpSval1[4, 1] = uiSect5Ucl1;
            uiRcpSval1[5, 0] = nbxCool_TempLcl;
            uiRcpSval1[5, 1] = nbxCool_TempUcl;

            uiRcpSval2[0, 0] = uiSect1Lcl2;
            uiRcpSval2[0, 1] = uiSect1Ucl2;
            uiRcpSval2[1, 0] = uiSect2Lcl2;
            uiRcpSval2[1, 1] = uiSect2Ucl2;
            uiRcpSval2[2, 0] = nbxRamp2_SlopeLcl;
            uiRcpSval2[2, 1] = nbxRamp2_SlopeUcl;
            uiRcpSval2[3, 0] = uiSect4Lcl2;
            uiRcpSval2[3, 1] = uiSect4Ucl2;
            uiRcpSval2[4, 0] = null;
            uiRcpSval2[4, 1] = null;
            uiRcpSval2[5, 0] = nbxCool_SlopeLcl;
            uiRcpSval2[5, 1] = nbxCool_SlopeUcl;

            uiRecipeTitles[0, 0] = uiSect1Lbl1;
            uiRecipeTitles[0, 1] = uiSect1Lbl2;
            uiRecipeTitles[1, 0] = uiSect2Lbl1;
            uiRecipeTitles[1, 1] = uiSect2Lbl2;
            uiRecipeTitles[2, 0] = txtRamp2_Name1;
            uiRecipeTitles[2, 1] = txtRamp2_Name2;
            uiRecipeTitles[3, 0] = uiSect4Lbl1;
            uiRecipeTitles[3, 1] = uiSect4Lbl2;
            uiRecipeTitles[4, 0] = uiSect5Lbl1;
            uiRecipeTitles[4, 1] = null;
            uiRecipeTitles[5, 0] = lblCool_TempName;
            uiRecipeTitles[5, 1] = lblCool_SlopeName;

            uiWarningLimitEnableds[0] = checkBox1;
            uiWarningLimitEnableds[1] = checkBox2;
            uiWarningLimitEnableds[2] = checkBox3;
            uiWarningLimitEnableds[3] = checkBox4;
            uiWarningLimitEnableds[4] = checkBox5;
            uiWarningLimitEnableds[5] = checkBox6;

            uiRecipeWarningLimits[0, 0] = nNumberUpDown1;
            uiRecipeWarningLimits[0, 1] = nNumberUpDown2;
            uiRecipeWarningLimits[1, 0] = nNumberUpDown4;
            uiRecipeWarningLimits[1, 1] = nNumberUpDown3;
            uiRecipeWarningLimits[2, 0] = nNumberUpDown6;
            uiRecipeWarningLimits[2, 1] = nNumberUpDown5;
            uiRecipeWarningLimits[3, 0] = nNumberUpDown8;
            uiRecipeWarningLimits[3, 1] = nNumberUpDown7;
            uiRecipeWarningLimits[4, 0] = nNumberUpDown10;
            uiRecipeWarningLimits[4, 1] = nNumberUpDown9;
            uiRecipeWarningLimits[5, 0] = nNumberUpDown12;
            uiRecipeWarningLimits[5, 1] = nNumberUpDown11;

            uitextWarningLimits[0, 0] = label27;
            uitextWarningLimits[0, 1] = label41;

            uiRecipePanels[0] = uiRamp1ZonePanel;
            uiRecipePanels[1] = uiSoakZonePanel;
            uiRecipePanels[2] = uiRamp2ZonePanel;
            uiRecipePanels[3] = uiReflowZonePanel;
            uiRecipePanels[4] = uiPeakZonePanel;
            uiRecipePanels[5] = uiCoolZonePanel;

            uiRecipeMinTemps[0] = uiSect1Lcl1;
            uiRecipeMinTemps[1] = uiSect2Lcl1;
            uiRecipeMinTemps[2] = nbxRamp2_TempLcl;
            uiRecipeMinTemps[3] = uiSect4Lcl1;
            uiRecipeMinTemps[4] = uiSect5Lcl1;
            uiRecipeMinTemps[5] = nbxCool_TempLcl;

            uiRecipeMaxTemps[0] = uiSect1Ucl1;
            uiRecipeMaxTemps[1] = uiSect2Ucl1;
            uiRecipeMaxTemps[2] = nbxRamp2_TempUcl;
            uiRecipeMaxTemps[3] = uiSect4Lcl1;
            uiRecipeMaxTemps[4] = uiSect5Ucl1;
            uiRecipeMaxTemps[5] = nbxCool_TempUcl;

            uiRecipeMinTimes[0] = uiSect1Lcl2;
            uiRecipeMinTimes[1] = uiSect2Lcl2;
            uiRecipeMinTimes[2] = nbxRamp2_SlopeLcl;
            uiRecipeMinTimes[3] = uiSect4Lcl2;
            uiRecipeMinTimes[4] = null;
            uiRecipeMinTimes[5] = nbxCool_SlopeLcl;

            uiRecipeMaxTimes[0] = uiSect1Ucl2;
            uiRecipeMaxTimes[1] = uiSect2Ucl2;
            uiRecipeMaxTimes[2] = nbxRamp2_SlopeUcl;
            uiRecipeMaxTimes[3] = uiSect4Ucl2;
            uiRecipeMaxTimes[4] = null;
            uiRecipeMaxTimes[5] = nbxCool_SlopeUcl;
        }

        private void SetRampUpUseToReflowTemp()
        {
            var enabled = chkRamp2_UseSoak2Temp.Checked;

            lblRamp2_TempTilde.Text = enabled ? "℃" : "~";

            nbxRamp2_TempUcl.Visible = !enabled;
            lblRamp2_TempUnit.Visible = !enabled;
            uiRamp2_SlopeUnit.Text = enabled ? "sec" : "℃/s";

            lblRamp2_TimeLcl.Visible = !enabled;
            lblRamp2_TimeUcl.Visible = !enabled;
            lblRamp2_TimeTilde.Visible = !enabled;
            lblRamp2_TimeUnit.Visible = !enabled;
        }

        private string GetRealTimeInspectionUnit(int index, bool isTemp)
        {
            if (isTemp)
            {
                if (index == 3)
                {
                    return "℃↑";
                }
                else
                {
                    return "℃";
                }
            }
            else
            {
                if (index == 0 || index == 2 || index == 5)
                {
                    if (index == 0 && ramp1TimeCriterion)
                        return "sec";
                    //if( index == 2 && Use2ndSoakTmpUclAsReflowTmpLcl() )
                    //{
                    //    return "sec";
                    //}
                    return "℃/s";
                }
                else if (index == 1 || index == 3)
                {
                    return "sec";
                }
                else
                {
                    return "℃";
                }
            }
        }

        public static bool[] ComputeProfileResult_Seilieco(
            int areaIdx,
            double peakTmp,
            double foundLbTemp,
            double foundUbTemp,
            double foundLbTime,
            double foundUbTime,
            out double[] results,
            double lslTemp,
            double uslTemp,
            double lslTime,
            double uslTime,
            int slPwi)
        {
            results = new double[3];
            bool[] retVals = { false, false, false };

            switch (areaIdx)
            {
                case Pv.SECT1:
                    {
                        double slDiffTime = uslTime - lslTime;
                        double halfSlDiffTime = slDiffTime * 0.5;

                        results[0] = foundUbTime - foundLbTime;
                        results[2] = (foundUbTemp - foundLbTemp) / results[0];
                        results[1] = 100d * (results[2] - (lslTime + halfSlDiffTime)) / halfSlDiffTime;
                    }
                    break;
                case Pv.SECT2:
                    {
                        double rcpTimeDiff = uslTime - lslTime;
                        double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                        results[0] = foundUbTime - foundLbTime;
                        results[2] = (foundUbTemp - foundLbTemp) / results[0];
                        results[1] = 100d * (results[0] - (lslTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;
                    }
                    break;
                case Pv.SECT3:
                    {
                        double rcpTimeDiff = uslTime - lslTime;
                        double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                        results[0] = foundUbTime - foundLbTime;
                        results[2] = (foundUbTemp - foundLbTemp) / results[0];
                        results[1] = 100d * (results[2] - (lslTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;
                    }
                    break;
                case Pv.SECT4:
                    {
                        double rcpTimeDiff = uslTime - lslTime;
                        double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                        results[0] = foundUbTime - foundLbTime;
                        results[2] = (foundUbTemp - foundLbTemp) / results[0];
                        results[1] = 100d * (results[0] - (lslTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;
                    }
                    break;
                case Pv.SECT5:
                    {
                        double rcpTmpDiff = uslTemp - lslTemp;
                        double rcpTmpDiffHalf = rcpTmpDiff * 0.5;

                        results[0] = peakTmp;
                        results[2] = 0d;
                        results[1] = 100d * (results[0] - (lslTemp + rcpTmpDiffHalf)) / rcpTmpDiffHalf;
                    }
                    break;
                case Pv.SECT6:
                    {
                        double rcpTimeDiff = uslTime - lslTime;
                        double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                        results[0] = foundUbTime - foundLbTime;
                        results[2] = (foundUbTemp - foundLbTemp) / results[0];
                        results[1] = 100d * (results[2] - (lslTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;
                    }
                    break;
            }

            retVals[2] = slPwi >= Math.Abs(results[1]);

            return retVals;
        }

        public bool[] AnalyzeProfile_Seilieco(int areaIdx, decimal _analMinTime, decimal _analMaxTime, decimal _peakTmp, out double[] results, double[,,] _foundBoundaryTmps, int _ch)
        {
            var min = _analMinTime;
            var max = _analMaxTime;

            var foundTempLsl = (decimal)_foundBoundaryTmps[_ch, areaIdx, 0];
            if (areaIdx == Pv.SECT6 && GetUseSect5TempAsLowerBoundAtSect6())
            {
                foundTempLsl = _peakTmp;
            }
            var foundTempUsl = (decimal)_foundBoundaryTmps[_ch, areaIdx, 1];
            if (areaIdx == Pv.SECT3 && GetUseSect4TempAsUpperBoundAtSect3())
            {
                foundTempUsl = (decimal)_foundBoundaryTmps[_ch, Pv.SECT4, 0];
            }

            bool[] retVals = ComputeProfileResult_Seilieco(
                areaIdx,
                (double)_peakTmp,
                (double)foundTempLsl,
                (double)foundTempUsl, //_foundBoundaryTmps[_ch, areaIdx, 1],
                (double)_analMinTime,
                (double)_analMaxTime,
                out results,
                GetDoubleValue(uiRecipeMinTemps[areaIdx]),
                GetDoubleValue(uiRecipeMaxTemps[areaIdx]),
                GetDoubleValue(uiRecipeMinTimes[areaIdx]),
                GetDoubleValue(uiRecipeMaxTimes[areaIdx]),
                PwiLimitWithPercent);

            int errorindex = 0;
            if (areaIdx == (int)Pv.SECT1 || areaIdx == (int)Pv.SECT3 || areaIdx == (int)Pv.SECT6)
                errorindex = 2;

            if (retVals[2])
            {
                decimal secondLimit = main.UiSettingPage.IsUseWarningLimits() ?
                    uiWarningLimitEnableds[areaIdx].Checked ?
                    (decimal)GetDoubleValue(uiRecipeWarningLimits[areaIdx, 1]) : 0m : 0m;
                retVals[1] = min + secondLimit <= (decimal)results[errorindex] && max - secondLimit >= (decimal)results[errorindex];
            }

            if (retVals[1])
            {
                decimal firstLimit = main.UiSettingPage.IsUseWarningLimits() ?
                    uiWarningLimitEnableds[areaIdx].Checked ?
                    (decimal)GetDoubleValue(uiRecipeWarningLimits[areaIdx, 0]) : 0m : 0m;
                retVals[0] = ((min + firstLimit) <= (decimal)results[errorindex]) && ((max - firstLimit) >= (decimal)results[errorindex]);
            }

            return retVals;
        }

    }
}


