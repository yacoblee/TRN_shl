//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Collections;
//using System.Globalization;

//namespace RPPM.Language {
//  class LocalLanguage {
//    public static int NA = 0;
//    public static int KOREA = 1;
//    public static int ENGLISH = 2;

//    public static string MAIN_TAB_PAGE_SETTING;
//    public static string MAIN_TAB_PAGE_RUN_PROFILE;
//    public static string MAIN_TAB_PAGE_VIEW_PROFILE;
//    public static string MAIN_TAB_PAGE_EXIT;
//    public static string MAIN_LABEL_1ST_OK;
//    public static string MAIN_LABEL_2ND_OK;
//    public static string MAIN_LABEL_1ST_FAILED;
//    public static string MAIN_LABEL_2ND_FAILED;
//    public static string SETTING_TEMP_CONTROLLER_PORT;
//    public static string SETTING_PROFILER_MODEL;
//    public static string SETTING_N2_PPM_BACKUP_TIME;
//    public static string SETTING_CV_LENGTH;
//    public static string SETTING_FTP_HOST_IP;
//    public static string SETTING_FTP_PORT;
//    public static string SETTING_FTP_USER;
//    public static string SETTING_FTP_PASSWORD;
//    public static string SETTING_FTP_EQUIPMENT;
//    public static string SETTING_FTP_NOT_SAVE_RF_TEMP;
//    public static string SETTING_FTP_NOT_BACK_UP_ALL;
//    public static string SETTING_FTP_TC_DATA_SAVE;
//    public static string SETTING_FTP_SAVE_CYCLE;
//    public static string SETTING_USE_WARNING_LIMITS;
//    public static string SETTING_LANGUAGE;
//    public static string SETTING_N2_SENSOR_NO;
//    public static string SETTING_N2_SENSOR_FRQ;
//    public static string SETTING_DATA_READ_TIME;
//    public static string SETTING_DATA_READ_END_TIME;
//    public static string SETTING_PCB_SENSOR_NO;
//    public static string SETTING_SENSOR_AND_1ST_TC_DISTANCE;
//    public static string SETTING_TC_AND_TC_DISTANCE;
//    public static string SETTING_1ST_TC_AND_1ST_ZONE_DISTANCE;
//    public static string SETTING_ZONE_SIZE;
//    public static string SETTING_ALL_APPLY;
//    public static string SETTING_UNIT_DISTANCE;
//    public static string SETTING_UNIT_TEMPERATURE;
//    public static string SETTING_TABLE_ZONE_NAME;
//    public static string SETTING_MMI_ZONE_NAME;
//    public static string SETTING_MMI_TEMPERATURE;
//    public static string SETTING_AUTO_ROTATE;
//    public static string SETTING_DISTANCE;
//    public static string SETTING_SAVE;
//    public static string SETTING_GROUP_SETTING;
//    public static string SETTING_GROUP_FTP;
//    public static string SETTING_GROUP_TC_COUNT;
//    public static string SETTING_GROUP_TC_DISTANCE;
//    public static string SETTING_GROUP_ZONE_SIZE_AND_DISTANCE;
//    public static string SETTING_MAX_PPM;
//    public static string SETTING_MIN_PPM;
//        public static string Setting_RightToLeft;
//    public static string RUN_PROFILE_N2_PLC;
//    public static string HW_STATUS_REFLOW_CONTROLLER_COMMUNICATION;
//    public static string HW_STATUS_INTERNAL_TEMPERATURE;
//    public static string HW_STATUS_LIST_VIEW_CHANNER;
//    public static string HW_STATUS_CV_SPEED_UNIT;
//    public static string HW_STATUS_PPM_UNIT;
//    public static string RUN_PROFILE_VIEW_ZONE_TEMPS;
//    public static string RUN_PROFILE_SENSOR;
//    public static string RUN_PROFILE_GROUPBOX_CYCLE;
//    public static string RUN_PROFILE_GROUPBOX_TIME;
//    public static string RUN_PROFILE_APPLY_FILTER;
//    public static string RUN_PROFILE_PRINT_GRAPH;
//    public static string RUN_PROFILE_PRINT_SCREEN;
//    public static string RUN_PROFILE_CURRENT_PPM;
//    public static string RUN_PROFILE_TOTAL_PPM;
//    public static string RUN_PROFILE_ZONE_CURRENT_TEMP;
//     public static string VIEW_PROFILE_OPEN_DATA_FILE;

