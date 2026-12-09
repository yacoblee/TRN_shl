    using EunilInterface;
    using EunilInterface.Settings;
    using EunilInterface.UI;

    using System;
    using System.Drawing;
    using System.Windows.Forms;

    using TsmReference;

    namespace TSM_Reflow
    {
        /// <summary>
        /// 은일 설비 폭정보 RS232C 통신 관련 처리입니다.
        /// </summary>
        public partial class Main
        {
            #region Fields

            /// <summary>
            /// 은일 설비 폭정보 통신 객체입니다.
            /// </summary>
            private EunilWidthSerialClient _eunilWidthClient;

            /// <summary>
            /// 현재 적용 중인 은일 통신 설정입니다.
            /// </summary>
            private EunilCommunicationSettings _eunilSettings;

            /// <summary>
            /// 은일 통신 설정 화면을 여는 메인 메뉴입니다.
            /// </summary>
            private ToolStripMenuItem _tsiEunilInterface;

            #endregion

            #region Apply / Initialize / Dispose

            /// <summary>
            /// PREF2 옵션값에 따라 은일 인터페이스를 생성하거나 해제합니다.
            ///
            /// UseEunilInterface = true
            /// → 은일 인터페이스 초기화
            ///
            /// UseEunilInterface = false
            /// → 은일 인터페이스 해제
            /// </summary>
            private void ApplyEunilInterface()
            {
                if (PREF2.Get.UseEunilInterface)
                {
                    InitializeEunilInterface();
                }
                else
                {
                    DisposeEunilInterface();
                }
            }

            /// <summary>
            /// 은일 폭정보 통신을 초기화합니다.
            ///
            /// 설정 파일을 읽고 통신 객체를 생성한 뒤
            /// 프로그램 시작 시 자동 연결을 시도합니다.
            /// </summary>
            private void InitializeEunilInterface()
            {
                if (!PREF2.Get.UseEunilInterface)
                {
                    return;
                }

                /*
                 * 중복 생성 및 이벤트 중복 등록을 방지하기 위해
                 * 기존 객체를 먼저 해제합니다.
                 */
                DisposeEunilInterface();

                try
                {
                    /*
                     * XML에 저장된 은일 통신 설정을 불러옵니다.
                     *
                     * 최초 실행이거나 설정 파일이 없으면
                     * EunilCommunicationSettings의 기본값을 사용합니다.
                     */
                    _eunilSettings = EunilSettingsStorage.Load();

                    /*
                     * 저장된 설정으로 통신 객체를 생성합니다.
                     */
                    _eunilWidthClient = new EunilWidthSerialClient(_eunilSettings);

                    /*
                     * 통신 이벤트를 Main에 연결합니다.
                     */
                    _eunilWidthClient.PortStateChanged += EunilWidthClient_PortStateChanged;

                    _eunilWidthClient.LogOccurred += EunilWidthClient_LogOccurred;

                    _eunilWidthClient.WidthSent += EunilWidthClient_WidthSent;

                    _eunilWidthClient.OkReceived += EunilWidthClient_OkReceived;

                    _eunilWidthClient.Retried += EunilWidthClient_Retried;

                    _eunilWidthClient.CommunicationFailed += EunilWidthClient_CommunicationFailed;

                    _eunilWidthClient.UnexpectedResponseReceived += EunilWidthClient_UnexpectedResponseReceived;

                    /*
                     * 메인 메뉴에 은일 설정 버튼을 추가합니다.
                     */
                    CreateEunilInterfaceMenu();

                    /*
                     * XML 설정의 Enabled와 AutoConnect가 true이면
                     * 저장된 COM 포트로 자동 연결합니다.
                     *
                     * 연결 실패 시 EunilWidthSerialClient 내부에서
                     * 설정된 간격으로 자동 재연결합니다.
                     */
                    _eunilWidthClient.Start();

                    UpdateEunilInterfaceMenuState();
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);

                    UpdateEunilInterfaceMenuState();
                }
            }

            /// <summary>
            /// 은일 통신 이벤트, 포트, 타이머 및 메뉴를 해제합니다.
            /// </summary>
            private void DisposeEunilInterface()
            {
                try
                {
                    if (_eunilWidthClient != null)
                    {
                        /*
                         * Main에 연결한 이벤트를 먼저 해제합니다.
                         */
                        _eunilWidthClient.PortStateChanged -= EunilWidthClient_PortStateChanged;

                        _eunilWidthClient.LogOccurred -= EunilWidthClient_LogOccurred;

                        _eunilWidthClient.WidthSent -= EunilWidthClient_WidthSent;

                        _eunilWidthClient.OkReceived -= EunilWidthClient_OkReceived;

                        _eunilWidthClient.Retried -= EunilWidthClient_Retried;

                        _eunilWidthClient.CommunicationFailed -= EunilWidthClient_CommunicationFailed;

                        _eunilWidthClient.UnexpectedResponseReceived -= EunilWidthClient_UnexpectedResponseReceived;

                        /*
                         * Dispose 내부에서:
                         * - 응답 대기 타이머 중지
                         * - 재연결 타이머 중지
                         * - COM 포트 닫기
                         * - SerialPort 해제
                         * 처리가 수행됩니다.
                         */
                        _eunilWidthClient.Dispose();
                        _eunilWidthClient = null;
                    }

                    _eunilSettings = null;

                    RemoveEunilInterfaceMenu();
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }

            #endregion

            #region Menu

            /// <summary>
            /// 메인 메뉴에 은일 통신 설정 버튼을 생성합니다.
            /// </summary>
            private void CreateEunilInterfaceMenu()
            {
                /*
                 * 이미 생성되어 있으면 중복 추가하지 않습니다.
                 */
                if (_tsiEunilInterface != null)
                {
                    return;
                }

                _tsiEunilInterface = new ToolStripMenuItem();

                _tsiEunilInterface.Name = "tsiEunilInterface";

                _tsiEunilInterface.Size = new Size(110, 20);

                _tsiEunilInterface.Text = "Eunil Interface";

                /*
                 * 기본 상태는 연결되지 않은 상태로 표시합니다.
                 */
                _tsiEunilInterface.BackColor = Color.Pink;

                _tsiEunilInterface.AutoSize = false;

                _tsiEunilInterface.Width = 110;

                _tsiEunilInterface.Margin = new Padding(1, 0, 1, 0);

                _tsiEunilInterface.Click += tsiEunilInterface_Click;

                uiMainMenuStrip.Items.Add(_tsiEunilInterface);
            }

            /// <summary>
            /// 메인 메뉴에서 은일 인터페이스 버튼을 제거합니다.
            /// </summary>
            private void RemoveEunilInterfaceMenu()
            {
                if (_tsiEunilInterface == null)
                {
                    return;
                }

                _tsiEunilInterface.Click -= tsiEunilInterface_Click;

                if (uiMainMenuStrip != null)
                {
                    uiMainMenuStrip.Items.Remove(_tsiEunilInterface);
                }

                _tsiEunilInterface.Dispose();
                _tsiEunilInterface = null;
            }

            /// <summary>
            /// 은일 옵션 및 연결 상태에 따라 메뉴를 갱신합니다.
            /// </summary>
            private void UpdateEunilInterfaceMenuState()
            {
                if (_tsiEunilInterface == null)
                {
                    return;
                }

                if (!PREF2.Get.UseEunilInterface)
                {
                    _tsiEunilInterface.Visible = false;
                    return;
                }

                _tsiEunilInterface.Visible = true;
                _tsiEunilInterface.Enabled = true;

                if (_eunilWidthClient != null && _eunilWidthClient.IsOpen)
                {
                    /*
                     * COM 포트 연결 상태
                     */
                    _tsiEunilInterface.BackColor = Color.Lime;
                }
                else
                {
                    /*
                     * 옵션은 활성화되어 있으나
                     * 포트가 연결되지 않은 상태
                     */
                    _tsiEunilInterface.BackColor = Color.Pink;
                }
            }

            /// <summary>
            /// 은일 통신 메뉴 클릭 시 설정 화면을 표시합니다.
            /// </summary>
            private void tsiEunilInterface_Click(object sender, EventArgs e)
            {
                try
                {
                    /*
                     * 설정 객체가 아직 없다면 XML에서 다시 불러옵니다.
                     */
                    if (_eunilSettings == null)
                    {
                        _eunilSettings = EunilSettingsStorage.Load();
                    }

                    using (var settingForm = new EunilCommunicationSettingForm(_eunilSettings))
                    {
                        DialogResult result = settingForm.ShowDialog(this);

                        if (result != DialogResult.OK || !settingForm.IsSaved)
                        {
                            return;
                        }

                        /*
                         * 설정 화면에서 저장한 객체를 적용합니다.
                         */
                        _eunilSettings = settingForm.Settings;

                        if (_eunilWidthClient == null)
                        {
                            /*
                             * 통신 객체가 없는 경우 전체 초기화를 다시 수행합니다.
                             */
                            InitializeEunilInterface();
                        }
                        else
                        {
                            /*
                             * 현재 포트를 닫고 새 설정으로 다시 연결합니다.
                             *
                             * 설정 Enabled=false이면 포트를 열지 않습니다.
                             */
                            _eunilWidthClient.ApplySettings(_eunilSettings);
                        }

                        UpdateEunilInterfaceMenuState();
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }

            #endregion

            #region Communication Events

            /// <summary>
            /// COM 포트 연결 상태가 변경되었을 때 호출됩니다.
            /// </summary>
            private void EunilWidthClient_PortStateChanged(bool isOpen)
            {
                if (InvokeRequired)
                {
                    BeginInvoke(
                        new Action<bool>(EunilWidthClient_PortStateChanged), isOpen);

                    return;
                }

                UpdateEunilInterfaceMenuState();

                Debugs.Get.MMI.Info(string.Format("[EUNIL] Port state changed. IsOpen={0}", isOpen));

                /*
                 * 추후 프로그램 시작 또는 재연결 성공 시
                 * 현재 폭 SV를 전송하는 로직을 이 지점과
                 * PLC 초기화 완료 조건을 조합하여 추가합니다.
                 *
                 * 포트 연결 직후 바로 송신하면 PLC 폭값이 아직
                 * 초기화되지 않았을 수 있으므로 현재는 송신하지 않습니다.
                 */
            }

            /// <summary>
            /// EunilInterface 라이브러리 로그를 MMI 로그에 기록합니다.
            /// </summary>
            private void EunilWidthClient_LogOccurred(string message)
            {
                Debugs.Get.MMI.Info(message);
            }

            /// <summary>
            /// 폭값의 시리얼 송신이 완료되었을 때 호출됩니다.
            ///
            /// 이 이벤트는 SerialPort.Write 성공이며
            /// 은일 설비의 OK 응답 완료는 아닙니다.
            /// </summary>
            private void EunilWidthClient_WidthSent(decimal width, string protocolValue)
            {
                Debugs.Get.MMI.Info(string.Format("[EUNIL] Width sent. " + "Width={0:0.0}mm, Data={1}<CR>", width, protocolValue));
            }

            /// <summary>
            /// 은일 설비로부터 OK 응답을 수신했을 때 호출됩니다.
            /// </summary>
            private void EunilWidthClient_OkReceived(decimal width)
            {
                Debugs.Get.MMI.Info(string.Format("[EUNIL] Width communication completed. " + "Width={0:0.0}mm", width));
            }

            /// <summary>
            /// OK 응답 미수신으로 재전송할 때 호출됩니다.
            /// </summary>
            private void EunilWidthClient_Retried(int retryCount, int maxRetryCount)
            {
                Debugs.Get.MMI.Info(string.Format("[EUNIL] Width retry. Retry={0}/{1}", retryCount, maxRetryCount));
            }

            /// <summary>
            /// 최대 재전송 횟수를 초과했을 때 호출됩니다.
            /// </summary>
            private void EunilWidthClient_CommunicationFailed(decimal width)
            {
                /*
                 * CommunicationFailed 이벤트는 System.Timers.Timer 스레드에서
                 * 호출될 수 있으므로 UI 스레드로 전환합니다.
                 */
                if (InvokeRequired)
                {
                    BeginInvoke(new Action<decimal>(EunilWidthClient_CommunicationFailed), width);

                    return;
                }

                Debugs.Get.MMI.Info(string.Format("[EUNIL] Width communication failed. " + "Width={0:0.0}mm", width));
            
                /*MessageBox.Show(string.Format(
                            "은일 설비와 폭정보 통신에 실패했습니다.\r\n\r\n" +
                            "전송 폭값: {0:0.0} mm\r\n" +
                            "은일 설비의 전원, 통신 케이블 및 " +
                            "RS232C 설정을 확인해 주세요.",
                            width),
                            "은일 설비 통신 알람",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);*/
                WriteD1258_04_Error(true);
            }

            /// <summary>
            /// OK 이외의 응답 문자열이 들어왔을 때 호출됩니다.
            /// </summary>
            private void EunilWidthClient_UnexpectedResponseReceived(string response)
            {
                Debugs.Get.MMI.Info(string.Format("[EUNIL] Unexpected response received. Data={0}", response));
            }

            #endregion

            #region Send

            /// <summary>
            /// 지정한 폭값을 은일 설비에 송신합니다.
            ///
            /// 프로그램 시작 또는 폭 설정 변경 시
            /// 외부 로직에서 이 메서드를 호출합니다.
            /// </summary>
            /// <param name="widthMm">
            /// mm 단위 폭 설정값
            /// </param>
            /// <returns>
            /// true  : 최초 송신 성공
            /// false : 옵션 비활성, 포트 미연결 또는 송신 실패
            /// </returns>
            private bool SendEunilWidth(
                decimal widthMm)
            {
                if (!PREF2.Get.UseEunilInterface)
                {
                    return false;
                }

                if (_eunilWidthClient == null)
                {
                    Debugs.Get.MMI.Info("[EUNIL] Width send skipped. " + "Client is not initialized.");

                    return false;
                }

                if (!_eunilWidthClient.IsOpen)
                {
                    Debugs.Get.MMI.Info(string.Format("[EUNIL] Width send skipped. " + "Serial port is not open. Width={0:0.0}mm", widthMm));

                    return false;
                }

                return _eunilWidthClient.SendWidth(widthMm);
            }

            #endregion
        }
    }
