using GEM2;

using System.Collections.Generic;
using System.Linq;

using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        /// <summary>
        /// <br>PS: 10023</br>
        /// <br>FS: 10023</br>
        /// </summary>
        /// <param name="ecList"></param>
        private void SetSvValueChangedECList(List<ECID> ecList)
        {
            try
            {
                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.ChangedECList; }
                else { svid = (int)SvidPs.ChangedECList; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    for (int i = 0; i < ecList.Count; i++)
                    {
                        var value = GetEcValue(ecList[i].ID);

                        Gem.OpenListItem(svid);
                        {
                            Gem.AddU1Item(svid, (byte)ecList[i].ID);
                            if (ecList[i].Format == "U1")
                            {
                                Gem.AddU1Item(svid, value.ToByte());
                            }
                            else if (ecList[i].Format == "A")
                            {
                                Gem.AddAsciiItem(svid, value, value.Length);
                            }
                        }
                        Gem.CloseListItem(svid);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10025</br>
        /// <br>FS: 10025</br>
        /// </summary>
        private void SetSvValueAlarmSetList()
        {
            try
            {
                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.AlarmSetList; }
                else { svid = (int)SvidPs.AlarmSetList; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    var values = Alids.Values.ToArray();
                    for (int i = 0; i < values?.Length; i++)
                    {
                        if (values[i].Alcd)
                        {
                            Gem.AddU4Item(svid, (uint)values[i].ID);
                        }
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10026</br>
        /// <br>FS: 10026</br>
        /// </summary>
        private void SetSvValueSubMaterialInfo()
        {
            try
            {
                var info = new List<SubMaterialInfo>();

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.SubMaterialInfo; }
                else { svid = (int)SvidPs.SubMaterialInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    for (int i = 0; i < info?.Count; i++)
                    {
                        Gem.OpenListItem(svid);
                        {
                            if (Cfg.Get.IsFsConnection)
                            {
                                // 260709 jdh
                                // 공정 설비에 장착된 모든 부자재 정보
                                // MLOTTYPE / PORTNO은 Default 0으로 한다.
                                // LAYER: Top(상면)/Bot(하면)/*(구분없음)
                                // 자재를 미리 장착하는 설비일 경우
                                // Loader CAR ID Report시 LOTID, PRODUCTID, PROCESSSEQ, PROCESSID, MLOTPN값은 공백
                                // Lot Operation 시나리오에 따른 'Sub Material Verfication Request' 및 부자재 정보 보고시에는 모든 정보를 입력함
                                //L,13
                                //1. <LOTID> A[40]
                                AddA(svid, info[i].LotID);
                                //2. <PRODUCTID> A[20]
                                AddA(svid, "");
                                //3. <PROCESSID> A[10]
                                AddA(svid, info[i].ProcessID);
                                //4. <PROCESSSEQ> U1
                                AddU1(svid, 0);
                                //5. <MLOTTYPE> U1[1]
                                AddU1(svid, info[i].MLotType);
                                //6. <LAYER> A[10]
                                AddA(svid, info[i].Layer);
                                //7. <MLOTID> A[40]
                                AddA(svid, info[i].MLotId);
                                //8. <MLOTSEQ> A[40]
                                AddA(svid, info[i].MLotSeq);
                                //9. <MLOTPN> A[40]
                                AddA(svid, info[i].MLotPn);
                                //10. <MLOTNAME> A[n]
                                AddA(svid, info[i].MLotName);
                                //11. <MLOTREMARK>A[n]
                                AddA(svid, info[i].MLotRemark);
                                //12. <MLOTNOTE> A[n]
                                AddA(svid, info[i].MLotNote);
                                //13. <PORTNO> U1
                                AddU1(svid, 0);
                            }
                            else
                            {
                                AddA(svid, info[i].LotID);
                                AddA(svid, info[i].ProcessID);
                                Gem.AddU1Item(svid, info[i].MLotType);
                                AddA(svid, info[i].Layer);
                                AddA(svid, info[i].MLotId);
                                AddA(svid, info[i].MLotSeq);
                                AddA(svid, info[i].MLotPn);
                                AddA(svid, info[i].MLotName);
                                AddA(svid, info[i].MLotRemark);
                                AddA(svid, info[i].MLotNote);
                            }
                        }
                        Gem.CloseListItem(svid);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10027 (Not Used)</br>
        /// <br>FS: 10027 (Not Used)</br>
        /// </summary>
        public void SetSvValueOutputSubMaterialInfo()
        {
            try
            {
                // 260709 jdh
                //var svid = 10027;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.OutputSubMaterialInfo; }
                else { svid = (int)SvidPs.OutputSubMaterialInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    AddLOpen(svid);
                    {
                        AddA(svid, "");
                        AddU1(svid, 1);
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");

                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10028</br>
        /// <br>FS: 10028</br>
        /// </summary>
        private void SetSvValueCurrentSubMaterialListAll()
        {
            try
            {
                var info = new List<SubMaterialInfo>();

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentSubMaterialList_All; }
                else { svid = (int)SvidPs.CurrentSubMaterialList_All; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    for (int i = 0; i < info?.Count; i++)
                    {
                        Gem.OpenListItem(svid);
                        {
                            AddA(svid, info[i].LotID);
                            Gem.AddU1Item(svid, info[i].MLotType);
                            AddA(svid, info[i].Layer);
                            AddA(svid, info[i].MLotId);
                            AddA(svid, info[i].MLotSeq);
                            AddA(svid, info[i].MLotPn);
                            AddA(svid, info[i].MLotName);
                            AddA(svid, info[i].MLotRemark);
                            AddA(svid, info[i].MLotNote);
                        }
                        Gem.CloseListItem(svid);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10029</br>
        /// <br>FS: 10029</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueCurrentLoadedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentLoadedLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentLoadedLotInfo; }
                else { svid = (int)SvidPs.CurrentLoadedLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.RecipeId);
                    AddU1(svid, info.ProcessSeq);
                    // 260710 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                    }
                    AddU1(svid, info.StartFlag);
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10030</br>
        /// <br>FS: 10030</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueCurrentUserConfirmedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentUserConfirmedLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentUserConfirmedLotInfo; }
                else { svid = (int)SvidPs.CurrentUserConfirmedLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    // 260710 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);

                        AddLOpen(svid);
                        {
                            for (int i = 0; i < info.CpValues.Count; i++)
                            {
                                AddLOpen(svid);
                                {
                                    AddA(svid, info.CpValues.ElementAt(i).Key);
                                    AddA(svid, info.CpValues.ElementAt(i).Value);
                                }
                                AddLClose(svid);
                            }
                        }
                        AddLClose(svid);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddA(svid, info.LotSplit, 1);

                        AddLOpen(svid);
                        {
                            for (int i = 0; i < info.CpValues.Count; i++)
                            {
                                AddLOpen(svid);
                                {
                                    AddA(svid, info.CpValues.ElementAt(i).Key);
                                    AddA(svid, info.CpValues.ElementAt(i).Value);
                                }
                                AddLClose(svid);
                            }
                        }
                        AddLClose(svid);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10031</br>
        /// <br>FS: 10031</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueCurrentPPSelectedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentPPSelectedLotInfo = info;

                // 260622 jdh
                var svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentPPSelectedLotInfo; }
                else { svid = (int)SvidPs.CurrentPPSelectedLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.RecipeId);
                    AddA(svid, info.ProcessId);
                    AddU1(svid, info.ProcessSeq);
                    // 260708 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        AddU2(svid, info.TotalQty); // u2
                        AddU2(svid, info.ProcessingQty); //u2
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty); // u2
                        AddU4(svid, (uint)info.ProcessingQty); //u2
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddA(svid, info.LotSplit);
                    }

                    AddLOpen(svid);
                    {
                        for (int i = 0; i < info.CpValues.Count; i++)
                        {
                            AddLOpen(svid);
                            {
                                AddA(svid, info.CpValues.ElementAt(i).Key);
                                AddA(svid, info.CpValues.ElementAt(i).Value);
                            }
                            AddLClose(svid);
                        }
                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10032</br>
        /// <br>FS: 10032</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueCurrentStartedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentStartedLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentStartedLotInfo; }
                else { svid = (int)SvidPs.CurrentStartedLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, info.LotId);
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, info.LotRunningType);
                        // 3. <PRODUCTID>
                        AddA(svid, info.ProductId);
                        // 4. <RECIPEID>
                        AddA(svid, info.RecipeId);
                        // 5. <PROCESSID>
                        AddA(svid, info.ProcessId);
                        // 6. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 7. <TOTALQTY>
                        AddU2(svid, info.TotalQty);
                        // 8. <PROCESSINGQTY>
                        AddU2(svid, info.ProcessingQty);
                        // 9. <STARTFLAG>
                        AddU1(svid, info.StartFlag);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, info.UserLotConfirmedResult);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.EndFlag);
                        AddA(svid, info.LotSplit);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10033</br>
        /// <br>FS: 10033</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueCurrentCompletedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentCompletedLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentCompletedLotInfo; }
                else { svid = (int)SvidPs.CurrentCompletedLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, info.LotId);
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, info.LotRunningType);
                        // 3. <PRODUCTID>
                        AddA(svid, info.ProductId);
                        // 4. <RECIPEID>
                        AddA(svid, info.RecipeId);
                        // 5. <PROCESSID>
                        AddA(svid, info.ProcessId);
                        // 6. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 7. <TOTALQTY>
                        AddU2(svid, info.TotalQty);
                        // 8. <PROCESSINGQTY>
                        AddU2(svid, info.ProcessingQty);
                        // 9. <STARTFLAG>
                        AddU1(svid, info.StartFlag);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, info.UserLotConfirmedResult);
                        // 11. <ENDFLAG>
                        AddU1(svid, info.EndFlag);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.EndFlag);
                        AddA(svid, info.LotSplit);
                        AddU4(svid, (uint)info.UnitQty.ToInt());
                        AddLOpen(svid);
                        {
                            for (int i = 0; i < info.SpecInfo?.Count; i++)
                            {
                                AddLOpen(svid);
                                {
                                    var keyVal = info.SpecInfo.ElementAt(i);
                                    AddA(svid, keyVal.Key);
                                    AddA(svid, keyVal.Value);
                                }
                                AddLClose(svid);
                            }
                        }
                        AddLClose(svid);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10034 (Not Used)</br>
        /// <br>FS: 10034 (Not Used)</br>
        /// </summary>
        public void SetSvValueTestLotEndLotInfo()
        {
            try
            {
                // 260709 jdh
                //var svid = 10034;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.TestLotEndLotInfo; }
                else { svid = (int)SvidPs.TestLotEndLotInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, "");
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, 0);
                        // 3. <PRODUCTID>
                        AddA(svid, "");
                        // 4. <RECIPEID>
                        AddA(svid, "");
                        // 5. <PROCESSID>
                        AddA(svid, "");
                        // 6. <PROCESSSEQ>
                        AddU1(svid, 0);
                        // 7. <TOTALQTY>
                        AddU2(svid, 0);
                        // 8. <PROCESSINGQTY>
                        AddU2(svid, 0);
                        // 9. <STARTFLAG>
                        AddU1(svid, 0);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, 0);
                        // 11. <ENDFLAG>
                        AddU1(svid, 0);
                    }
                    else
                    {
                        AddA(svid, "");
                        AddU1(svid, 0);

                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");

                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10035</br>
        /// <br>FS: 10035</br>
        /// </summary>
        public void SetSvValueCurrentLotListAll()
        {
            try
            {
                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentLotList_All; }
                else { svid = (int)SvidPs.CurrentLotList_All; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    for (int i = 0; i < LotInfoListSv.Get.LotList?.Count; i++)
                    {
                        var info = LotInfoListSv.Get.LotList.ElementAt(i).Value;
                        Gem.OpenListItem(svid);
                        {
                            // 260710 jdh
                            if (Cfg.Get.IsFsConnection)
                            {
                                // 1. <LOTID>
                                AddA(svid, info.LotId);
                                // 2. <LOTRUNNINGTYPE>
                                AddU1(svid, info.LotRunningType);
                                // 3. <PRODUCTID>
                                AddA(svid, info.ProductId);
                                // 4. <RECIPEID>
                                AddA(svid, info.RecipeId);
                                // 5. <PROCESSID>
                                AddA(svid, info.ProcessId);
                                // 6. <PROCESSSEQ>
                                AddU1(svid, info.ProcessSeq);
                                // 7. <WIPSEQ>
                                AddU2(svid, info.WipSeq);
                                // 8. <TOTALQTY>
                                AddU2(svid, info.TotalQty);
                                // 9. <PROCESSINGQTY>
                                AddU2(svid, info.ProcessingQty);
                                // 10. <STARTFLAG>
                                AddU1(svid, info.StartFlag);
                                // 11. <USERLOTCONFIRMEDRESULT>
                                AddU1(svid, info.UserLotConfirmedResult);
                                // 12. <ENDFLAG>
                                AddU1(svid, info.EndFlag);
                            }
                            else
                            {
                                AddA(svid, info.LotId);
                                AddU1(svid, info.LotRunningType);
                                AddA(svid, info.ProductId);
                                AddA(svid, info.RecipeId);
                                AddA(svid, info.ProcessId);
                                AddU1(svid, info.ProcessSeq);
                                AddU4(svid, (uint)info.TotalQty);
                                AddU4(svid, (uint)info.ProcessingQty);
                                AddU1(svid, info.StartOrder);
                                AddU1(svid, info.StartFlag);
                                AddU1(svid, info.UserLotConfirmedResult);
                                AddU1(svid, info.EndFlag);
                                AddA(svid, info.LotSplit);
                            }
                        }
                        Gem.CloseListItem(svid);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10036</br>
        /// <br>FS: 10036</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueDeletedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotDeleteInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.DeletedLotInfo; }
                else { svid = (int)SvidPs.DeletedLotInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, info.LotId);
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, info.LotRunningType);
                        // 3. <PRODUCTID>
                        AddA(svid, info.ProductId);
                        // 4. <RECIPEID>
                        AddA(svid, info.RecipeId);
                        // 5. <PROCESSID>
                        AddA(svid, info.ProcessId);
                        // 6. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 7. <TOTALQTY>
                        AddU4(svid, (uint)info.TotalQty);
                        // 8. <PROCESSINGQTY>
                        AddU4(svid, (uint)info.ProcessingQty);
                        // 9. <STARTFLAG>
                        AddU1(svid, info.StartFlag);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, info.UserLotConfirmedResult);
                        // 11. <DELETEORDER>
                        AddU1(svid, info.DeleteOrder);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.DeleteOrder);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10037</br>
        /// <br>FS: 10037</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValuePQChangedLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.PqChangedLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.PQChangedLotInfo; }
                else { svid = (int)SvidPs.PQChangedLotInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, info.LotId);
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, info.LotRunningType);
                        // 3. <PRODUCTID>
                        AddA(svid, info.ProductId);
                        // 4. <RECIPEID>
                        AddA(svid, info.RecipeId);
                        // 5. <PROCESSID>
                        AddA(svid, info.ProcessId);
                        // 6. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 7. <TOTALQTY>
                        AddU4(svid, (uint)info.TotalQty);
                        // 8. <PROCESSINGQTY>
                        AddU4(svid, (uint)info.ProcessingQty);
                        // 9. <STARTFLAG>
                        AddU1(svid, info.StartFlag);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, info.UserLotConfirmedResult);
                        // 11. <PQCHANGEORDER>
                        AddU1(svid, info.PqChangeOrder);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.PqChangeOrder);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10038</br>
        /// <br>FS: 10038</br>
        /// </summary>
        /// <param name="infos"></param>
        private void SetSvValueIdleReasonInfo(List<IdleReasonInfo> infos)
        {
            try
            {
                Pv.Get.IdleReasonInfos = infos;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection)
                {
                    svid = (int)SvidFs.IdleReasonInfo;
                }
                else
                {
                    svid = (int)SvidPs.IdleReasonInfo;
                }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    for (int i = 0; i < infos?.Count; i++)
                    {
                        Gem.OpenListItem(svid);
                        {
                            AddA(svid, infos[i].EioSeq);
                            AddA(svid, infos[i].IdleReasonCode);
                            AddA(svid, infos[i].IdleStartTime);
                            AddA(svid, infos[i].IdleEndTime);
                            AddA(svid, infos[i].IdleNote);
                        }
                        Gem.CloseListItem(svid);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10039</br>
        /// <br>FS: 10039</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLotCancelInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotCancelInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotCancelInfo; }
                else { svid = (int)SvidPs.LotCancelInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.RecipeId);
                    AddA(svid, info.ProcessId);
                    AddU1(svid, info.ProcessSeq);
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                    }
                    AddA(svid, info.CancelCode);
                    AddA(svid, info.CancelText);
                    AddU1(svid, info.CancelOrder);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10040</br>
        /// <br>FS: 10040</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLotPauseInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotPauseInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotPauseInfo; }
                else { svid = (int)SvidPs.LotPauseInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.RecipeId);
                    AddA(svid, info.ProcessId);
                    AddU1(svid, info.ProcessSeq);
                    if (Cfg.Get.IsFsConnection)
                    {
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                    }
                    AddA(svid, info.PauseCode);
                    AddA(svid, info.PauseText);
                    AddU1(svid, info.PauseOrder);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10041</br>
        /// <br>FS: 10041</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLotResumeInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotResumeInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotResumeInfo; }
                else { svid = (int)SvidPs.LotResumeInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.RecipeId);
                    AddA(svid, info.ProcessId);
                    AddU1(svid, info.ProcessSeq);
                    // 260710 jdh
                    if (Cfg.Get.IsFsConnection)
                    {
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                    }
                    AddA(svid, info.PauseCode);
                    AddA(svid, info.PauseText);
                    Gem.AddU1Item(svid, info.ResumeOrder);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10042</br>
        /// <br>FS: 10042</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLotAbortInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotAbortInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotAbortInfo; }
                else { svid = (int)SvidPs.LotAbortInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {

                    AddA(svid, info.LotId);
                    AddU1(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.RecipeId);
                    AddA(svid, info.ProcessId);
                    AddU1(svid, info.ProcessSeq);
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        AddU2(svid, info.TotalQty);
                        AddU2(svid, info.ProcessingQty);
                    }
                    else
                    {
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                    }
                    AddA(svid, info.AbortCode);
                    AddA(svid, info.AbortText);
                    AddU1(svid, info.AbortOrder);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10043</br>
        /// <br>FS: 10043</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLastOperatorCallInfo(OperatorCallInfo info)
        {
            try
            {
                Pv.Get.LastOperatorCallInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LastOperatorCallInfo; }
                else { svid = (int)SvidPs.LastOperatorCallInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    Gem.AddU1Item(svid, info.CallType);
                    AddA(svid, info.OpcallCode);
                    AddA(svid, info.OpcallText);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10046 (Not Used)</br>
        /// <br>FS: 10046</br>
        /// </summary>
        public void SetSvValueMaterialAPDMaterialInfo()
        {
            try
            {
                // 260709 jdh
                //var svid = 10046;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.MaterialAPDMaterialInfo; }
                else { svid = (int)SvidPs.MaterialAPDMaterialInfo; }
                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, "");
                        // 2. <PANELLID>
                        AddA(svid, "");
                        // 3. <LOTRUNNINGTYPE>
                        AddU1(svid, 0);
                        // 4. <PRODUCTID>
                        AddA(svid, "");
                        // 5. <RECIPEID>
                        AddA(svid, "");
                        // 6. <PROCESSID>
                        AddA(svid, "");
                        // 7. <PROCESSSEQ>
                        AddU1(svid, 0);
                        // 8. <WIPSEQ>
                        AddU2(svid, 0);
                        // 9. <TOTALQTY>
                        AddU2(svid, 0);
                        // 10. <PROCESSINGQTY>
                        AddU2(svid, 0);
                        // 11. <STARTFLAG>
                        AddU1(svid, 0);
                        // 12. <ENDFLAG>
                        AddU1(svid, 0);
                    }
                    else
                    {
                        AddA(svid, "");
                        AddA(svid, "");

                        AddU1(svid, 0);

                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");

                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);

                        AddU1(svid, 0);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10047</br>
        /// <br>FS: 10047</br>
        /// </summary>
        /// <param name="info"></param>
        private void SetSvValueLotAPDLotInfo(LotInfo info)
        {
            try
            {
                Pv.Get.LotApdLotInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotAPDLotInfo; }
                else { svid = (int)SvidPs.LotAPDLotInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        // 1. <LOTID>
                        AddA(svid, info.LotId);
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, info.LotRunningType);
                        // 3. <PRODUCTID>
                        AddA(svid, info.ProductId);
                        // 4. <RECIPEID>
                        AddA(svid, info.RecipeId);
                        // 5. <PROCESSID>
                        AddA(svid, info.ProcessId);
                        // 6. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 7. <WIPSEQ>
                        AddU2(svid, info.WipSeq);
                        // 8. <TOTALQTY>
                        AddU2(svid, info.TotalQty);
                        // 9. <PROCESSINGQTY>
                        AddU2(svid, info.ProcessingQty);
                        // 10. <STARTFLAG>
                        AddU1(svid, info.StartFlag);
                        // 11. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, info.UserLotConfirmedResult);
                        // 12. <ENDFLAG>
                        AddU1(svid, info.EndFlag);
                    }
                    else
                    {
                        AddA(svid, info.LotId);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductId);
                        AddA(svid, info.RecipeId);
                        AddA(svid, info.ProcessId);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.EndFlag);
                        AddA(svid, info.LotSplit);
                    }
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10050</br>
        /// <br>FS: 10050</br>
        /// </summary>
        /// <param name="info"></param>
        public void SetSvValueCurrentUserConfirmedSpecInfo(LotInfo info)
        {
            try
            {
                Pv.Get.CurrentUserConfirmedSpecInfo = info;

                // 260622 jdh
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentUserConfirmedSPECInfo; }
                else { svid = (int)SvidPs.CurrentUserConfirmedSPECInfo; }

                Gem.CloseMsg(svid);

                Gem.OpenListItem(svid);
                {
                    AddA(svid, info.LotId);
                    Gem.AddU1Item(svid, info.LotRunningType);
                    AddA(svid, info.ProductId);
                    AddA(svid, info.ProcessId);
                    Gem.AddU1Item(svid, info.ProcessSeq);
                    Gem.AddU1Item(svid, info.UserLotConfirmedResult);
                    Gem.OpenListItem(svid);
                    {
                        for (int i = 0; i < info.CpValues.Count; i++)
                        {
                            Gem.OpenListItem(svid);
                            {
                                AddA(svid, info.CpValues.ElementAt(i).Key);
                                AddA(svid, info.CpValues.ElementAt(i).Value);
                            }
                            Gem.CloseListItem(svid);
                        }
                    }
                    Gem.CloseListItem(svid);
                }
                Gem.CloseListItem(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }

        }

        /// <summary>
        /// <br>PS: 10051 (Not Used)</br>
        /// <br>FS: 10051 (Not Used)</br>
        /// </summary>
        public void SetSvValuePanelTrackingData()
        {
            try
            {
                // 260709 jdh
                //var svid = 10051;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.PanelTrackingData; }
                else { svid = (int)SvidPs.PanelTrackingData; }
                Gem.CloseMsg(svid);

                AddLOpen(svid); // 9
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 1. <LOTID>
                        AddA(svid, "");
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, 0);
                        // 3. <PRODUCTID>
                        AddA(svid, "");
                        // 4. <PROCESSID>
                        AddA(svid, "");
                        // 5. <PROCESSSEQ>
                        AddU1(svid, 0);
                        // 6. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, 0);
                        // 7. <PREVIOUS_EQPID>
                        AddA(svid, "");
                        // 8. L,n
                        AddLOpen(svid); // n
                        {
                            //    1. L,3
                            AddLOpen(svid);
                            {
                                //        1. <BOOKID>
                                AddA(svid, "");
                                //        2. <PANELID>
                                AddA(svid, "");
                                //        3. <TOPPLATEID>
                                AddA(svid, "");
                                //     ......
                            }
                            AddLClose(svid);
                        }
                        AddLClose(svid);
                    }
                    else
                    {
                        AddA(svid, "");
                        AddU1(svid, 0);
                        AddA(svid, "");
                        AddA(svid, "");
                        AddU1(svid, 0);

                        AddU1(svid, 0);
                        AddA(svid, "");
                        AddA(svid, "");
                        AddLOpen(svid); // n
                        {
                            AddLOpen(svid);
                            {
                                AddA(svid, "");
                                AddA(svid, "");
                                AddA(svid, "");
                            }
                            AddLClose(svid);
                        }
                        AddLClose(svid);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10052 (Not Used)</br>
        /// <br>FS: 10052</br>
        /// </summary>
        public void SetSvValueLotScrapInfo()
        {
            try
            {
                // 260709 jdh
                //var svid = 10052;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.LotScrapInfo; }
                else { svid = (int)SvidPs.LotScrapInfo; }
                Gem.CloseMsg(svid);

                AddLOpen(svid); // 17
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 1. <LOTID>
                        AddA(svid, "");
                        // 2. <LOTRUNNINGTYPE>
                        AddU1(svid, 0);
                        // 3. <PRODUCTID>
                        AddA(svid, "");
                        // 4. <RECIPEID>
                        AddA(svid, "");
                        // 5. <PROCESSID>
                        AddA(svid, "");
                        // 6. <PROCESSSEQ>
                        AddU1(svid, 0);
                        // 7. <TOTALQTY>
                        AddU2(svid, 0);
                        // 8. <PROCESSINGQTY>
                        AddU2(svid, 0);
                        // 9. <STARTFLAG>
                        AddU1(svid, 0);
                        // 10. <USERLOTCONFIRMEDRESULT>
                        AddU1(svid, 0);
                        // 11. <ENDFLAG>
                        AddU1(svid, 0);
                        // 12. <INPUTQTY>
                        AddU1(svid, 0);
                        // 13. <OUTPUTQTY>
                        AddU1(svid, 0);
                        // 14. <SCRAPQTY>
                        AddU1(svid, 0);
                        // 15. L,n
                        AddLOpen(svid);
                        {
                            // 1. L,3
                            AddLOpen(svid); // n
                            {
                                // 1. <SCRAPCODE>
                                AddA(svid, "");
                                // 2. <SCRAPNAME>
                                AddA(svid, "");
                                // 3. <SCRAPQTY>
                                AddU1(svid, 0);
                                // ......
                            }
                            AddLClose(svid);
                        }
                        AddLClose(svid);
                    }
                    else
                    {
                        AddA(svid, "");
                        AddU1(svid, 0);
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");

                        AddU1(svid, 0);
                        AddU4(svid, 0);
                        AddU4(svid, 0);
                        AddU1(svid, 0);
                        AddU1(svid, 0);

                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddU4(svid, 0);
                        AddU4(svid, 0);
                        AddU4(svid, 0);

                        AddA(svid, "");
                        AddLOpen(svid); // n
                        {
                            //AddL(svid); // 3
                            //{
                            //    AddA(svid, "", 10);
                            //    AddA(svid, "", 40);
                            //    AddU4(svid, 0);
                            //}
                            //AddL2(svid);
                        }
                        AddLClose(svid);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10053 (Not Used)</br>
        /// <br>FS: 10053 (Not Used)</br>
        /// </summary>
        public void SetSvValueCurrentLotIDList_All()
        {
            try
            {
                // 260709 jdh
                //var svid = 10053;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.CurrentLotIDList_All; }
                else { svid = (int)SvidPs.CurrentLotIDList_All; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260710 jdh
                        AddA(svid, "");
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10054 (Not Used)</br>
        /// <br>FS: 10054</br>
        /// </summary>
        public void SetSvValuePersonalSeqInsfectionInfo()
        {
            try
            {
                /// 260709 jdh
                //var svid = 10054;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.PersonalSeqInsfectionInfo; }
                else { svid = (int)SvidPs.PersonalSeqInsfectionInfo; }
                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 260723 jdh
                    }
                    else
                    {
                        AddU1(svid, 0);
                        AddU1(svid, 0);
                        AddA(svid, "");
                        AddA(svid, "");
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10055 (Not Used)</br>
        /// <br>FS: 10055 (Not Used)</br>
        /// </summary>
        public void SetSvValueSubMaterialMeasurementInfo()
        {
            try
            {
                // 260709 jdh
                //var svid = 10055;
                int svid = 0;
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.SubMaterialMeasurementInfo; }
                else { svid = (int)SvidPs.SubMaterialMeasurementInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    AddA(svid, "");
                    AddA(svid, "");
                    AddU1(svid, 0);
                    AddA(svid, "");
                    AddA(svid, "");

                    AddU1(svid, 0);
                    AddLOpen(svid);
                    {
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                        AddA(svid, "");
                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        /// <summary>
        /// <br>PS: 10059</br>
        /// <br>FS: 10058</br>
        /// </summary>
        /// <param name="info"></param>
        public void SetSvValue_PanelProcessingInfo(PanelProcessingInfo info)
        {
            try
            {
                Pv.Get.PanelProcessingInfo = info;

                int svid = 0;
                // 260622 jdh
                if (Cfg.Get.IsFsConnection) { svid = (int)SvidFs.PanelProcessingInfo; }
                else { svid = (int)SvidPs.PanelProcessingInfo; }

                Gem.CloseMsg(svid);

                AddLOpen(svid);
                {
                    if (Cfg.Get.IsFsConnection)
                    {
                        // 1. <PANELID>
                        AddA(svid, info.SlotInfos[0] != null ? info.SlotInfos[0].PanelID : "");
                        // 2. <LOTID>
                        AddA(svid, info.LotID);
                        // 3. <RECIPEID>
                        AddA(svid, info.RecipeID);
                        // 4. <PROCESSID>
                        AddA(svid, info.ProcessID);
                        // 5. <PROCESSSEQ>
                        AddU1(svid, info.ProcessSeq);
                        // 6. <CARID>
                        AddA(svid, "");
                        // 7. <SLOTSEQ>
                        // 261001 jdh U1이어서 생산수량 255 넘어갈 경우 에러 발생 -> CNS쪽에서 0으로 고정해서 보내달라함
                        //AddU1(svid, info.SlotInfos[0] != null ? (byte)info.SlotInfos[0].SlotSeq : (byte)0);
                        AddU1(svid, 0);
                        // 8. L,4
                        AddLOpen(svid);
                        {
                            // 1. <QUADID_1>
                            //AddA(svid, info.QUADID_1);
                            // 2. <QUADID_2>
                            //AddA(svid, info.QUADID_2);
                            // 3. <QUADID_3>
                            //AddA(svid, info.QUADID_1);
                            // 4. <QUADID_4>
                            //AddA(svid, info.QUADID_1);
                        }
                        AddLClose(svid);
                    }
                    else
                    {
                        AddA(svid, info.LotID);
                        AddU1(svid, info.LotRunningType);
                        AddA(svid, info.ProductID);
                        AddA(svid, info.RecipeID);
                        AddA(svid, info.ProcessID);
                        AddU1(svid, info.ProcessSeq);
                        AddU4(svid, (uint)info.TotalQty);
                        AddU4(svid, (uint)info.ProcessingQty);
                        AddU1(svid, info.StartOrder);
                        AddU1(svid, info.StartFlag);
                        AddU1(svid, info.UserLotConfirmedResult);
                        AddU1(svid, info.EndFlag);

                        AddLOpen(svid);
                        {
                            for (int i = 0; i < info.SlotInfos?.Count; i++)
                            {
                                AddLOpen(svid);
                                {
                                    AddU4(svid, info.SlotInfos[i].SlotSeq);
                                    AddA(svid, info.SlotInfos[i].PanelID);
                                }
                                AddLClose(svid);
                            }
                        }
                        AddLClose(svid);
                    }
                }
                AddLClose(svid);
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

    }
}