//     public static string BUTTON_OK;
//     public static string BUTTON_APPLY;
//     public static string BUTTON_YES;
//     public static string BUTTON_NO;
//     public static string BUTTON_CANCEL;
//     public static string BUTTON_CLOSE;

//    public static string MESSAGE_EXIT;
//    public static string MESSAGE_INI_FILE_IS_INVALID;
//    public static string MESSAGE_INI_FILE_VERSION_DOES_NOT_MATCH;


//    private int type;

//    public LocalLanguage() {
//      initLanguage(NA, null);
//    }

//    public LocalLanguage(int language, Hashtable userdefined) {
//      initLanguage(language, userdefined);
//    }

//    public static int getSystemLanguage() {
//      return getLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
//    }

//    public static int getLanguage(string st) {
//      if (st.Equals("ko") || st.Equals("Korean")) {
//        return KOREA;
//      }
//      else if (st.Equals("en") || st.Equals("English")) {
//        return ENGLISH;
//      }
//      return NA;
//    }

//    public int LanguageType {
//      get {
//        return type;
//      }
//      set {
//        type = value;
//      }
//    }

//    public static string[] getStrings(int type) {
//      if (type == NA) {
//        CultureInfo culture = CultureInfo.CurrentUICulture;
//        string loc = culture.TwoLetterISOLanguageName;
//        return loc.ToUpper().Equals("KO") ? KoreaLanguage.getStrings() : EnglishLanguage.getStrings();
//      }
//      else {
//        return type == KOREA ? KoreaLanguage.getStrings() : EnglishLanguage.getStrings();
//      }
//    }

//    public static string[] GetCode() {
//      Console.WriteLine("check : " + getStrings(0).Length);
//      string[] c = new string[getStrings(0).Length];
//      int i = 0;

