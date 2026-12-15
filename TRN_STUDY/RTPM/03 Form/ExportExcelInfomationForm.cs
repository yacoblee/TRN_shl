using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using Excel = Microsoft.Office.Interop.Excel;
using RTPM.Controls;
using System.Threading;
using System.Diagnostics;

namespace RTPM.RunProfile
{
    public partial class ExportExcelInformationForm : Form
    {
        private const int EXCEL_COLUMN_SIZE = 53;
        private Size ImageSize1 = new Size( 320, 177 );

        private MainForm main;

        private CFG _cfg;

        private ProfileDataView runProfile;
        private int tcindex;
        private bool isSamsungWireless;
        private bool completeProgressBar;
        private DataGridView specs;

        private int processCount;

        private TextBox[] ExcelExportSettings = new TextBox[9];

        public ExportExcelInformationForm(MainForm main, ProfileDataView runProfile, CFG properties, bool isSamsungWireless, DataGridView specs)
        {
            InitializeComponent();
            InitComponents();

            this.main = main;
            this.runProfile = runProfile;
            this._cfg = properties;
            this.isSamsungWireless = isSamsungWireless;
            this.specs = specs;

            NotifyToView();
        }

        private void InitComponents()
        {
            int i = 0;

            ExcelExportSettings[i++] = textOven;
            ExcelExportSettings[i++] = textProduct;
            ExcelExportSettings[i++] = textUser;
            ExcelExportSettings[i++] = textSign1;
            ExcelExportSettings[i++] = textSign2;
            ExcelExportSettings[i++] = textSign3;
            ExcelExportSettings[i++] = textSign4;
            ExcelExportSettings[i++] = textSign5;
            ExcelExportSettings[i++] = textLeedFreeMark;
        }

        private void NotifyToView()
        {
            for (int i = 0; i < _cfg.SetExcelReportSettings.Length; i++)
            {
                ExcelExportSettings[i].Text = _cfg.SetExcelReportSettings[i].ToString();
            }

            if (textLeedFreeMark.Text.Length > 0 && File.Exists(textLeedFreeMark.Text))
            {
                SetImagePictureBox(textLeedFreeMark.Text);
            }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            InitProgressBar();

            _cfg.SetLeedMark = textLeedFreeMark.Text;

            _cfg = CFG.Get(main.GetProgramType() != Program.DUAL_REAR_PROGRAMS);

            for (int i = 0; i < ExcelExportSettings.Length; i++)
            {
                _cfg.SetExcelReportSettings[i] = ExcelExportSettings[i].Text;
            }

            try
            {
                if (Export())
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                }

                Process[] afterProcess = Process.GetProcessesByName( "EXCEL.EXE" );
                if ((afterProcess.Length - processCount) > 0)
                {
                    InitProgressBar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel Export Error." + ex.Message);
            }
        }

        private bool Export()
        {
            completeProgressBar = false;
            SaveFileDialog save = new SaveFileDialog();
            save.CreatePrompt = true;
            save.OverwritePrompt = true;
            save.DefaultExt = "*.xls";
            save.Filter = "Excel Files (*.xls)|*.xls";
            save.InitialDirectory = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
            string date = DateTime.Now.ToString( "yyyy-MM-dd_" );
            save.FileName = textProduct.Text.Length > 0 ? date + textProduct.Text : date + "RTPM_Report";


            Process[] process = Process.GetProcessesByName( "EXCEL.EXE" );
            processCount = process.Length;

            if (save.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    object missingType = Type.Missing;
                    Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    Excel.Workbook excelBook = excelApp.Workbooks.Add( missingType );
                    Excel.Worksheet excelWorksheet = (Excel.Worksheet) excelBook.Worksheets.get_Item( 1 );
                    excelApp.Visible = false;

                    for (int i = 1; i < EXCEL_COLUMN_SIZE; i++)
                    {
                        if (isSamsungWireless)
                        {
                            if (i == 1 || i == 42)
                            {
                                excelWorksheet.get_Range(NTA(i).ToString() + "1").ColumnWidth = 0.7f;
                            }
                            else if (i == 23 || i == 24)
                            {
                                excelWorksheet.get_Range(NTA(i).ToString() + "1").ColumnWidth = 1.25f;
                            }
                            else
                            {
                                excelWorksheet.get_Range(NTA(i).ToString() + "1").ColumnWidth = 3f;
                            }
                        }
                        else
                        {
                            if (i == 1 || i == 9 || i == 10 || i == 16 || i == 21 || i == 22 || i == 27 || i == 28 || i == 34 || i == 39 || i == 40 || i == 52)
                            {
                                excelWorksheet.get_Range(NTA(i).ToString() + "1").ColumnWidth = 0.7f;
                            }
                            else
                            {
                                excelWorksheet.get_Range(NTA(i).ToString() + "1").ColumnWidth = 3f;
                            }
                        }
                    }

                    for (int i = 1; i < 50; i++)
                    {
                        if (isSamsungWireless)
                        {
                            if (i == 1)
                            {
                                excelWorksheet.get_Range(NTA(1).ToString() + (i).ToString()).RowHeight = 11f;
                            }
                            else if (i == 2 || i == 3 || i == 4 || i == 21 || i == 35 || i == 50)
                            {
                                excelWorksheet.get_Range(NTA(1).ToString() + (i).ToString()).RowHeight = 7f;
                            }
                            else if (i == 17 || i == 20 || i == 22 || i == 28)
                            {
                                excelWorksheet.get_Range(NTA(1).ToString() + (i).ToString()).RowHeight = 12f;
                            }
                            else if ((i >= 5 && i <= 16) || (i >= 18 && i <= 19) || (i >= 23 && i <= 50))
                            {
                                excelWorksheet.get_Range(NTA(1).ToString() + (i).ToString()).RowHeight = 12f;
                            }
                        }
                        else
                        {
                            if (i == 8 | i == 13 | i == 23 || i == 31 || i == 43)
                            {
                                excelWorksheet.get_Range(NTA(1).ToString() + (i).ToString()).RowHeight = 5f;
                            }
                        }
                    }

                    progressBar1.Visible = true;
                    if (isSamsungWireless)
                    {
                        ExportCellsToSamsung(excelApp, excelWorksheet);
                    }
                    else
                    {
                        ExportCells(excelApp, excelWorksheet);
                    }
                    PageSetup(excelWorksheet);
                    excelBook.SaveAs(@save.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal, missingType, missingType, missingType, missingType, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlNoChange, missingType, missingType, missingType, missingType, missingType);

                    excelApp.Visible = true;
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                    excelApp = null;
                    excelBook = null;
                    excelWorksheet = null;

                    completeProgressBar = true;

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Excel Export Error." + ex.Message);
                    Console.WriteLine(ex.StackTrace);
                    return false;
                }
                finally
                {
                    GC.Collect();
                }
            }
            else
            {
                return false;
            }

        }

        private void PageSetup(Excel.Worksheet excelWorksheet)
        {
            Excel.PageSetup ps = excelWorksheet.PageSetup;
            ps.Orientation = Excel.XlPageOrientation.xlLandscape;
            ps.LeftMargin = 0f;
            ps.RightMargin = 0f;
            ps.TopMargin = 0f;
            ps.BottomMargin = 0f;
            ps.CenterHorizontally = true;
            ps.CenterVertically = true;
            ps.Zoom = false;
            ps.FitToPagesTall = 1;
            ps.FitToPagesWide = 1;
        }