//      c[i++] = "T10010=//---- MAIN_TAB_PAGE_SETTING";
//      c[i++] = "T10040=//---- MAIN_TAB_PAGE_RUN_PROFILE";
//      c[i++] = "T10050=//---- MAIN_TAB_PAGE_VIEW_PROFILE";
//      c[i++] = "T10060=//---- MAIN_TAB_PAGE_EXIT";
//      c[i++] = "W10010=//---- MAIN_LABEL_1ST_OK";
//      c[i++] = "W10020=//---- MAIN_LABEL_2ND_OK";
//      c[i++] = "W10030=//---- MAIN_LABEL_1ST_FAILED";
//      c[i++] = "W10040=//---- MAIN_LABEL_2ND_FAILED";
//      c[i++] = "W10050=//---- SETTING_TEMP_CONTROLLER_PORT";
//      c[i++] = "W10070=//---- SETTING_PROFILER_MODEL";
//      c[i++] = "W10080=//---- SETTING_N2_PPM_BACKUP_TIME";
//      c[i++] = "W10110=//---- SETTING_CV_LENGTH";
//      c[i++] = "W10120=//---- SETTING_FTP_HOST_IP";
//      c[i++] = "W10130=//---- SETTING_FTP_PORT";
//      c[i++] = "W10140=//---- SETTING_FTP_USER";
//      c[i++] = "W10150=//---- SETTING_FTP_PASSWORD";
//      c[i++] = "W10160=//---- SETTING_FTP_EQUIPMENT";
//      c[i++] = "W10170=//---- SETTING_FTP_NOT_SAVE_RF_TEMP";
//      c[i++] = "W10180=//---- SETTING_FTP_NOT_BACK_UP_ALL";
//      c[i++] = "W10190=//---- SETTING_FTP_TC_DATA_SAVE";
//      c[i++] = "W10200=//---- SETTING_FTP_SAVE_CYCLE";
//      c[i++] = "W10205=//---- SETTING_USE_WARNING_LIMITS";
//      c[i++] = "W10210=//---- SETTING_LANGUAGE";
//      c[i++] = "W10220=//---- SETTING_N2_SENSOR_NO";
//      c[i++] = "W10230=//---- SETTING_N2_SENSOR_FRQ";
//      c[i++] = "W10240=//---- SETTING_DATA_READ_TIME";
//      c[i++] = "W10245=//---- SETTING_DATA_READ_END_TIME";
//      c[i++] = "W10246=//---- SETTING_PCB_SENSOR_NO";
//      c[i++] = "W10250=//---- SETTING_PCB_COUNT_SENSOR_N2_SENSOR";
//      c[i++] = "W10260=//---- SETTING_N2_SENSOR_AND_N2_SENSOR";
//      c[i++] = "W10270=//---- SETTING_1ST_N2_SENSOR_AND_1ST_ZONE";
//      c[i++] = "W10280=//---- SETTING_ZONE_SIZE";
//      c[i++] = "W10285=//---- SETTING_ALL_APPLY";
//      c[i++] = "W10290=//---- SETTING_UNIT_DISTANCE";
//      c[i++] = "W10300=//---- SETTING_UNIT_TEMPERATURE";
//      c[i++] = "W10301=//---- SETTING_TABLE_ZONE_NAME";
//      c[i++] = "W10302=//---- SETTING_MMI_ZONE_NAME";
//      c[i++] = "W10305=//---- SETTING_MMI_TEMPERATURE";
//      c[i++] = "W10307=//---- SETTING_AUTO_ROTATE";
//      c[i++] = "W10308=//---- SETTING_DISTANCE";
//      c[i++] = "W10310=//---- SETTING_SAVE";
//      c[i++] = "W10311=//---- SETTING_GROUP_SETTING";
//      c[i++] = "W10312=//---- SETTING_GROUP_FTP";
//      c[i++] = "W10313=//---- SETTING_GROUP_N2_SENSOR_SETTING";
//      c[i++] = "W10314=//---- SETTING_GROUP_N2_SENSOR_DISTANCE";
//      c[i++] = "W10315=//---- SETTING_GROUP_INFORMATION_ZONE";
//      c[i++] = "W10316=//---- SETTING_MAX_PPM";
//      c[i++] = "W10317=//---- SETTING_MIN_PPM";
//            c[i++] = "W10318 =//---- Setting_RightToLeft";
//      c[i++] = "W10640=//---- RUN_PROFILE_N2_PLC";
//      c[i++] = "W10660=//---- RUN_PROFILE_REFLOW_CONTROLLER_COMMUNICATION";
//      c[i++] = "W10670=//---- HW_STATUS_INTERNAL_TEMPERATURE";
//      c[i++] = "W10680=//---- HW_STATUS_LIST_VIEW_CHANNER";
//      c[i++] = "W10690=//---- HW_STATUS_CV_SPEED_UNIT";
//      c[i++] = "W10700=//---- HW_STATUS_PPM_UNIT";
//      c[i++] = "W10780=//---- RUN_PROFILE_VIEW_ZONE_TEMPS";
//      c[i++] = "W10790=//---- RUN_PROFILE_SENSOR";
//      c[i++] = "W10835=//---- RUN_PROFILE_GROUPBOX_CYCLE";
//      c[i++] = "W10836=//---- RUN_PROFILE_GROUPBOX_TIME";
//      c[i++] = "W10837=//---- RUN_PROFILE_APPLY_FILTER";
//      c[i++] = "W10838=//---- RUN_PROFILE_PRINT_GRAPH";
//      c[i++] = "W10839=//---- RUN_PROFILE_PRINT_SCREEN";
//      c[i++] = "W10897=//---- RUN_PROFILE_CURRENT_PPM";
//      c[i++] = "W10898=//---- RUN_PROFILE_TOTAL_PPM";
//      c[i++] = "W10899=//---- RUN_PROFILE_ZONE_CURRENT_TEMP";
//      c[i++] = "W10910=//---- VIEW_PROFILE_OPEN_DATA_FILE";
//      c[i++] = "W10920=//---- BUTTON_OK";
//      c[i++] = "W10930=//---- BUTTON_APPLY";
//      c[i++] = "W10940=//---- BUTTON_YES";
//      c[i++] = "W10950=//---- BUTTON_NO";
//      c[i++] = "W10960=//---- BUTTON_CANCEL";
//      c[i++] = "W10970=//---- BUTTON_CLOSE";
//      c[i++] = "W20000=//---- MESSAGE_EXIT";
//      c[i++] = "W20010=//---- MESSAGE_INI_FILE_IS_INVALID";
//      c[i++] = "W20020=//---- MESSAGE_INI_FILE_VERSION_DOES_NOT_MATCH";

//      return c;
//    }

//    private void initLanguage(int type, Hashtable userdefined) {
//      string[] st = getStrings(type);
//      string[] c = new string[st.Length];
//      if (userdefined != null && userdefined.Count > 0) {
//        int i = 0;

//        //---- main tab title
//        c[i++] = "T10010"; //---- MAIN_TAB_PAGE_SETTING
//        c[i++] = "T10040"; //---- MAIN_TAB_PAGE_RUN_PROFILE
//        c[i++] = "T10050"; //---- MAIN_TAB_PAGE_VIEW_PROFILE
//        c[i++] = "T10060"; //---- MAIN_TAB_PAGE_EXIT
//        //---- words.
//        c[i++] = "W10010"; //---- MAIN_LABEL_1ST_OK
//        c[i++] = "W10020"; //---- MAIN_LABEL_2ND_OK
//        c[i++] = "W10030"; //---- MAIN_LABEL_1ST_FAILED
//        c[i++] = "W10040"; //---- MAIN_LABEL_2ND_FAILED
//        c[i++] = "W10050"; //---- SETTING_TEMP_CONTROLLER_PORT
//        c[i++] = "W10070"; //---- SETTING_PROFILER_MODEL
//        c[i++] = "W10080"; //---- SETTING_N2_PPM_BACKUP_TIME
//        c[i++] = "W10110"; //---- SETTING_CV_LENGTH
//        c[i++] = "W10120"; //---- SETTING_FTP_HOST_IP
//        c[i++] = "W10130"; //---- SETTING_FTP_PORT
//        c[i++] = "W10140"; //---- SETTING_FTP_USER
//        c[i++] = "W10150"; //---- SETTING_FTP_PASSWORD
//        c[i++] = "W10160"; //---- SETTING_FTP_EQUIPMENT
//        c[i++] = "W10170"; //---- SETTING_FTP_NOT_SAVE_RF_TEMP
//        c[i++] = "W10180"; //---- SETTING_FTP_NOT_BACK_UP_ALL
//        c[i++] = "W10190"; //---- SETTING_FTP_TC_DATA_SAVE
//        c[i++] = "W10200"; //---- SETTING_FTP_SAVE_CYCLE
//        c[i++] = "W10205"; //---- SETTING_USE_WARNING_LIMITS
//        c[i++] = "W10210"; //---- SETTING_LANGUAGE
//        c[i++] = "W10220"; //---- SETTING_N2_SENSOR_NO
//        c[i++] = "W10230"; //---- SETTING_N2_SENSOR_FRQ
//        c[i++] = "W10240"; //---- SETTING_DATA_READ_TIME
//        c[i++] = "W10245"; //---- SETTING_DATA_READ_END_TIME
//        c[i++] = "W10246"; //---- SETTING_PCB_SENSOR_NO
//        c[i++] = "W10250"; //---- SETTING_SENSOR_AND_1ST_TC_DISTANCE
//        c[i++] = "W10260"; //---- SETTING_TC_AND_TC_DISTANCE
//        c[i++] = "W10270"; //---- SETTING_1ST_TC_AND_1ST_ZONE_DISTANCE
//        c[i++] = "W10280"; //---- SETTING_ZONE_SIZE
//        c[i++] = "W10285"; //---- SETTING_ALL_APPLY
//        c[i++] = "W10290"; //---- SETTING_UNIT_DISTANCE
//        c[i++] = "W10300"; //---- SETTING_UNIT_TEMPERATURE
//        c[i++] = "W10301"; //---- SETTING_TABLE_ZONE_NAME
//        c[i++] = "W10302"; //---- SETTING_MMI_ZONE_NAME
//        c[i++] = "W10305"; //---- SETTING_MMI_TEMPERATURE;
//        c[i++] = "W10307"; //---- SETTING_AUTO_ROTATE;
//        c[i++] = "W10308"; //---- SETTING_DISTANCE;
//        c[i++] = "W10310"; //---- SETTING_SAVE
//        c[i++] = "W10311"; //---- SETTING_GROUP_SETTING
//        c[i++] = "W10312"; //---- SETTING_GROUP_FTP
//        c[i++] = "W10313"; //---- SETTING_GROUP_TC_COUNT
//        c[i++] = "W10314"; //---- SETTING_GROUP_TC_DISTANCE
//        c[i++] = "W10315"; //---- SETTING_GROUP_ZONE_SIZE_AND_DISTANCE
//        c[i++] = "W10316"; //---- SETTING_MAX_PPM
//        c[i++] = "W10317"; //---- SETTING_MIN_PPM
//                c[i++] = "W10318"; //---- Setting_RightToLeft
//                c[i++] = "W10640"; //---- HW_STATUS_TEMP_CONTROLLER_COMMUNICATION_1
//        c[i++] = "W10660"; //---- HW_STATUS_REFLOW_CONTROLLER_COMMUNICATION
//        c[i++] = "W10670"; //---- HW_STATUS_INTERNAL_TEMPERATURE
//        c[i++] = "W10680"; //---- HW_STATUS_LIST_VIEW_CHANNER
//        c[i++] = "W10690"; //---- HW_STATUS_CV_SPEED_UNIT
//        c[i++] = "W10700"; //---- HW_STATUS_PPM_UNIT
//        c[i++] = "W10780"; //---- RUN_PROFILE_VIEW_ZONE_TEMPS
//        c[i++] = "W10790"; //---- RUN_PROFILE_SENSOR
//        c[i++] = "W10835"; //---- RUN_PROFILE_GROUPBOX_CYCLE
//        c[i++] = "W10836"; //---- RUN_PROFILE_GROUPBOX_TIME
//        c[i++] = "W10837"; //---- RUN_PROFILE_APPLY_FILTER
//        c[i++] = "W10838"; //---- RUN_PROFILE_PRINT_GRAPH;
//        c[i++] = "W10839"; //---- RUN_PROFILE_PRINT_SCREEN;
//        c[i++] = "W10897"; //---- RUN_PROFILE_CURRENT_PPM
//        c[i++] = "W10898"; //---- RUN_PROFILE_TOTAL_PPM
//        c[i++] = "W10899"; //---- RUN_PROFILE_ZONE_CURRENT_TEMP
//        c[i++] = "W10910"; //---- VIEW_PROFILE_OPEN_DATA_FILE
//        c[i++] = "W10920"; //---- BUTTON_OK";
//        c[i++] = "W10930"; //---- BUTTON_APPLY";
//        c[i++] = "W10940"; //---- BUTTON_YES";
//        c[i++] = "W10950"; //---- BUTTON_NO";
//        c[i++] = "W10960"; //---- BUTTON_CANCEL";
//        c[i++] = "W10970"; //---- BUTTON_CLOSE";