        private void ExportCellsToSamsung(Excel.Application excelApp, Excel.Worksheet excelWorksheet)
        {
            //processDialog.SetProgressBar(0);

            Excel.Range CurrentRange = excelWorksheet.get_Range( "B1", "AH2" ); //RTPM 실시간 프로파일 인쇄화면
            CellSettings(CurrentRange, true, true, 15f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B3", "AA4"); // 제품명 타이틀
            CellSettings(CurrentRange, true, true, 13f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            float defaultSize = 7f;
            CurrentRange = excelWorksheet.get_Range("AD3", "AP4"); // 날짜
            CurrentRange.NumberFormat = "yyyy-mm-dd h:mm:ss";
            CellSettings(CurrentRange, true, true, 9f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B5", "AC28"); // 그래프
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            GetClipBoardImage(runProfile.GetChartCaptureImage(), new Size(784, 377), excelWorksheet, CurrentRange);

            CurrentRange = excelWorksheet.get_Range("AE5", "AG5"); // 오븐이름
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH5", "AM5"); // 오븐이름 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN5", "AO5"); // pwi
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE6", "AG6"); // 제품명
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH6", "AM6"); // 제품명 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN6", "AO6"); // pwi value
            CellSettings(CurrentRange, true, true, 9f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE7", "AG7"); // 엔지니어
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH7", "AO7"); // 엔지니어 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE9", "AO16"); // Measure Result value
            CellSettings(CurrentRange, false, true, 6f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE17", "AO22"); // sign notice 
            CellSettings(CurrentRange, true, true, 6f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);
            //processDialog.SetProgressBar(5);

            defaultSize = 7f;
            CurrentRange = excelWorksheet.get_Range("AE23", "AE28"); // 결재 
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF23", "AG23"); // 담당
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH23", "AI23"); // 검토
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ23", "AK23"); // 승인1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL23", "AM23"); // 승인2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN23", "AO23"); // 승인3
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF24", "AG27"); // 담당 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH24", "AI27"); // 검토 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ24", "AK27"); // 승인1 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL24", "AM27"); // 승인2 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN24", "AO27"); // 승인3 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF28", "AG28"); // 담당 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH28", "AI28"); // 검토 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ28", "AK28"); // 승인1 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL28", "AM28"); // 승인2 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN28", "AO28"); // 승인3 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B30", "AO30"); // Zone Temp(℃)
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B31", "D31"); // Zone
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B32", "D32"); // TOP
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B33", "D33"); // BOT
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B34", "D34"); // 컨베이어 속도
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD36", "AD46"); // empty
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE36", "AO46"); // MARK
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            GetClipBoardImage(pictureBox1.Image, ImageSize1, excelWorksheet, CurrentRange);

            // - 20ch
            CurrentRange = excelWorksheet.get_Range("E31", "F31"); // TC1 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G31", "H31"); // TC2 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("I31", "J31"); // TC3 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("K31", "L31"); // TC4 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M31", "N31"); // TC5 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("O31", "P31"); // TC6 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Q31", "R31"); // TC7 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("S31", "T31"); // TC8 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("U31", "V31"); // TC9 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W31", "Y31"); // TC10 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Z31", "AA31"); // TC11 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AB31", "AC31"); // TC12 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD31", "AE31"); // TC13 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF31", "AG31"); // TC14 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH31", "AI31"); // TC15 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ31", "AK31"); // TC16 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL31", "AM31"); // TC17 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN31", "AO31"); // TC18 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("E32", "F32"); // TZ1 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G32", "H32"); // TZ2 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("I32", "J32"); // TZ3  value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("K32", "L32"); // TZ4 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M32", "N32"); // TZ5 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("O32", "P32"); // TZ6 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Q32", "R32"); // TZ7 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("S32", "T32"); // TZ8 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("U32", "V32"); // TZ9 valuee
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W32", "Y32"); // TZ10 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Z32", "AA32"); // TZ11 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AB32", "AC32"); // TZ12 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD32", "AE32"); // TZ13 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF32", "AG32"); // TZ14 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH32", "AI32"); // TZ15 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ32", "AK32"); // TC16 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL32", "AM32"); // TC17 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN32", "AO32"); // TC18 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("E33", "F33"); // BZ1 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G33", "H33"); // BZ2 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("I33", "J33"); // BZ3  value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("K33", "L33"); // BZ4 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M33", "N33"); // BZ5 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("O33", "P33"); // BZ6 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Q33", "R33"); // BZ7 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("S33", "T33"); // BZ8 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("U33", "V33"); // BZ9 valuee
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W33", "Y33"); // BZ10 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Z33", "AA33"); // BZ11 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AB33", "AC33"); // BZ12 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD33", "AE33"); // BZ13 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF33", "AG33"); // BZ14 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH33", "AI33"); // BZ15 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ33", "AK33"); // TC16 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AL33", "AM33"); // TC17 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN33", "AO33"); // TC18 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("E34", "AO34"); // 컨베이어 속도 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("B36", "D37"); // 구분
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("E36", "H36"); // 1차 승온
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("I36", "L36"); // 예열 시간
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M36", "P36"); // 예열 시간
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Q36", "T36"); // 가열 시간
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("U36", "Y36"); // 최고 온도
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Z36", "AC36"); // 냉각 온도
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            //processDialog.SetProgressBar(30);

            CurrentRange = excelWorksheet.get_Range("E37", "F37"); // slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E38", "F38"); // tc1, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E39", "F39"); // tc2, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E40", "F40"); // tc3, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E41", "F41"); // tc4, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E42", "F42"); // tc5, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E43", "F43"); // tc1, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E44", "F44"); // tc2, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E45", "F45"); // tc3, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("E46", "F46"); // tc5, 1차 승온 slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("G37", "H37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G38", "H38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G39", "H39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G40", "H40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G41", "H41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G42", "H42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G43", "H43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G44", "H44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G45", "H45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("G46", "H46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("I37", "J37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I38", "J38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I39", "J39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I40", "J40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I41", "J41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I42", "J42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I43", "J43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I44", "J44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I45", "J45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("I46", "J46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("K37", "L37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K38", "L38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K39", "L39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K40", "L40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K41", "L41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K42", "L42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K43", "L43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K44", "L44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K45", "L45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("K46", "L46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("M37", "N37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M38", "N38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M39", "N39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M40", "N40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M41", "N41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M42", "N42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M43", "N43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M44", "N44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M45", "N45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M46", "N46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("O37", "P37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O38", "P38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O39", "P39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O40", "P40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O41", "P41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O42", "P42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O43", "P43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O44", "P44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O45", "P45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("O46", "P46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("Q37", "R37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q38", "R38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q39", "R39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q40", "R40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q41", "R41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q42", "R42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q43", "R43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q44", "R44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q45", "R45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Q46", "R46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("S37", "T37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S38", "T38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S39", "T39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S40", "T40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S41", "T41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S42", "T42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S43", "T43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S44", "T44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S45", "T45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S46", "T46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("U37", "V37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U38", "V38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U39", "V39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U40", "V40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U41", "V41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U42", "V42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U43", "V43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U44", "V44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U45", "V45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("U46", "V46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("W37", "Y37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W38", "Y38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W39", "Y39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W40", "Y40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W41", "Y41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W42", "Y42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W43", "Y43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W44", "Y44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W45", "Y45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("W46", "Y46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("Z37", "AA37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z38", "AA38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z39", "AA39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z40", "AA40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z41", "AA41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z42", "AA42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z43", "AA43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z44", "AA44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z45", "AA45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Z46", "AA46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("AB37", "AC37");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB38", "AC38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB39", "AC39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB40", "AC40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB41", "AC41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB42", "AC42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB43", "AC43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB44", "AC44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB45", "AC45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB46", "AC46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            //processDialog.SetProgressBar(70);

            CurrentRange = excelWorksheet.get_Range("B38", "D38");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B39", "D39");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B40", "D40");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B41", "D41");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B42", "D42");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B43", "D43");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B44", "D44");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B45", "D45");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B46", "D46");
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B41", "H41");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B42", "H42");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B43", "H43");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B44", "H44");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B45", "H45");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B46", "H46");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B47", "H47");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B48", "H48");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            //CurrentRange = excelWorksheet.get_Range("B49", "H49");
            //CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);
            //processDialog.SetProgressBar(75);





            //Border 

            CurrentRange = excelWorksheet.get_Range("A3", "AP47");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B5", "T20");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AE5", "AO7");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AE9", "AO16");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);
            CurrentRange.Cells.Interior.Color = Excel.XlRgbColor.rgbWhite;
            CurrentRange.Font.Bold = true;

            CurrentRange = excelWorksheet.get_Range("AE17", "AO28");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B30", "AO34");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B36", "AO46");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            //SetText

            excelApp.Cells[1, ATN("B")] = "RTPM Profile Report";
            excelApp.Cells[3, ATN("B")] = textProduct.Text;
            excelApp.Cells[3, ATN("AD")] = DateTime.Now;
            excelApp.Cells[5, ATN("AE")] = Langs.RUN_PROFILE_EXCEL_OVEN_NAME;
            excelApp.Cells[5, ATN("AH")] = textOven.Text;
            excelApp.Cells[5, ATN("AN")] = "PWI";
            excelApp.Cells[6, ATN("AE")] = Langs.RUN_PROFILE_EXCEL_PRODUCT_NAME;
            excelApp.Cells[6, ATN("AH")] = textProduct.Text;
            excelApp.Cells[6, ATN("AN")] = GetMaxPWIValue() + "%";
            excelApp.Cells[7, ATN("AE")] = Langs.RUN_PROFILE_EXCEL_ENGINEER;
            excelApp.Cells[7, ATN("AH")] = textUser.Text;
            excelApp.Cells[23, ATN("AE")] = "SIGN";
            excelApp.Cells[23, ATN("AF")] = Langs.RUN_PROFILE_EXCEL_PERSON_IN_CHARGE;
            excelApp.Cells[28, ATN("AF")] = textSign1.Text;
            excelApp.Cells[23, ATN("AH")] = Langs.RUN_PROFILE_EXCEL_REVIEWER;
            excelApp.Cells[28, ATN("AH")] = textSign2.Text;
            excelApp.Cells[23, ATN("AJ")] = Langs.RUN_PROFILE_EXCEL_APPROVE1;
            excelApp.Cells[28, ATN("AJ")] = textSign3.Text;
            excelApp.Cells[23, ATN("AL")] = Langs.RUN_PROFILE_EXCEL_APPROVE2;
            excelApp.Cells[28, ATN("AL")] = textSign4.Text;
            excelApp.Cells[23, ATN("AN")] = Langs.RUN_PROFILE_EXCEL_APPROVE3;
            excelApp.Cells[28, ATN("AN")] = textSign5.Text;
            //processDialog.SetProgressBar(80);

            excelApp.Cells[9, ATN("AF")] = Langs.MAIN_TAB_PAGE_RECIPE;
            excelApp.Cells[10, ATN("AJ")] = "MIN";
            excelApp.Cells[10, ATN("AL")] = "MAX";
            excelApp.Cells[10, ATN("AN")] = "Unit";

            var temps = main.UiRecipePage.GetRecipeTemps();
            var times = main.UiRecipePage.GetRecipeTimes();

            ArrayList values = null;
            int inspIndex = 0;
            int index = 0;
            string name = null;
            for (index = 0; index < 6; index++)
            {
                name = GetSpecName(index);
                inspIndex = 0;
                if (!string.IsNullOrEmpty(name))
                {
                    //ArrayList tp = temp[name] as ArrayList;
                    values = (ArrayList)main.UiRecipePage.GetRecipeTempsByReciepeTitle(name)[name];
                    Console.WriteLine(index + " :" + name + " : " + values.Count);
                    for (int i = 0; i < values.Count; i++)
                    {
                        Console.Write("," + values[i]);
                    }
                    Console.WriteLine(index + " :" + name + " : " + values.Count);
                    excelApp.Cells[11 + index, ATN("AE")] = name;
                    excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++]; //values[INDEX_TEMP_MIN] + "-" + values[INDEX_TEMP_MAX];    //temps[Recipe.Recipe.SOAK_RISING_TIME, 0] + "-" + temps[Recipe.Recipe.SOAK_RISING_TIME, 1];
                    excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++]; // times[Recipe.Recipe.SOAK_RISING_TIME, 0];
                    excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; // times[Recipe.Recipe.SOAK_RISING_TIME, 1];
                    excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++];
                }
            }
            /*
            int index = 0;
            string name = GetSpecName(index);
            ArrayList values = null;
            int inspIndex = 0;
            if (!string.IsNullOrEmpty(name)) {
              //ArrayList tp = temp[name] as ArrayList;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name + " : " + values.Count);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++]; //values[INDEX_TEMP_MIN] + "-" + values[INDEX_TEMP_MAX];    //temps[Recipe.Recipe.SOAK_RISING_TIME, 0] + "-" + temps[Recipe.Recipe.SOAK_RISING_TIME, 1];
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++]; // times[Recipe.Recipe.SOAK_RISING_TIME, 0];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; // times[Recipe.Recipe.SOAK_RISING_TIME, 1];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++];
            }
            index++;
            name = GetSpecName(index);
            if (!string.IsNullOrEmpty(name)) {
              inspIndex = 0;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name + " : " + values.Count);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++];//temps[Recipe.Recipe.SOAK_TIME, 0] + "-" + temps[Recipe.Recipe.SOAK_TIME, 1] + "(℃)";
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++]; //times[Recipe.Recipe.SOAK_TIME, 0];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; //times[Recipe.Recipe.SOAK_TIME, 1];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++];
            }
            index++;

            name = GetSpecName(index);

            if (!string.IsNullOrEmpty(name)) {
              inspIndex = 0;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++]; //values[INDEX_TEMP_MIN] + "↑";
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++]; //times[Recipe.Recipe.REFLOW_TIME, 0];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; // times[Recipe.Recipe.REFLOW_TIME, 1];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++]; // "SEC";
            }
            index++;
            name = GetSpecName(index);
            if (!string.IsNullOrEmpty(name)) {
              inspIndex = 0;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name + " : " + values.Count);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++];
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++]; // temps[Recipe.Recipe.MAX_TEMP, 0];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; // temps[Recipe.Recipe.MAX_TEMP, 1];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++];
            }
            index++;
            name = GetSpecName(index);
            if (!string.IsNullOrEmpty(name)) {
              inspIndex = 0;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name + " : " + values.Count);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++];//(main.getRecipe().IsCoolingUseMaxTemp() ? "Peak-" : temps[Recipe.Recipe.COOL_DOWN_TIME, 0].ToString())
              //+ "-" + temps[Recipe.Recipe.COOL_DOWN_TIME, 1];
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++];//times[Recipe.Recipe.COOL_DOWN_TIME, 0];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++]; //times[Recipe.Recipe.COOL_DOWN_TIME, 1];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++]; //"℃/s";
            }
            index++;
            name = GetSpecName(index);
            if (!string.IsNullOrEmpty(name)) {
              inspIndex = 0;
              values = (ArrayList)main.getRecipe().getRecipeTempsByReciepeTitle(name)[name];
              Console.WriteLine(name + " : " + values.Count);
              excelApp.Cells[11 + index, ATN("AE")] = name;
              excelApp.Cells[11 + index, ATN("AH")] = values[inspIndex++];
              excelApp.Cells[11 + index, ATN("AJ")] = values[inspIndex++];
              excelApp.Cells[11 + index, ATN("AL")] = values[inspIndex++];
              excelApp.Cells[11 + index, ATN("AN")] = values[inspIndex++];
            }
             * */


            excelApp.Cells[30, ATN("B")] = "Zone Temp(℃)";
            excelApp.Cells[31, ATN("B")] = "Zone";

            index = 1;
            excelApp.Cells[31, ATN("E")] = index++;
            excelApp.Cells[31, ATN("G")] = index++;
            excelApp.Cells[31, ATN("I")] = index++;
            excelApp.Cells[31, ATN("K")] = index++;
            excelApp.Cells[31, ATN("M")] = index++;
            excelApp.Cells[31, ATN("O")] = index++;
            excelApp.Cells[31, ATN("Q")] = index++;
            excelApp.Cells[31, ATN("S")] = index++;
            excelApp.Cells[31, ATN("U")] = index++;
            excelApp.Cells[31, ATN("W")] = index++;
            excelApp.Cells[31, ATN("Z")] = index++;
            excelApp.Cells[31, ATN("AB")] = index++;
            excelApp.Cells[31, ATN("AD")] = index++;
            excelApp.Cells[31, ATN("AF")] = index++;
            excelApp.Cells[31, ATN("AH")] = index++;
            excelApp.Cells[31, ATN("AJ")] = index++;
            excelApp.Cells[31, ATN("AL")] = index++;
            excelApp.Cells[31, ATN("AN")] = index++;

            index = 32;
            tcindex = 0;

            //ArrayList tt = main.getHWStatus().GetTCValues();
            //for (int i = 0; i < tt.Count; i++) {
            //  ArrayList ttt = (ArrayList)tt[i];
            //  for (int j = 0; j < ttt.Count; j++) {
            //    Console.WriteLine("check  " + i + " : " + j + " : " + ttt[j]);
            //  }
            //}


            //ArrayList tcvalues = main.getHWStatus().GetTCValues();
            //for (int i = 0; i < tcvalues.Count; i++) {
            //  ArrayList v = (ArrayList)tcvalues[i];
            //  for (int j = 0; j < v.Count; j++) {
            //    tcindex = 0;
            //    excelApp.Cells[index, ATN("E")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("G")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("I")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("K")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("M")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("Q")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("S")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("U")] = GetTcValues(v, tcindex++);
            //    excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
            //  }
            //  index++;
            //}

            ArrayList tcvalues = main.UiTcSensorDataView.GetSensorValuesSamsung();

            ArrayList zoneTopTemp = main.UiSettingPage.GetTopZoneValues();
            ArrayList zoneBotTemp = main.UiSettingPage.GetBotZoneValues();

            for (int i = 0; i < zoneBotTemp.Count; i++)
            {
                Console.WriteLine("check top temp " + i + " : " + zoneBotTemp[i]);
            }

            excelApp.Cells[index, ATN("E")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("G")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("I")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("K")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("M")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("O")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("Q")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("S")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("U")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("W")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("Z")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AB")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AD")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AF")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AH")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AJ")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AL")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);
            excelApp.Cells[index, ATN("AN")] = GetTcValuesSamsung(zoneTopTemp, tcindex++);

            index = 33;
            tcindex = 0;
            excelApp.Cells[index, ATN("E")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("G")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("I")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("K")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("M")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("O")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("Q")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("S")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("U")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("W")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("Z")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AB")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AD")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AF")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AH")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AJ")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AL")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);
            excelApp.Cells[index, ATN("AN")] = GetTcValuesSamsung(zoneBotTemp, tcindex++);


            //excelApp.Cells[index, ATN("E")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("G")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("I")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("K")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("M")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("O")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("Q")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("S")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("U")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index++, ATN("W")] = GetTcValuesSamsung(tcvalues, tcindex++);

            //excelApp.Cells[index, ATN("E")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("G")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("I")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("K")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("M")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("O")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("Q")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("S")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("U")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index++, ATN("W")] = GetTcValuesSamsung(tcvalues, tcindex++);

            //excelApp.Cells[index, ATN("E")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("G")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("I")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("K")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("M")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("O")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("Q")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("S")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index, ATN("U")] = GetTcValuesSamsung(tcvalues, tcindex++);
            //excelApp.Cells[index++, ATN("W")] = GetTcValuesSamsung(tcvalues, tcindex++);

            excelApp.Cells[32, ATN("B")] = "TOP";
            excelApp.Cells[33, ATN("B")] = "BOT";
            excelApp.Cells[34, ATN("B")] = Langs.HW_STATUS_CV_SPEED;
            excelApp.Cells[34, ATN("E")] = runProfile.ConveyorSpeedWithUnit;
            //processDialog.SetProgressBar(85);

            excelApp.Cells[36, ATN("B")] = "TC";
            index = 0;

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("E")] = name;
                excelApp.Cells[37, ATN("E")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("G")] = "PWI";
            }

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("I")] = name;//times[Recipe.Recipe.SOAK_TIME, 0] + "-" + times[Recipe.Recipe.SOAK_TIME, 1] + "℃";
                excelApp.Cells[37, ATN("I")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("K")] = "PWI";
            }

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("M")] = name;
                excelApp.Cells[37, ATN("M")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("O")] = "PWI";
            }

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("Q")] = name;//temps[Recipe.Recipe.REFLOW_TIME, 0] + "℃";
                excelApp.Cells[37, ATN("Q")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("S")] = "PWI";
            }

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("U")] = name;
                excelApp.Cells[37, ATN("U")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("W")] = "PWI";
            }

            name = GetSpecName(index++);
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[36, ATN("Z")] = name;
                excelApp.Cells[37, ATN("Z")] = GetSpecEntityName(name);
                excelApp.Cells[37, ATN("AB")] = "PWI";
            }
            //processDialog.SetProgressBar(95);

            index = 38;
            tcindex = 0;


            string rowname = GetRowName( tcindex++ );
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            //processDialog.SetProgressBar(90);

            rowname = GetRowName(tcindex++);
            if (string.IsNullOrEmpty(rowname))
            {
                Excel.Range r = (Excel.Range) excelWorksheet.Rows[index, Type.Missing];
                //r.Hidden = true;
            }
            excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            //rowname = GetRowName(tcindex++);
            //if (string.IsNullOrEmpty(rowname)) {
            //  Excel.Range r = (Excel.Range)excelWorksheet.Rows[index, Type.Missing];
            //  r.Hidden = true;
            //}
            //excelApp.Cells[index++, ATN("B")] = rowname;

            ArrayList vv = GetSlopeAndPWI();
            int row = 38;
            for (int i = 0; i < vv.Count; i++)
            {
                ArrayList vvv = (ArrayList) vv[i];
                int col = 5;
                for (int j = 0; j < vvv.Count; j++)
                {
                    excelWorksheet.Cells[row, col] = vvv[j];
                    col = col + (j == 9 ? 3 : 2);
                }
                row++;
            }
        }

        private void ExportCells(Excel.Application excelApp, Excel.Worksheet excelWorksheet)
        {
            Excel.Range CurrentRange = excelWorksheet.get_Range( "B1", "AZ2" ); //RTPM 실시간 프로파일 인쇄화면
            CellSettings(CurrentRange, true, true, 20f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B3", "AS4"); // 제품명 타이틀
            CellSettings(CurrentRange, true, true, 18f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            float defaultSize = 10f;
            CurrentRange = excelWorksheet.get_Range("AT4", "AY4"); // 날짜
            CurrentRange.NumberFormat = "yyyy-mm-dd h:mm:ss";
            CellSettings(CurrentRange, true, true, 9f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B5", "AG22"); // 그래프
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            GetClipBoardImage(runProfile.GetChartCaptureImage(), new Size(768, 364), excelWorksheet, CurrentRange);

            CurrentRange = excelWorksheet.get_Range("AI5", "AM5"); // 오븐이름
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN5", "AW5"); // 오븐이름 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX5", "AY5"); // pwi
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI6", "AM6"); // 제품명
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN6", "AW6"); // 제품명 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX6", "AY6"); // pwi value
            CellSettings(CurrentRange, true, true, 9f, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI7", "AM7"); // 엔지니어
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN7", "AY7"); // 엔지니어 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI9", "AY12"); // Measure Result value
            CellSettings(CurrentRange, true, true, 6f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("V14", "AF16"); // sign notice 
            CellSettings(CurrentRange, true, true, 6f, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);

            defaultSize = 8f;
            CurrentRange = excelWorksheet.get_Range("AI19", "AI22"); // 결재 
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ19", "AL19"); // 담당
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM19", "AP19"); // 검토
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AQ19", "AS19"); // 승인1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT19", "AV19"); // 승인2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AW19", "AY19"); // 승인3
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ20", "AL21"); // 담당 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM20", "AP21"); // 검토 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AQ20", "AS21"); // 승인1 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT20", "AV21"); // 승인2 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AW20", "AY21"); // 승인3 sign
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AJ22", "AL22"); // 담당 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM22", "AP22"); // 검토 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AQ22", "AS22"); // 승인1 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT22", "AV22"); // 승인2 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AW22", "AY22"); // 승인3 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B24", "AY24"); // 온도 컨트롤러(섭씨)
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B25", "N25"); // TC
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("B26", main.UiSettingPage.SensorControllerNumber == 2 ? "N26" : "N27"); // LINE1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            if (main.UiSettingPage.SensorControllerNumber == 2)
            {
                CurrentRange = excelWorksheet.get_Range("B27", "N27"); // LINE1
                CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            }

            CurrentRange = excelWorksheet.get_Range("B28", main.UiSettingPage.SensorControllerNumber == 2 ? "N28" : "N29"); // LINE2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            if (main.UiSettingPage.SensorControllerNumber == 2)
            {
                CurrentRange = excelWorksheet.get_Range("B29", "N29"); // LINE1
                CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            }

            CurrentRange = excelWorksheet.get_Range("B30", "N30"); // 컨베이어 속도
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("O25", "Q25"); // TC1 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("R25", "S25"); // TC2 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("T25", "V25"); // TC3 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W25", "X25"); // TC4 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y25", "Z25"); // TC5 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AA25", "AC25"); // TC6 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD25", "AE25"); // TC7 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF25", "AH25"); // TC8 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI25", "AJ25"); // TC9 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK25", "AL25"); // TC10 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM25", "AO25"); // TC11 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AP25", "AQ25"); // TC12 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR25", "AS25"); // TC13 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT25", "AU25"); // TC14 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AV25", "AW25"); // TC15 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX25", "AY25"); // TC16 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("O26", "Q26"); // TC1 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("R26", "S26"); // TC2 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("T26", "V26"); // TC3 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W26", "X26"); // TC4 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y26", "Z26"); // TC5 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AA26", "AC26"); // TC6 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD26", "AE26"); // TC7 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF26", "AH26"); // TC8 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI26", "AJ26"); // TC9 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK26", "AL26"); // TC10 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM26", "AO26"); // TC11 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AP26", "AQ26"); // TC12 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR26", "AS26"); // TC13 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT26", "AU26"); // TC14 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AV26", "AW26"); // TC15 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX26", "AY26"); // TC16 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("O27", "Q27"); // TC1 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("R27", "S27"); // TC2 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("T27", "V27"); // TC3 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W27", "X27"); // TC4 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y27", "Z27"); // TC5 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AA27", "AC27"); // TC6 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD27", "AE27"); // TC7 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF27", "AH27"); // TC8 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI27", "AJ27"); // TC9 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK27", "AL27"); // TC10 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM27", "AO27"); // TC11 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AP27", "AQ27"); // TC12 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR27", "AS27"); // TC13 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT27", "AU27"); // TC14 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AV27", "AW27"); // TC15 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX27", "AY27"); // TC16 value1
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("O28", "Q28"); // TC1 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("R28", "S28"); // TC2 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("T28", "V28"); // TC3 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W28", "X28"); // TC4 value28
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y28", "Z28"); // TC5 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AA28", "AC28"); // TC6 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD28", "AE28"); // TC7 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF28", "AH28"); // TC8 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI28", "AJ28"); // TC9 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK28", "AL28"); // TC10 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM28", "AO28"); // TC11 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AP28", "AQ28"); // TC12 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR28", "AS28"); // TC13 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT28", "AU28"); // TC14 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AV28", "AW28"); // TC15 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX28", "AY28"); // TC16 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("O29", "Q29"); // TC1 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("R29", "S29"); // TC2 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("T29", "V29"); // TC3 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("W29", "X29"); // TC4 value28
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y29", "Z29"); // TC5 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AA29", "AC29"); // TC6 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AD29", "AE29"); // TC7 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AF29", "AH29"); // TC8 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AI29", "AJ29"); // TC9 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK29", "AL29"); // TC10 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AM29", "AO29"); // TC11 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AP29", "AQ29"); // TC12 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR29", "AS29"); // TC13 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AT29", "AU29"); // TC14 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AV29", "AW29"); // TC15 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AX29", "AY29"); // TC16 value2
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("O30", "AY30"); // 컨베이어 속도 value
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignLeft, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("B32", "F33"); // SPEC TC name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            //GetClipBoardImage(runProfile.GetSpecExcelCaptureImage(), new Size(969, 244), excelWorksheet, CurrentRange);

            CurrentRange = excelWorksheet.get_Range("G32", "L32"); // SPEC Soak Rising
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M32", "R32"); // SPEC Soak Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("S32", "X32"); // SPEC Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y32", "AD32"); // SPEC Reflow Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE32", "AJ32"); // SPEC Max Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK32", "AP32"); // SPEC Cool Down Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("G33", "I33"); // SPEC Soak Rising Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("J33", "L33"); // SPEC Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("M33", "O33"); // SPEC Soak Time Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("P33", "R33"); // SPEC Soak Time PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("S33", "U33"); // SPEC Ramp Up Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("V33", "X33"); // SPEC Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("Y33", "AA33"); // SPEC Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AB33", "AD33"); // SPEC Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AE33", "AG33"); // SPEC Max Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AH33", "AJ33"); // SPEC Max PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AK33", "AM33"); // SPEC Cool Down Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AN33", "AP33"); // SPEC Cool Down PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);



            CurrentRange = excelWorksheet.get_Range("B34", "F34"); // SPEC TC 1 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B35", "F35"); // SPEC TC 2 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B36", "F36"); // SPEC TC 3 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B37", "F37"); // SPEC TC 4 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B38", "F38"); // SPEC TC 5 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B39", "F39"); // SPEC TC 6 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B40", "F40"); // SPEC TC 7 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B41", "F41"); // SPEC TC 8 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("B42", "F42"); // SPEC TC 9 name
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);


            CurrentRange = excelWorksheet.get_Range("G34", "I34"); // SPEC TC 1 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J34", "L34"); // SPEC TC 1 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M34", "O34"); // SPEC TC 1 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P34", "R34"); // SPEC TC 1 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S34", "U34"); // SPEC TC 1 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V34", "X34"); // SPEC TC 1 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y34", "AA34"); // SPEC TC 1 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB34", "AD34"); // SPEC TC 1 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE34", "AG34"); // SPEC TC 1 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH34", "AJ34"); // SPEC TC 1 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK34", "AM34"); // SPEC TC 1 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN34", "AP34"); // SPEC TC 1 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G35", "I35"); // SPEC TC 2 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J35", "L35"); // SPEC TC 2 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M35", "O35"); // SPEC TC 2 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P35", "R35"); // SPEC TC 2 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S35", "U35"); // SPEC TC 2 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V35", "X35"); // SPEC TC 2 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y35", "AA35"); // SPEC TC 2 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB35", "AD35"); // SPEC TC 2 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE35", "AG35"); // SPEC TC 2 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH35", "AJ35"); // SPEC TC 2 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK35", "AM35"); // SPEC TC 2 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN35", "AP35"); // SPEC TC 2 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G36", "I36"); // SPEC TC 3 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J36", "L36"); // SPEC TC 3 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M36", "O36"); // SPEC TC 3 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P36", "R36"); // SPEC TC 3 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S36", "U36"); // SPEC TC 3 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V36", "X36"); // SPEC TC 3 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y36", "AA36"); // SPEC TC 3 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB36", "AD36"); // SPEC TC 3 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE36", "AG36"); // SPEC TC 3 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH36", "AJ36"); // SPEC TC 3 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK36", "AM36"); // SPEC TC 3 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN36", "AP36"); // SPEC TC 3 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G37", "I37"); // SPEC TC 4 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J37", "L37"); // SPEC TC 4 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M37", "O37"); // SPEC TC 4 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P37", "R37"); // SPEC TC 4 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S37", "U37"); // SPEC TC 4 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V37", "X37"); // SPEC TC 4 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y37", "AA37"); // SPEC TC 4 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB37", "AD37"); // SPEC TC 4 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE37", "AG37"); // SPEC TC 4 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH37", "AJ37"); // SPEC TC 4 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK37", "AM37"); // SPEC TC 4 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN37", "AP37"); // SPEC TC 4 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G38", "I38"); // SPEC TC 5 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J38", "L38"); // SPEC TC 5 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M38", "O38"); // SPEC TC 5 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P38", "R38"); // SPEC TC 5 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S38", "U38"); // SPEC TC 5 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V38", "X38"); // SPEC TC 5 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y38", "AA38"); // SPEC TC 5 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB38", "AD38"); // SPEC TC 5 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE38", "AG38"); // SPEC TC 5 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH38", "AJ38"); // SPEC TC 5 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK38", "AM38"); // SPEC TC 5 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN38", "AP38"); // SPEC TC 5 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G39", "I39"); // SPEC TC 6 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J39", "L39"); // SPEC TC 6 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M39", "O39"); // SPEC TC 6 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P39", "R39"); // SPEC TC 6 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S39", "U39"); // SPEC TC 6 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V39", "X39"); // SPEC TC 6 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y39", "AA39"); // SPEC TC 6 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB39", "AD39"); // SPEC TC 6 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE39", "AG39"); // SPEC TC 6 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH39", "AJ39"); // SPEC TC 6 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK39", "AM39"); // SPEC TC 6 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN39", "AP39"); // SPEC TC 6 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G40", "I40"); // SPEC TC 7 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J40", "L40"); // SPEC TC 7 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M40", "O40"); // SPEC TC 7 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P40", "R40"); // SPEC TC 7 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S40", "U40"); // SPEC TC 7 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V40", "X40"); // SPEC TC 7 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y40", "AA40"); // SPEC TC 7 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB40", "AD40"); // SPEC TC 7 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE40", "AG40"); // SPEC TC 7 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH40", "AJ40"); // SPEC TC 7 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK40", "AM40"); // SPEC TC 7 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN40", "AP40"); // SPEC TC 7 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G41", "I41"); // SPEC TC 8 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J41", "L41"); // SPEC TC 8 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M41", "O41"); // SPEC TC 8 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P41", "R41"); // SPEC TC 8 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S41", "U41"); // SPEC TC 8 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V41", "X41"); // SPEC TC 8 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y41", "AA41"); // SPEC TC 8 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB41", "AD41"); // SPEC TC 8 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE41", "AG41"); // SPEC TC 8 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH41", "AJ41"); // SPEC TC 8 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK41", "AM41"); // SPEC TC 8 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN41", "AP41"); // SPEC TC 8 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("G42", "I42"); // SPEC TC 9 Soak Rising slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("J42", "L42"); // SPEC TC 9 Soak Rising PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("M42", "O42"); // SPEC TC 9 Soak Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("P42", "R42"); // SPEC TC 9 Soak PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("S42", "U42"); // SPEC TC 9 Ramp Up Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("V42", "X42"); // SPEC TC 9 Ramp Up PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("Y42", "AA42"); // SPEC TC 9 Reflow Time
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AB42", "AD42"); // SPEC TC 9 Reflow PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AE42", "AG42"); // SPEC TC 9 MAX Temp
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AH42", "AJ42"); // SPEC TC 9 MAX PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AK42", "AM42"); // SPEC TC 9 CoolDown Slope
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            CurrentRange = excelWorksheet.get_Range("AN42", "AP42"); // SPEC TC 9 CoolDown PWI
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);

            CurrentRange = excelWorksheet.get_Range("AR32", "AY42"); // Image 1 
            CellSettings(CurrentRange, true, true, defaultSize, Excel.XlHAlign.xlHAlignCenter, Excel.XlVAlign.xlVAlignCenter);
            GetClipBoardImage(pictureBox1.Image, new Size(232, 244), excelWorksheet, CurrentRange);

            //Border 

            CurrentRange = excelWorksheet.get_Range("A3", "AZ43");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B5", "AG22");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AI5", "AY7");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AI9", "AY12");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AI14", "AY18");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AI19", "AY22");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B24", "AY30");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("B32", "AP42");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true, true, true);

            CurrentRange = excelWorksheet.get_Range("AR32", "AY42");
            CellBorders(CurrentRange, Excel.XlLineStyle.xlContinuous, true, true, true, true);

            //SetText

            excelApp.Cells[1, ATN("B")] = "RTPM Profile Report";
            excelApp.Cells[3, ATN("B")] = textProduct.Text;
            excelApp.Cells[4, ATN("AT")] = DateTime.Now;
            excelApp.Cells[5, ATN("AI")] = Langs.RUN_PROFILE_EXCEL_OVEN_NAME;
            excelApp.Cells[5, ATN("AN")] = textOven.Text;
            excelApp.Cells[5, ATN("AX")] = "PWI";
            excelApp.Cells[6, ATN("AI")] = Langs.RUN_PROFILE_EXCEL_PRODUCT_NAME;
            excelApp.Cells[6, ATN("AN")] = textProduct.Text;
            excelApp.Cells[6, ATN("AX")] = GetMaxPWIValue() + "%";
            excelApp.Cells[7, ATN("AI")] = Langs.RUN_PROFILE_EXCEL_ENGINEER;
            excelApp.Cells[7, ATN("AN")] = textUser.Text;
            excelApp.Cells[19, ATN("AI")] = "SIGN";
            excelApp.Cells[19, ATN("AJ")] = Langs.RUN_PROFILE_EXCEL_PERSON_IN_CHARGE;
            excelApp.Cells[22, ATN("AJ")] = textSign1.Text;
            excelApp.Cells[19, ATN("AM")] = Langs.RUN_PROFILE_EXCEL_REVIEWER;
            excelApp.Cells[22, ATN("AM")] = textSign2.Text;
            excelApp.Cells[19, ATN("AQ")] = Langs.RUN_PROFILE_EXCEL_APPROVE1;
            excelApp.Cells[22, ATN("AQ")] = textSign3.Text;
            excelApp.Cells[19, ATN("AT")] = Langs.RUN_PROFILE_EXCEL_APPROVE2;
            excelApp.Cells[22, ATN("AT")] = textSign4.Text;
            excelApp.Cells[19, ATN("AW")] = Langs.RUN_PROFILE_EXCEL_APPROVE3;
            excelApp.Cells[22, ATN("AW")] = textSign5.Text;

            excelApp.Cells[24, ATN("B")] = "TC Temp";
            excelApp.Cells[25, ATN("B")] = "TC";
            int index = 1;
            excelApp.Cells[25, ATN("O")] = index++;
            excelApp.Cells[25, ATN("R")] = index++;
            excelApp.Cells[25, ATN("T")] = index++;
            excelApp.Cells[25, ATN("W")] = index++;
            excelApp.Cells[25, ATN("Y")] = index++;
            excelApp.Cells[25, ATN("AA")] = index++;
            excelApp.Cells[25, ATN("AD")] = index++;
            excelApp.Cells[25, ATN("AF")] = index++;
            excelApp.Cells[25, ATN("AI")] = index++;
            excelApp.Cells[25, ATN("AK")] = index++;
            excelApp.Cells[25, ATN("AM")] = index++;
            excelApp.Cells[25, ATN("AP")] = index++;
            excelApp.Cells[25, ATN("AR")] = index++;
            excelApp.Cells[25, ATN("AT")] = index++;
            excelApp.Cells[25, ATN("AV")] = index++;
            excelApp.Cells[25, ATN("AX")] = index++;

            index = 26;
            tcindex = 0;

            //ArrayList tt = main.getHWStatus().GetTCValues();
            //for (int i = 0; i < tt.Count; i++) {
            //  ArrayList ttt = (ArrayList)tt[i];
            //  for (int j = 0; j < ttt.Count; j++) {
            //  }
            //}

            ArrayList tcvalues = main.UiTcSensorDataView.GetSensorValues();
            for (int i = 0; i < tcvalues.Count; i++)
            {
                ArrayList v = (ArrayList) tcvalues[i];
                for (int j = 0; j < v.Count; j++)
                {
                    tcindex = 0;
                    excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("R")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("T")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("Y")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AA")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AD")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AF")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AI")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AK")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AM")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AP")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AR")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AT")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AV")] = GetTcValues(v, tcindex++);
                    excelApp.Cells[index, ATN("AX")] = GetTcValues(v, tcindex++);
                }
                index++;
            }

            //ArrayList v = (ArrayList)tcvalues[c++];
            //excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("R")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("T")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("Y")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AA")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AD")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AF")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AI")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AK")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AM")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AP")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AR")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AT")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AV")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index++, ATN("AX")] = GetTcValues(v, tcindex++);

            //v = (ArrayList)tcvalues[c++];
            //tcindex = 0;
            //excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("R")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("T")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("Y")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AA")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AD")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AF")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AI")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AK")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AM")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AP")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AR")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AT")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AV")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index++, ATN("AX")] = GetTcValues(v, tcindex++);

            //v = (ArrayList)tcvalues[c] == null ? new ArrayList() : (ArrayList)tcvalues[c];
            //c++;
            //tcindex = 0;
            //excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("R")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("T")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("Y")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AA")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AD")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AF")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AI")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AK")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AM")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AP")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AR")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AT")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AV")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index++, ATN("AX")] = GetTcValues(v, tcindex++);

            //v = (ArrayList)tcvalues[c] == null ? new ArrayList() : (ArrayList)tcvalues[c];
            //c++;
            //tcindex = 0;
            //excelApp.Cells[index, ATN("O")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("R")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("T")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("W")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("Y")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AA")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AD")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AF")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AI")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AK")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AM")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AP")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AR")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AT")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index, ATN("AV")] = GetTcValues(v, tcindex++);
            //excelApp.Cells[index++, ATN("AX")] = GetTcValues(v, tcindex++);

            excelApp.Cells[26, ATN("B")] = "LINE 1";
            if (main.UiSettingPage.SensorControllerNumber == 2)
            {
                excelApp.Cells[27, ATN("B")] = "AVG";
            }
            excelApp.Cells[28, ATN("B")] = main.UiSettingPage.SensorControllerNumber == 2 && main.UiSettingPage.SensorNumber > 16 ? "LINE 1" : "";
            if (main.UiSettingPage.SensorControllerNumber == 2 && main.UiSettingPage.SensorNumber > 16)
            {
                excelApp.Cells[29, ATN("B")] = "AVG";
            }
            excelApp.Cells[30, ATN("B")] = Langs.HW_STATUS_CV_SPEED;
            excelApp.Cells[30, ATN("O")] = main.UiRecipePage.GetConveyorSpeed() + "(cm/min)";

            index = 34;
            excelApp.Cells[30, ATN("B")] = "TC";
            //excelApp.Cells[index++, ATN("B")] = "1";
            //excelApp.Cells[index++, ATN("B")] = "2";
            //excelApp.Cells[index++, ATN("B")] = "3";
            //excelApp.Cells[index++, ATN("B")] = "4";
            //excelApp.Cells[index++, ATN("B")] = "5";
            //excelApp.Cells[index++, ATN("B")] = "6";
            //excelApp.Cells[index++, ATN("B")] = "7";
            //excelApp.Cells[index++, ATN("B")] = "8";
            //excelApp.Cells[index++, ATN("B")] = "9";

            excelApp.Cells[32, ATN("B")] = "TC";

            index = 0;
            string name = GetSpecName( index++ );
            Console.WriteLine("check name : " + name);
            excelApp.Cells[32, ATN("G")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("G")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("J")] = "PWI";
            }

            name = GetSpecName(index++);
            excelApp.Cells[32, ATN("M")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("M")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("P")] = "PWI";
            }

            name = GetSpecName(index++);
            excelApp.Cells[32, ATN("S")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("S")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("V")] = "PWI";
            }

            name = GetSpecName(index++);
            excelApp.Cells[32, ATN("Y")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("Y")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("AB")] = "PWI";
            }

            name = GetSpecName(index++);
            excelApp.Cells[32, ATN("AE")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("AE")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("AH")] = "PWI";
            }

            name = GetSpecName(index++);
            excelApp.Cells[32, ATN("AK")] = name;
            if (!string.IsNullOrEmpty(name))
            {
                excelApp.Cells[33, ATN("AK")] = GetSpecEntityName(name);
                excelApp.Cells[33, ATN("AN")] = "PWI";
            }

            ArrayList vv = GetSlopeAndPWI();
            int row = 34;
            for (int i = 0; i < vv.Count; i++)
            {
                ArrayList vvv = (ArrayList) vv[i];
                int col = 7;
                for (int j = 0; j < vvv.Count; j++)
                {
                    if (j == 0)
                    {
                        excelWorksheet.Cells[row, ATN("B")] = vvv[j];
                    }
                    else
                    {
                        excelWorksheet.Cells[row, col] = vvv[j];
                        col = col + 3;
                    }
                }
                row++;
            }
        }

        private string GetTcValues(ArrayList tcs, int index)
        {
            if (tcs != null && tcs.Count > index)
            {
                if (tcs[index] == null)
                {
                    Console.WriteLine("check null : " + index);
                    return "0";
                }
                //if (tcs[index] != null) {
                string s = tcs[index].ToString();
                if (!string.IsNullOrEmpty(s))
                {
                    return s;
                }
                //}
            }
            return "0";
        }

        private string GetTcValuesSamsung(ArrayList tcs, int index)
        {
            if (tcs.Count > index)
            {
                if (tcs[index] != null)
                {
                    string s = tcs[index].ToString();
                    if (!string.IsNullOrEmpty(s.ToString()))
                    {
                        return s;
                    }
                }
            }
            return "0";
        }

        private void GetClipBoardImage(Image img, Size size, Excel.Worksheet worksheet, Excel.Range CurrentRange)
        {
            if (img != null)
            {
                Size s = size;
                Bitmap bitmap = new Bitmap( img, s );
                Image image = (Image) bitmap;
                Clipboard.SetDataObject(image, true);
                worksheet.Paste(CurrentRange, image);
                Clipboard.Clear();
            }
        }

        private void CellBorders(Excel.Range range, Excel.XlLineStyle style, bool left, bool top, bool right, bool bottom)
        {
            CellBorders(range, style, left, top, right, bottom, false);
        }

        private void CellBorders(Excel.Range range, Excel.XlLineStyle style, bool left, bool top, bool right, bool bottom, bool horizonetal)
        {
            CellBorders(range, style, left, top, right, bottom, horizonetal, false);
        }

        private void CellBorders(Excel.Range range, Excel.XlLineStyle style, bool left, bool top, bool right, bool bottom, bool horizontal, bool vertical)
        {
            Excel.Range CRange = range;

            if (left) CRange.Borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = style;
            if (top) CRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = style;
            if (right) CRange.Borders[Excel.XlBordersIndex.xlEdgeRight].LineStyle = style;
            if (bottom) CRange.Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = style;
            if (horizontal) CRange.Borders[Excel.XlBordersIndex.xlInsideHorizontal].LineStyle = style;
            if (vertical) CRange.Borders[Excel.XlBordersIndex.xlInsideVertical].LineStyle = style;
            progressBar1.PerformStep();
        }

        private void CellSettings(Excel.Range range, bool isMergeCells, bool isFontBold)
        {
            CellSettings(range, isMergeCells, isFontBold, 9, Excel.XlHAlign.xlHAlignCenter);
        }

        private void CellSettings(Excel.Range range, bool isMergeCells, bool isFontBold, float fontsize, Excel.XlHAlign horizontal)
        {
            CellSettings(range, isMergeCells, isFontBold, fontsize, horizontal, Excel.XlVAlign.xlVAlignCenter);
        }

        private void CellSettings(Excel.Range range, bool isMergeCells, bool isFontBold, float fontsize, Excel.XlHAlign horizontal, Excel.XlVAlign vertical)
        {
            Excel.Range CRange = range;
            CRange.MergeCells = isMergeCells;
            CRange.Font.Bold = isFontBold;
            CRange.Font.Size = fontsize;
            CRange.HorizontalAlignment = horizontal;
            CRange.VerticalAlignment = vertical;
            progressBar1.PerformStep();
        }

        private string NTA(int number)
        {
            string[] alp = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                       "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ"};
            return alp[number - 1];
        }

        private int ATN(string alphabet)
        {
            string[] alp = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                       "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ"};
            for (int i = 0; i < alp.Length; i++)
            {
                if (alp[i].Equals(alphabet))
                {
                    return i + 1;
                }
            }
            return 0;
        }

        private void ExportExcelInformation_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            string dir = Path.GetDirectoryName( Application.ExecutablePath );
            dir = Directory.Exists(dir) ? dir : Path.GetDirectoryName(Application.ExecutablePath);
            open.InitialDirectory = textLeedFreeMark.Text.Length > 0 ? Path.GetDirectoryName(textLeedFreeMark.Text) : dir;
            open.Filter = "*.jpeg|*.jpg|All Files(*.*)|*.*";

            open.CheckFileExists = false;

            if (open.ShowDialog() == DialogResult.OK)
            {
                textLeedFreeMark.Text = open.FileName;
                if (textLeedFreeMark.Text.Length > 0)
                {
                    SetImagePictureBox(textLeedFreeMark.Text);
                }
            }
        }

        private void SetImagePictureBox(string imageLocation)
        {
            try
            {
                if (!string.IsNullOrEmpty(imageLocation))
                {
                    Image img = Image.FromFile( textLeedFreeMark.Text );
                    if (img != null)
                    {
                        pictureBox1.Image = img;
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
        }

        private ArrayList GetSlopeAndPWI()
        {
            ArrayList values = new ArrayList();
            //for (int i = 0; i < 6; i++) {
            //int[] v = runProfile.getIndexStartEnd(i);

            for (int j = 2; j < runProfile.GetProfileGrid().Rows.Count; j++)
            {
                bool addHeaderName = false;
                DataGridViewRow row = runProfile.GetProfileGrid().Rows[j];
                string rowheader = string.Empty;
                if (row.Cells.Count > 0)
                {
                    DataGridViewCell cell = row.Cells[0];
                    if (cell != null)
                    {
                        rowheader = cell.FormattedValue.ToString();
                    }
                }

                ArrayList al = new ArrayList();
                for (int t = 0; t < 6; t++)
                {
                    int[] vv = runProfile.GetSectionColumnIndexRange( t );
                    bool view = runProfile.IsRecipeItemEnabled( t ) && main.UiRecipePage.IsRecipeItemEnabled( t );
                    DataGridViewCell valuecell = runProfile.GetProfileGrid()[vv[0], j];
                    DataGridViewCell pwicell = runProfile.GetProfileGrid()[vv[0] + 1, j];
                    if (valuecell.Visible && pwicell.Visible)
                    {
                        bool useSlope = (t == Pv.SECT1 && !main.UiRecipePage.IsRamp1TimeCriterionEnabled()) || t == Pv.SECT3 || t == Pv.SECT6;
                        string value = runProfile.GetProfileGrid()[useSlope ? vv[0] + 2 : vv[0], j].FormattedValue.ToString();
                        string pwi = runProfile.GetProfileGrid()[vv[0] + 1, j].FormattedValue.ToString();
                        if (!string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(pwi))
                        {
                            if (!isSamsungWireless)
                            {
                                if (!string.IsNullOrEmpty(rowheader) && rowheader.StartsWith("TC"))
                                {
                                    if (!addHeaderName)
                                    {
                                        al.Add(rowheader);
                                        addHeaderName = true;
                                    }
                                    al.Add(value);
                                    al.Add(pwi);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(rowheader) && rowheader.StartsWith("TC"))
                                {
                                    al.Add(value);
                                    al.Add(pwi);
                                }
                            }
                        }
                    }
                }
                if (al.Count > 0)
                {
                    values.Add(al);
                }
                //Console.WriteLine("Row " + runProfile.GetDataGridView1().Rows[j].Cells[0].Value + ", Column : " + i + ", check value / pwi --> " + value + " : " + pwi);
            }

            //}

            return values;
        }

        /// <summary>
        /// TC 행의 구간별 PWI에서 대표 최댓값을 구합니다.
        /// </summary>
        private double GetMaxPWIValue()
        {
            double pwi = 0d;
            for (int i = 0; i < 6; i++)
            {
                int[] v = runProfile.GetSectionColumnIndexRange( i );
                bool view = runProfile.IsRecipeItemEnabled( i ) && main.UiRecipePage.IsRecipeItemEnabled( i );
                for (int j = Pv.CHANNEL_COUNT + 2; j <= runProfile.GetProfileGrid().Rows.Count - 1; j++)
                {
                    if (view)
                    {
                        try
                        {
                            string p = runProfile.GetProfileGrid()[v[0] + 1, j].FormattedValue.ToString();
                            if (p.Length > 0)
                            {
                                double pp = Convert.ToDouble( p );
                                if (pwi < pp)
                                {
                                    pwi = pp;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                    }
                }
            }
            return pwi;
        }

        private void ExportExcelInformation_Shown(object sender, EventArgs e)
        {
            InitProgressBar();
            label1.Text = Langs.RUN_PROFILE_EXCEL_OVEN_NAME;
            label3.Text = Langs.RUN_PROFILE_EXCEL_PRODUCT_NAME;
            label4.Text = Langs.RUN_PROFILE_EXCEL_ENGINEER;
            label5.Text = Langs.RUN_PROFILE_EXCEL_PERSON_IN_CHARGE;
            label9.Text = Langs.RUN_PROFILE_EXCEL_REVIEWER;
            label10.Text = Langs.RUN_PROFILE_EXCEL_APPROVE1;
            label11.Text = Langs.RUN_PROFILE_EXCEL_APPROVE2;
            label12.Text = Langs.RUN_PROFILE_EXCEL_APPROVE3;
        }

        private void InitProgressBar()
        {
            progressBar1.Value = 0;
            progressBar1.Visible = false;
        }

        private ArrayList GetProfileSpecName()
        {
            ArrayList ret = new ArrayList();
            for (int i = 0; i < 6; i++)
            {
                int[] v = runProfile.GetSectionColumnIndexRange( i );
                DataGridViewHeaderCell header = null;
                for (int ii = v[0]; ii < v[1]; ii++)
                {
                    if (ii == v[0] && runProfile.IsRecipeItemEnabled(i) && main.UiRecipePage.IsRecipeItemEnabled(i))
                    {
                        header = runProfile.GetProfileGrid().Columns[ii].HeaderCell;
                        ret.Add(header.Value);
                    }
                }
            }

            return ret;
        }



        private string GetRowName(int index)
        {
            ArrayList rowName = new ArrayList();
            string headerName = string.Empty;
            for (int i = 2; i < runProfile.GetProfileGrid().Rows.Count; i++)
            {
                DataGridViewCell cell = runProfile.GetProfileGrid().Rows[i].Cells[0];
                if (runProfile.GetProfileGrid().Rows[i].Visible && cell.FormattedValue.ToString().StartsWith("TC"))
                {
                    rowName.Add(cell.Value.ToString());
                }
            }
            if (rowName.Count > 0 && rowName.Count > index)
            {
                return headerName = rowName[index].ToString();
            }
            return headerName;
        }

        private string GetSpecName(int index)
        {
            ArrayList names = GetProfileSpecName();
            string ret = string.Empty;
            if (names.Count > 0 && names.Count > index)
            {
                return ret = names[index].ToString();
            }
            return ret;
        }

        private string GetSpecEntityName(string s)
        {
            string name = string.Empty;
            for (int i = 0; i < 6; i++)
            {
                int[] v = runProfile.GetSectionColumnIndexRange( i );
                for (int ii = v[0]; ii < v[1]; ii++)
                {
                    if (ii == v[0] && runProfile.IsRecipeItemEnabled(i) && main.UiRecipePage.IsRecipeItemEnabled(i))
                    {
                        DataGridViewHeaderCell header = runProfile.GetProfileGrid().Columns[ii].HeaderCell;
                        if (header.Value.ToString().Equals(s))
                        {
                            if ((i == Pv.SECT1 && main.UiRecipePage.IsRamp1TimeCriterionEnabled()) || i == Pv.SECT2 || i == Pv.SECT4)
                            {
                                return "TIME";
                            }
                            else if (i == Pv.SECT5)
                            {
                                return "TEMP";
                            }
                            else
                            {
                                return "SLOPE";
                            }
                        }
                    }
                }
            }
            return "";
        }
    }
}