//        c[i++] = "W20000"; //---- MESSAGE_EXIT;
//        c[i++] = "W20010"; //---- MESSAGE_INI_FILE_IS_INVALID;
//        c[i++] = "W20020"; //---- MESSAGE_INI_FILE_VERSION_DOES_NOT_MATCH;

//        ICollection codes = userdefined.Keys;
//        int j = 0;
//        if (codes != null && codes.Count > 0) {
//          foreach (string orgCode in c) {
//            foreach (string iniCode in codes) {
//              if (iniCode.Equals(orgCode)) {
//                st[j++] = (string)userdefined[iniCode];
//                break;
//              }
//            }
//          }
//        }
//      }
//      initLanguage(st);
//    }

//    private void initLanguage(string[] st) {
//      int i = 0;

//      MAIN_TAB_PAGE_SETTING = st[i++];
//      MAIN_TAB_PAGE_RUN_PROFILE = st[i++];
//      MAIN_TAB_PAGE_VIEW_PROFILE = st[i++];
//      MAIN_TAB_PAGE_EXIT = st[i++];
//      MAIN_LABEL_1ST_OK = st[i++];
//      MAIN_LABEL_2ND_OK = st[i++];
//      MAIN_LABEL_1ST_FAILED = st[i++];
//      MAIN_LABEL_2ND_FAILED = st[i++];
      
//      SETTING_TEMP_CONTROLLER_PORT = st[i++];
//      SETTING_PROFILER_MODEL = st[i++];
//      SETTING_N2_PPM_BACKUP_TIME = st[i++];
//      SETTING_CV_LENGTH = st[i++];
//      SETTING_FTP_HOST_IP = st[i++];
//      SETTING_FTP_PORT = st[i++];
//      SETTING_FTP_USER = st[i++];
      
//      SETTING_FTP_PASSWORD = st[i++];
//      SETTING_FTP_EQUIPMENT = st[i++];
//      SETTING_FTP_NOT_SAVE_RF_TEMP = st[i++];
//      SETTING_FTP_NOT_BACK_UP_ALL = st[i++];
//      SETTING_FTP_TC_DATA_SAVE = st[i++];
//      SETTING_FTP_SAVE_CYCLE = st[i++];
//      SETTING_USE_WARNING_LIMITS = st[i++];
//      SETTING_LANGUAGE = st[i++];
//      SETTING_N2_SENSOR_NO = st[i++];
//      SETTING_N2_SENSOR_FRQ = st[i++];
//      SETTING_DATA_READ_TIME = st[i++];
//      SETTING_DATA_READ_END_TIME = st[i++];
//      SETTING_PCB_SENSOR_NO = st[i++];
      
//      SETTING_SENSOR_AND_1ST_TC_DISTANCE = st[i++];
//      SETTING_TC_AND_TC_DISTANCE = st[i++];
//      SETTING_1ST_TC_AND_1ST_ZONE_DISTANCE = st[i++];
//      SETTING_ZONE_SIZE = st[i++];
//      SETTING_ALL_APPLY = st[i++];
//      SETTING_UNIT_DISTANCE = st[i++];
//      SETTING_UNIT_TEMPERATURE = st[i++];
//      SETTING_TABLE_ZONE_NAME = st[i++];
//      SETTING_MMI_ZONE_NAME = st[i++];
//      SETTING_MMI_TEMPERATURE = st[i++];
//      SETTING_AUTO_ROTATE = st[i++];
//      SETTING_DISTANCE = st[i++];
//      SETTING_SAVE = st[i++];
//      SETTING_GROUP_SETTING = st[i++];
//      SETTING_GROUP_FTP = st[i++];
//      SETTING_GROUP_TC_COUNT = st[i++];
//      SETTING_GROUP_TC_DISTANCE = st[i++];
//      SETTING_GROUP_ZONE_SIZE_AND_DISTANCE = st[i++];
//      SETTING_MAX_PPM = st[i++];
//      SETTING_MIN_PPM = st[i++];
//            Setting_RightToLeft = st[i++];

//      RUN_PROFILE_N2_PLC = st[i++];
//      HW_STATUS_REFLOW_CONTROLLER_COMMUNICATION = st[i++];
//      HW_STATUS_INTERNAL_TEMPERATURE = st[i++];
//      HW_STATUS_LIST_VIEW_CHANNER = st[i++];
//      HW_STATUS_CV_SPEED_UNIT = st[i++];
//      HW_STATUS_PPM_UNIT = st[i++];
//      RUN_PROFILE_VIEW_ZONE_TEMPS = st[i++];
//      RUN_PROFILE_SENSOR = st[i++];

//      RUN_PROFILE_GROUPBOX_CYCLE = st[i++];
//      RUN_PROFILE_GROUPBOX_TIME = st[i++];
//      RUN_PROFILE_APPLY_FILTER = st[i++];
//      RUN_PROFILE_PRINT_GRAPH = st[i++];
//      RUN_PROFILE_PRINT_SCREEN = st[i++];

//      RUN_PROFILE_CURRENT_PPM = st[i++];
//      RUN_PROFILE_TOTAL_PPM = st[i++];
//      RUN_PROFILE_ZONE_CURRENT_TEMP = st[i++];
//      VIEW_PROFILE_OPEN_DATA_FILE = st[i++];
//      BUTTON_OK = st[i++];
//      BUTTON_APPLY = st[i++];
//      BUTTON_YES = st[i++];
//      BUTTON_NO = st[i++];
//      BUTTON_CANCEL = st[i++];
//      BUTTON_CLOSE = st[i++]; 

//      MESSAGE_EXIT = st[i++];
//      MESSAGE_INI_FILE_IS_INVALID = st[i++];
//      MESSAGE_INI_FILE_VERSION_DOES_NOT_MATCH = st[i++];
//    }
//  }
//}
