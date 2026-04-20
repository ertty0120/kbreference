
/*=========================================================================================
'   Author :  Bella
'
'   Company:  SHSystem
'
'   Date   :  November 1, 2015
'   
'   Comment:  다이제 서버 엔진
'=========================================================================================*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;


using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;


using Common;
using System.Threading;
using Server.Session;
using Server.Request;
using Common.Biz;
using Shsystem;
using Shsystem.DigetClass;
using Shsystem.Network;
using System.Data.SqlClient;
using System.Text;
using System.IO;
using System.ComponentModel;
using System.Net.Mail;
using System.Net.Mime;
using Server.Command;
using System.Net;
using System.Net.Json;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Runtime.CompilerServices;
using static System.Collections.Specialized.BitVector32;
using LibSHProtocol;

namespace Server
{
    /// <summary>
    /// 서버엔진은 AppServer를 상속받고 Appserver 타입은 SHSession(자체 만든세션)과 SHRequestInfo(실제 들어온 패킷을 헤더와 바디로 분리)으로 타입을 지정하면된다.
    /// </summary>
    public class DigetServer : AppServer<SHSession, SHRequestInfo>
    {
        
        private readonly object syncRoot = new object();   //스레드 동기화 OBJECT 

        
        /// <summary>
        /// Key: 장치ID
        /// Value: 장치수신포트 Session
        /// 장치,서버,관리소프트웨어 통신시 수신 세션 찾을 때 사용
        /// </summary>
        //public static Dictionary<int, SHSessionMacPair> DeviceSessionDic = new Dictionary<int, SHSessionMacPair>();

        /// <summary>
        /// Key: 장치맥
        /// Value: 장치아이디
        /// 관리소프트웨어에게 연결된 장치 아이디 보내줄 때 사용
        /// </summary>
        public static Dictionary<int, EModel> SearchedDeviceDic = new Dictionary<int, EModel>();
        private static Dictionary<int, EModel> SessionClosedDeviceDic = new Dictionary<int, EModel>();
        internal static DIGET_CLIENTSETTING setting { get; set; }   //클라이언트 DB 세팅값 프로퍼티
        internal static DIGET_WORKOPTION worksetting { get; set; }  //근태 DB 세팅값 프로퍼티

        internal static ThreadTimerHelper syncTimer = null;    // 장치&사용자 동기화 타이머
        internal static ThreadTimerHelper workTimer = null;    // 근태 처리 타이머
        //internal static ThreadTimerHelper LinkDBUserTimer = null;    // 외부DB 사용자 동기화 처리 타이머
        //internal static ThreadTimerHelper DBBackupTimer = null;    // DB백업 타이머
        //internal static ThreadTimerHelper AutoDeleteUserTimer = null;    // 기간지난 사용자 삭제 타이머
        //internal static ThreadTimerHelper ErpSyncTimer = null;    // erpsynctime 테이블 시간체크 timer
        //internal static ThreadTimerHelper VerifySendTimer = null;    // 원광대용. 한시간에 한번씩 
        internal static ThreadTimerHelper LogWriteTimer = null;    // erpsynctime 테이블 시간체크 timer
        //internal static ThreadTimerHelper AutoFoodTimer = null;    // 한국전기연구원용. 한시간에 한번씩 
        //internal static ThreadTimerHelper AutoWorkTempKICTimer = null;    // 한국형사정책연구원용. 1분에 한번씩 
        //internal static ThreadTimerHelper AutoWorkTempKICTimer = null;    // 한국형사정책연구원용. 1분에 한번씩 
        internal static ThreadTimerHelper deviceClearTimeSettingTimer = null;
        internal static ThreadTimerHelper SetClearMasterUserSettingBatchTimer = null;
        internal static ThreadTimerHelper SetClearUserSettingBatchTimer = null;
        internal static ThreadTimerHelper SetClearUserSettingTimer = null;//배치시 전송 실패된거 다시 내림
        internal static ThreadTimerHelper UserKBTimer = null;//사용자 전송 실패된거 다시 내림
        public static int RegUserCount = 0;
        public static int DelUserCount = 0;
        public static bool bLinkDBUser = false; //외부db동기화
        //public static bool bLinkDBWork = false; //외부db동기화
        public static bool bLinkDBFood = false; //외부db동기화
        public static int workErpType = 0; //0:기타 1:ecount 2:bizmeka
        //internal ThreadTimerHelper deviceTimer = null;  // 장치연결상태 동기화 타이머
        internal static System.Timers.Timer deviceTimer = null;  // 장치연결상태 동기화 타이머
        private bool isskipmasterdifferencecheck = false;
        private bool istesting = false; // 테스트환경 여부 체크 (3분마다 전송)
        System.Diagnostics.PerformanceCounter cpuCounter = null;
        System.Diagnostics.PerformanceCounter ramCounter = null;

        public static string Customizing = "";
        private struct GET_USER
        {
            public string S_ID;//학번
            public string issueseq; // 발급차수
            public string S_NAME;
            public string S_SEX;
            public string roomno; //방번호
            public string S_STATE;
            public string S_CARDNUM;
            public string codedept; //학과코드
            public string HAKGWA;//학과명
            public string codebuild;//건물코드
            public string namebuild;//건물명
            public string dateofin;//입실일자
            public string dateofout;//퇴실일자

        }
        /// <summary>
        /// 생성자
        /// </summary>
        public DigetServer()
            : base(new DefaultReceiveFilterFactory<SHReceiveFilter, SHRequestInfo>())
        {
            Common.Biz.Global.LoginID = "Server";
            //190515 수정
            //Customizing = Global.linkDBbiz.GetCustomizing();
            Customizing = Global.clientSetting.companyName;
            StringBuilder strIniRead = new StringBuilder();
            CommonUtill.GetPrivateProfileString("SQLServer", "timeout", "100", strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
            Common.Biz.Global.ntimeout = Convert.ToInt32(strIniRead.ToString());

            string path = System.IO.Directory.GetCurrentDirectory() ;
            strIniRead = new StringBuilder(Int16.MaxValue);
            CommonUtill.GetPrivateProfileString("Face", "Folder", path , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
            Global.faceTemplateFolder = strIniRead.ToString() + @"\FaceTemplate";

            string istestingconfigvalue = string.Empty;
            strIniRead = new StringBuilder();
            CommonUtill.GetPrivateProfileString("TEST", "istesting", "F", strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
       
            istestingconfigvalue = strIniRead.ToString();
            
            istesting = istestingconfigvalue.ToLower().Contains('t');
            if(istesting)
            {
                Console.WriteLine("Running in Testing mode");
            }
            else
            {
                Console.WriteLine("Running in Production mode");
            }
        }

        /// <summary>
        /// 암호화된 패킷 바디 복호화
        /// </summary>
        /// <param name="encBody">암호화된 패킷바디</param>
        /// <returns>복호화된 패킷바디</returns>
        public static byte[] decRequestBody(byte[] encBody)
        {
            try
            {
                int inlen = encBody.Length - (Define.HEADER_SIZE + Define.TAIL_SIZE);
                byte[] inbuf = new byte[inlen];
                Buffer.BlockCopy(encBody, Define.HEADER_SIZE, inbuf, 0, inlen);
                byte[] decPacket = Encrypt.AES_packet_dec(inbuf, (UInt32)inbuf.Length);

                int strLen = (int)decPacket[2] * 256 + (int)decPacket[1];
                return decPacket.SubArray(0, strLen);
            }
            catch (Exception)
            {
                return encBody;
            }
            
        }

        /// <summary>
        /// Bella TCP 서버 객체 가져오기
        /// </summary>
        /// <returns></returns>
        public DigetServer getTCPServer()
        {
            DigetServer server = this.Bootstrap.AppServers.FirstOrDefault(s => s.Name.Equals("BellaTCP", StringComparison.OrdinalIgnoreCase)) as DigetServer;
            return server;
        }

        /// <summary>
        /// GatewayTCP 서버 객체 가져오기
        /// </summary>
        /// <returns></returns>
        public DaeUGatewayServer getGatewayTCPServer()
        {
            DaeUGatewayServer server = this.Bootstrap.AppServers.FirstOrDefault(s => s.Name.Equals("DaeUGatewayTCP", StringComparison.OrdinalIgnoreCase)) as DaeUGatewayServer;
            return server;
        }

        /// <summary>
        /// 수신용 장치 세션 객체 가져오기
        /// </summary>
        /// <param name="id">장치아이디</param>
        /// <returns>장치수신세션</returns>
        public static SHSession GetDeviceOnlineSession(SHSession session, int id, int port, EModel eModel)
        {
            if (eModel == EModel.OTR600 || eModel == EModel.LockACU || eModel == EModel.LockLCU || eModel == EModel.ACU100)
            {
                id = (id / 10000) * 10000;
            }

            List<SHSession> deviceSessionList = session.AppServer.GetAllSessions().Where(r => (r.IsDevice == true && r.DeviceID == id)).ToList();

            //SHF의 경우 tempSession.LocalEndPoint.Port 가 7010만 있는 경우가 있음. dummy로 연결안되는 문제 발생
            if (deviceSessionList.Count > 0){
                foreach(SHSession tempSession in deviceSessionList){
                    if(tempSession.LocalEndPoint.Port == port)
                        return tempSession;
                }
            }
            
            return null;
        }
        public static List<SHSession> GetDeviceOnlineSessionByDeviceID(SHSession session, int id,  EModel eModel)
        {
            if (eModel == EModel.OTR600 || eModel == EModel.LockACU || eModel == EModel.LockLCU || eModel == EModel.ACU100)
            {
                id = (id / 10000) * 10000;
            }

            List<SHSession> deviceSessionList = session.AppServer.GetAllSessions().Where(r => (r.IsDevice == true && r.DeviceID == id)).ToList();

            //SHF의 경우 tempSession.LocalEndPoint.Port 가 7010만 있는 경우가 있음. dummy로 연결안되는 문제 발생
            return deviceSessionList;
        }
        public static SHSession GetDeviceOnlineSession(SHSession session, int id, int sPort, int rPort)
        {
            List<SHSession> deviceSessionList = session.AppServer.GetAllSessions().Where(r => (r.IsDevice == true && r.DeviceID == id)).ToList();

            //SHF의 경우 tempSession.LocalEndPoint.Port 가 7010만 있는 경우가 있음. dummy로 연결안되는 문제 발생
            if (deviceSessionList.Count > 0)
            {
                foreach (SHSession tempSession in deviceSessionList)
                {
                    if (tempSession.LocalEndPoint.Port == sPort || tempSession.LocalEndPoint.Port == rPort)
                        return tempSession;
                }
            }

            return null;
        }
        

        /// <summary>
        /// 연결된 세션이 닫혔을 때 DeviceSessionDic에서 수신용 장치 세션 제거
        /// </summary>
        /// <param name="session">끊어진 세션</param>
        public static void RemoveOnlineSession(SHSession session)
        {
            if (session.LocalEndPoint.Port == Global.SendPort)
            {
                Global.devicebiz.DeleteDeviceStatus(session.DeviceID);
            }
        }

        /// <summary>
        /// 새로운 세션이 붙었을 때 알림
        /// </summary>
        /// <param name="session">연결된 세션</param>
        protected override void OnNewSessionConnected(SHSession session)
        {
            //Console.WriteLine(string.Format("OnNewSessionConnected ID[{0}], PORT[{1}]", session.DeviceID, session.LocalEndPoint.Port));

            if (session.LocalEndPoint.Port == Global.ClientPort)
                session.IsDevice = false;
            else
                session.IsDevice = true;
            //List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true).ToList();
            //CommonUtill.LogFile("session","new " + session.DeviceID.ToString() + "/" + session.LocalEndPoint.Port.ToString());
            //foreach (SHSession sess in deviceSessionList)
            //{
            //    CommonUtill.LogFile("session", "session " + sess.DeviceID.ToString() + "/" + sess.LocalEndPoint.Port.ToString() + "/new" + session.LocalEndPoint.Port.ToString());
            //}
            base.OnNewSessionConnected(session);
        }
           
        /// <summary>
        /// 세션 연결이 끊어질 때 알림
        /// </summary>
        /// <param name="session">끊어진 세션</param>
        /// <param name="reason">끊어진 원인</param>
        protected override void OnSessionClosed(SHSession session, CloseReason reason)
        {
            lock (SessionClosedDeviceDic)
            {
                try
                {
                    if ((EModel)session.Model != EModel.SHF2000 &&
                        (EModel)session.Model != EModel.SHF2000N &&
                        (EModel)session.Model != EModel.SHF3000 &&
                        (EModel)session.Model != EModel.SHF3000N &&
                        (EModel)session.Model != EModel.UNKNOWN &&
                        session.LocalEndPoint.Port == Global.SendPort)
                    {
                        if (!SessionClosedDeviceDic.ContainsKey(session.DeviceID))
                        {
                            SessionClosedDeviceDic.Add(session.DeviceID, (EModel)session.Model);
                        }
                        var dss = GetDeviceOnlineSession(session, session.DeviceID, Global.RecvPort, session.Model);
                        if (dss != null)
                        {
                            CommonUtill.LogFile("session", "OnSessionClosed " + Global.SendPort.ToString() + "끊김 session Close " + session.DeviceID.ToString()
                                + "/" + session.RemoteEndPoint.Address.ToString());
                            dss.Close();
                        }
                    }
                    if (session.LocalEndPoint.Port == Global.RecvPort)
                    {
                        var dss = GetDeviceOnlineSession(session, session.DeviceID, Global.SendPort, session.Model);
                        if (dss != null)
                        {
                            CommonUtill.LogFile("session", "OnSessionClosed " + Global.RecvPort.ToString() + "끊김 session Close " + session.DeviceID.ToString()
                                + "/" + session.RemoteEndPoint.Address.ToString());
                            dss.Close();
                        }
                    }
                }
                catch { }
            }
            DigetServer.RemoveOnlineSession(session);
            base.OnSessionClosed(session, reason);
        }
        private int mnSleepTime = 1000;
        private string mUserSyncHour = "00:00";
        /// <summary>
        /// 서버 시작될 때 오버라이트 함수
        /// </summary>
        protected override void OnStarted()
        {
            #region 테스트용 (사용안함)
            //DataTable test = Global.syncbiz.SelectTimeSync();
            //IEnumerable<DataRow[]> rowdata = (from r in test.AsEnumerable()
            //                                  group r by r["deviceID"]).
            //               Select(g => g.OrderBy(r => r["deviceID"]).ToArray());
            ////DataRow[][] rowdic = rowdata.ToArray();
            //Dictionary<int, DataRow[]> syncDic = rowdata.ToDictionary(r => (int)r[0]["deviceID"]);
          
            //foreach (var connectID in DeviceSessionDic.Keys)
            //{
            //    if(syncDic.Keys.Contains(connectID))
            //    {
            //        DataRow[] values = syncDic[connectID];
            //        SHSession dss = GetDeviceOnlineSession(connectID);
            //        if (dss != null)
            //        {
            //            foreach (DataRow syncvalue in values)
            //            {
            //                byte[] packet = (byte[])syncvalue["packetData"];
            //                dss.Send(packet, 0, packet.Length); 
            //            }
            //        }           
            //    }
            //}
            //return;
            #endregion

            if (this.Name == "BellaTCP")
            {
                CommonUtill.LogFile("Server", "DigetServer Start");
            }
            
            //Global.shfprotocol =  Global.devicebiz.SelectSHFProtocol();
            StringBuilder temp = new StringBuilder();
            temp.Capacity = 100;
            mnSleepTime = CommonDefine.TimeSyncSendTime;
          
            if(setting == null)
                setting = Global.programbiz.SelectClientOBSetting();
            //if (worksetting == null)
            //    worksetting = Global.workbiz.SelectWorkOption(0);

            if (deviceTimer == null)
            {
                deviceTimer = new System.Timers.Timer();
                deviceTimer.Interval = 60000;//10000;
                deviceTimer.Elapsed += deviceTimer_Elapsed;
                deviceTimer.Start();
            }
            int minute = 1;
            if (deviceClearTimeSettingTimer == null)
            {
                minute = 1;
                deviceClearTimeSettingTimer = new ThreadTimerHelper();
                deviceClearTimeSettingTimer.TimerEvent += deviceClearTimeSettingTimer_TimerEvent;
                if (istesting)
                {
                    deviceClearTimeSettingTimer.Start(1000, minute * 1000); //테스트용 20250124
                }
                else
                {
                    deviceClearTimeSettingTimer.Start(1000 * 60 * 2, minute * 1000 * 60);
                }


            }
            if (SetClearUserSettingBatchTimer == null)
            {
                minute = 1;
                SetClearUserSettingBatchTimer = new ThreadTimerHelper();
                SetClearUserSettingBatchTimer.TimerEvent += SetClearUserSettingBatchTimer_TimerEvent;
                if (istesting)
                {
                    SetClearUserSettingBatchTimer.Start(1000, 3 * minute * 1000); //테스트용 20250124
                }
                else
                {
                    SetClearUserSettingBatchTimer.Start(1000 * 60 * 3, minute * 1000 * 60);
                }


            }
            //SetClearUserSettingBatchTimer_TimerEvent 이때 장치로 전송되지 않은게 있으면 아래 타이머에 의해서 전송되도록 함
            if (SetClearUserSettingTimer == null)
            {
                minute = 1;
                SetClearUserSettingTimer = new ThreadTimerHelper();
                SetClearUserSettingTimer.TimerEvent += SetClearUserSettingTimer_TimerEvent;
                if (istesting)
                {
                    SetClearUserSettingTimer.Start(1000, 10 * minute * 1000); //테스트용 20250124
                }
                else
                {
                    SetClearUserSettingTimer.Start(10000, minute * 1000 * 60);
                }


            }
            if (SetClearMasterUserSettingBatchTimer == null)
            {
                minute = 1;
                SetClearMasterUserSettingBatchTimer = new ThreadTimerHelper();
                SetClearMasterUserSettingBatchTimer.TimerEvent += SetClearMasterUserSettingBatchTimer_TimerEvent;
                if (istesting)
                {
                    SetClearMasterUserSettingBatchTimer.Start(10000, 6 * minute * 1000); //테스트용 20250124
                }
                else
                {
                    SetClearMasterUserSettingBatchTimer.Start(10000, 5 * minute * 1000 * 60);
                }


            }
            //if (UserKBTimer == null)
            //{
            //    minute = 1;
            //    UserKBTimer = new ThreadTimerHelper();
            //    UserKBTimer.TimerEvent += UserKBTimer_TimerEvent;
            //    UserKBTimer.Start(15000, minute * 1000 * 60);
            //}
            //사용자 동기화 몇시에 연동할지..
            //StringBuilder strIniRead = new StringBuilder(Int16.MaxValue);
            //CommonUtill.GetPrivateProfileString("UserSync", "Hour", "01:00", strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            //mUserSyncHour = strIniRead.ToString();
                 
            //if(LinkDBUserTimer == null)
            //{
            //    DataTable mdtlinkDB = Global.linkDBbiz.SelectLinkDB();
            //    string strquery = "gubun = '" + (int)LINKCOLUMN_GUBUN.USER_db + "'";                
            //    DataRow[] adr = mdtlinkDB.Select(strquery);
            //    if (adr.Length != 0)
            //    {
            //        bLinkDBUser = (adr[0]["linkUse"] != DBNull.Value && (bool)adr[0]["linkUse"] == true ? true : false);//0 근태, 1 식수 , 2 사용자
            //        if (!bLinkDBUser)
            //        {
            //            DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
            //            log.menu = EClientLogMenu.DB서버연동.ToString();
            //            log.mode = "사용자";
            //            log.note = "외부DB 사용자 동기화 : 사용안함";
            //            Global.programbiz.InsertClientLog(log);
            //        }
            //        else
            //        {
            //            minute = adr[0]["syncTime"] == DBNull.Value ? 0 : Convert.ToInt32(adr[0]["syncTime"].ToString());
            //            if (minute > 0)
            //            {
            //                LinkDBUserTimer = new ThreadTimerHelper();
            //                LinkDBUserTimer.TimerEvent += LinkDBUserTimer_TimerEvent;
            //                LinkDBUserTimer.Start(2000, minute * 1000 * 60);
            //            }
            //        }
            //    }
            //    strquery = "gubun = '" + (int)LINKCOLUMN_GUBUN.WORK_db + "'";                
            //    adr = mdtlinkDB.Select(strquery);
            //    if (adr.Length != 0)
            //    {
            //        Global.bLinkDBWork = (adr[0]["linkUse"] != DBNull.Value && (bool)adr[0]["linkUse"] == true ? true : false);//0 근태, 1 식수 , 2 사용자
            //        if (!Global.bLinkDBWork)
            //        {
            //            DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
            //            log.menu = EClientLogMenu.DB서버연동.ToString();
            //            log.mode = "근태";
            //            log.note = "외부DB 근태 동기화 : 사용안함";
            //            Global.programbiz.InsertClientLog(log);
            //        }
            //        else
            //        {
            //            workErpType = adr[0]["ErpETCType"] == DBNull.Value ? 0 : Convert.ToInt32(adr[0]["ErpETCType"].ToString());//0:기타 1:ECount 2:Bizmeka
            //            DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
            //            log.menu = EClientLogMenu.DB서버연동.ToString();
            //            log.mode = "근태";
            //            log.note = "외부DB 근태 동기화 : "+(workErpType==0?"기타erp":(workErpType==1?"ECount":"Bizmeka"));
            //            Global.programbiz.InsertClientLog(log);
            //        }
            //    }
            //}

#if DEBUG
            if (LogWriteTimer == null)
            {
                this.cpuCounter = new System.Diagnostics.PerformanceCounter();
                this.ramCounter = new System.Diagnostics.PerformanceCounter();

                ((System.ComponentModel.ISupportInitialize)(this.cpuCounter)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.ramCounter)).BeginInit();
                // 
                // cpuCounter
                // 
                this.cpuCounter.CategoryName = "Process";
                this.cpuCounter.CounterName = "% Processor Time";
                this.cpuCounter.InstanceName = "Server";
                // 
                // ramCounter
                // 
                this.ramCounter.CategoryName = "Process";
                this.ramCounter.CounterName = "Working Set";
                this.ramCounter.InstanceName = "Server";
                ((System.ComponentModel.ISupportInitialize)(this.cpuCounter)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.ramCounter)).EndInit();


                LogWriteTimer = new ThreadTimerHelper();
                LogWriteTimer.TimerEvent += LogWriteTimer_TimerEvent;
                LogWriteTimer.Start(1000 * 60, 1000 * 60);
            }
#endif

            if (this.Config.Mode == SocketMode.Tcp)
            {
                
                
                //deviceTimer = new ThreadTimerHelper();
                //deviceTimer.TimerEvent += deviceTimer_TimerEvent;
                //deviceTimer.Start(0, 3000);
                
                Console.WriteLine("Run catch connect device timer....");

                //if (!SyncSetting())
                //    Console.WriteLine("!!! [failed] sync option !!!");

                //if (!WorkSetting())
                //    Console.WriteLine("!!! [failed] work option !!!");
            }


            base.OnStarted();

        }
        private static bool bdeviceClearTimeSettingTimer = false;
        private static bool bBootFirstDeviceClearTimeSettingTimer = false;
        private void deviceClearTimeSettingTimer_TimerEvent(Timer arg1, object arg2)
        {
            
            if (!istesting) {
                if (this.Name != "BellaTCP")
                    return;

                if (bdeviceClearTimeSettingTimer)
                    return;
                if (!bBootFirstDeviceClearTimeSettingTimer)
                {
                    bBootFirstDeviceClearTimeSettingTimer = true;
                }
                else
                {

                    string HHmm = DateTime.Now.ToString("HHmm");
                    if (!(HHmm == "0700" || HHmm == "0800"))
                        return;
                }

            }
            


            //하루에 한번만
            //if (DateTime.Now.Hour != 1)
            //    return;
            bdeviceClearTimeSettingTimer = true;

            DataTable dt = Global.linkDBbiz.SelectGroupClearTime();
            if (dt == null || dt.Rows.Count == 0)
                return;

            foreach (DataRow row in dt.Rows)
            {
                if (row["deviceID"] == DBNull.Value)
                    continue;
                int deviceid = (int)row["deviceID"];
                EModel htype = (EModel)row["deviceModel"];
                int start = Convert.ToInt32(row["clearTimeStart"].ToString().Replace(":",""));
                int end = Convert.ToInt32(row["clearTimeEnd"].ToString().Replace(":", ""));
                byte[] temp = DigetSDK.SetConfigKBReq(deviceid, htype, false, 0, start, end);
                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceid && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                    Global.SendPort).ToList();
                foreach (var item in deviceSessionList)
                {
                    if(item.TrySend(temp, 0, temp.Length))
                        Global.programbiz.ServerLogInsert(deviceid, "", "deviceClearTimeSettingTimer " + start.ToString() + "~" + end.ToString());
                }
               
            }
            bdeviceClearTimeSettingTimer = false;
        }
        private void SetClearMasterUserSettingBatchTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;

            //1. 조회 SP를 통해서 BRN_MASTER_EXCEPT 테이블에서 지점장 정보 수신
            DataTable dtdiff = Global.linkDBbiz.SelectBranchMasterInfoDIFF();
            if ((dtdiff == null || dtdiff.Rows.Count == 0) && !isskipmasterdifferencecheck)
                return;
            DataTable dt = Global.linkDBbiz.SelectBranchMasterInfo();
            if (dt == null || dt.Rows.Count == 0)
                return;
          
            isskipmasterdifferencecheck = false;
            Dictionary<int, List<string>> device_master_list = new Dictionary<int, List<string>>();

            //2. 장비별 취합한뒤 장비별 마스터유저 정보 전송
            foreach (DataRow item in dtdiff.Rows)
            {
                int deviceid = int.Parse(item["deviceid"].ToString());

                if (!device_master_list.Any(x => x.Key == deviceid) )
                {
                    List<string> empidlist = new List<string>();
                    device_master_list.Add(deviceid, empidlist);
                }
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row["deviceid"] == DBNull.Value)
                    continue;
                int deviceid = int.Parse(row["deviceid"].ToString());
                string empid = row["EMPID"].ToString();

                if (device_master_list.Any(x => x.Key == deviceid))
                {
                    device_master_list[deviceid].Add(empid);
                }
              


            }
     
            List<DIGET_USERINFO> reguseritemlist = new List<DIGET_USERINFO>();
            //마스터 제외유저 전송 --- 유저스케줄 = 장비스케줄 따름

            foreach (var row in device_master_list)
            {
                int deviceid = row.Key;


                byte[] temp = DigetSDK.SetBRNMasterKBReq(deviceid, EModel.IF2000, false, 0, row.Value);
                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceid && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
              Global.SendPort).ToList();
                foreach (var item in deviceSessionList)
                {
                    if (item.TrySend(temp, 0, temp.Length))
                        Global.programbiz.ServerLogInsert(deviceid, "", "SetBRNMasterKBReq sent " + "BRNCD = " + deviceid);
                }
                if (deviceSessionList.Count == 0)
                {
                    CommonUtill.LogFile("SetClearMasterUser", "Batch deviceID = " + deviceid.ToString() + " - send fail. Unable to find device session");
                }


                

                
            }


        }
        private static bool bSetClearUserSettingBatchTimer = false;
        private static bool bBootFirstSetClearUserSettingBatchTimer = false;

        private void SetClearUserSettingBatchTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (istesting)
            {

            }
            else
            {
                if (this.Name != "BellaTCP")
                    return;

                //230125 by lim. 변경된 데이터가 들어올수 있어서 1시간에 한번씩 무조건 내리는걸로 변경하여 아래는 주석처리함
                //if (bSetClearUserSettingBatchTimer)
                //{
                //    CommonUtill.LogFile("SetClearUserKB", "Batch bSetClearUserSettingBatchTimer = true return");
                //    return;
                //}
                if (!bBootFirstSetClearUserSettingBatchTimer)      //부팅시에 무조건 아래 전송함 (들어온 데이터가   없으면 안함)     
                {
                    bBootFirstSetClearUserSettingBatchTimer = true;
                }
                else
                {
                    //02:35 15:35 16:35 - 18:00 10분 or 15분
                    //230125 by lim. 1500~0200 -> 0900~0800까지로 수정
                    string HHmm = DateTime.Now.ToString("HHmm");
                    //if (!(HHmm == "0235" || HHmm == "1535" || HHmm == "1635" || HHmm == "1650" || HHmm == "1705" || HHmm == "1720" || HHmm == "1735" || HHmm == "1750" || HHmm == "1758"))
                    //    return;
                    if (!(HHmm == "0900" || HHmm == "1000" || HHmm == "1100" || HHmm == "1200" || HHmm == "1300" || HHmm == "1400" ||
                        HHmm == "1500" || HHmm == "1600" || HHmm == "1700" || HHmm == "1800" || HHmm == "1900" || HHmm == "2000"
                        || HHmm == "2100" || HHmm == "2200" || HHmm == "2300" || HHmm == "0000" || HHmm == "0100" || HHmm == "0200" ||
                        HHmm == "0300" || HHmm == "0400" || HHmm == "0500" || HHmm == "0600" || HHmm == "0700" || HHmm == "0800"))
                        return;
                }
            }
          
            //무조건 temp(경영)에 있는 데이터 가져와서 내려줌
            bSetClearUserSettingBatchTimer = true;
            string brncd = "";
            Dictionary<string, string> SetClearUsers = new Dictionary<string, string>();
            //경비잠금해제가능직원
            //device 가 해제상태이면 경계가능직원 내리고 경계면 해제가능직원 내림
            DataTable dtUser = Global.linkDBbiz.SelectSetClearUserTimerKB();
            Global.linkDBbiz.DeleteTempGurStupRevocKB();
            int deviceID = 0;
            EModel model = EModel.IF1000;
            int GuardType = 0;
            List<string> lstUserNumber = new List<string>();
            try
            {
                CommonUtill.LogFile("SetClearUserKB", "Batch " + dtUser.Rows.Count.ToString() + "건");
            }
            catch (Exception)
            {

            }
        
            if (dtUser.Rows.Count > 0)
            {
                deviceID = (int)dtUser.Rows[0]["deviceID"];
                model = (EModel)dtUser.Rows[0]["deviceModel"];
                GuardType = Convert.ToInt32(dtUser.Rows[0]["guardType"].ToString());
                brncd = deviceID.ToString().PadLeft(8, '0').Substring(0, 4);
            }
            foreach (DataRow row in dtUser.Rows)
            {
                if (!SetClearUsers.ContainsKey(row["userNumber"].ToString()))
                {
                    SetClearUsers.Add(row["userNumber"].ToString(), row["guardType"].ToString());//1 경계 2해제
                }
                Global.programbiz.ServerLogInsert(deviceID, row["userNumber"].ToString(), row["guardType"].ToString() + "/세팅(해제)권한 전송(batch)");

                if (deviceID != (int)row["deviceID"])
                {
                    string msg = "deviceID="+deviceID.ToString()+ " lstUserNumber = ";
                    foreach (string usernum in lstUserNumber)
                    {
                        msg += usernum+"/";
                    }
                    CommonUtill.LogFile("SetClearUserKB", msg );
                    byte[] temp = DigetSDK.SetDisableAuthorityKBReq(deviceID, model, false, 0, GuardType, lstUserNumber);
                    List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                        Global.SendPort).ToList();
                    CommonUtill.LogFile("SetClearUserKB", "Batch deviceID = "+deviceID.ToString()+ "/ deviceSessionList count = " + deviceSessionList.Count.ToString());
                    foreach (var item in deviceSessionList)
                    {
                        bool result = item.TrySend(temp, 0, temp.Length);
                        if (!result)
                        {
                            CommonUtill.LogFile("SetClearUserKB", "Batch deviceID = " + deviceID.ToString() + " - send fail");
                        }
                    }
                    if (brncd != row["deviceID"].ToString().PadLeft(8, '0').Substring(0, 4))
                    {
                        //경영에서 올린건 안올려도 되고, 클라이언트로 들어온건 이미 보냈으므로 안보내도 됨
                        //Global.linkDBbiz.SendSetClearUserKB(brncd, SetClearUsers, "1", "N", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        SetClearUsers.Clear();
                        brncd = row["deviceID"].ToString().PadLeft(8, '0').Substring(0, 4);
                    }
                    lstUserNumber.Clear();
                    deviceID = (int)row["deviceID"];
                    model = (EModel)row["deviceModel"];
                    GuardType = Convert.ToInt32(row["guardType"].ToString());
                }
                lstUserNumber.Add(row["userNumber"].ToString());
            }
            if (lstUserNumber.Count > 0)
            {
                
                string msg = "마지막 deviceID=" + deviceID.ToString() + " lstUserNumber = ";
                foreach (string usernum in lstUserNumber)
                {
                    msg += usernum + "/";
                }
                CommonUtill.LogFile("SetClearUserKB", msg);
                byte[] temp = DigetSDK.SetDisableAuthorityKBReq(deviceID, model, false, 0, GuardType, lstUserNumber);
                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                    Global.SendPort).ToList();
                CommonUtill.LogFile("SetClearUserKB", "Batch deviceID = " + deviceID.ToString() + "/ deviceSessionList count = " + deviceSessionList.Count.ToString());
                foreach (var item in deviceSessionList)
                {
                    bool result = item.TrySend(temp, 0, temp.Length);
                    if (!result)
                    {
                        CommonUtill.LogFile("SetClearUserKB", "Batch deviceID = " + deviceID.ToString() + " - send fail");
                    }
                }
                
                //Global.linkDBbiz.SendSetClearUserKB(brncd, SetClearUsers, "1", "N", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                SetClearUsers.Clear();
                brncd = deviceID.ToString().PadLeft(8, '0').Substring(0, 4);
                isskipmasterdifferencecheck = true;
            }
            bSetClearUserSettingBatchTimer = false;
          
        }
        private static bool bSetClearUserSettingTimer = false;
        private void SetClearUserSettingTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (istesting)
            {
                //try

                //{ 
                //    int  devid = 1;
                //    byte[] temp = DigetSDK.SetDisableAuthorityKBReq(devid, EModel.IF2000, false, 0, 1, new List<string> { "1234567","1111111"});
                //    List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == devid && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                //        Global.SendPort).ToList();
                //    if (deviceSessionList.Count == 0)
                //    {
                //        Global.programbiz.ServerLogInsert(devid, "", "세팅(해제)권한 전송 실패-session없음");
                //    }
                //    else
                //    {
                //        bool trysend = false;
                //        foreach (var item in deviceSessionList)
                //        {
                //            trysend = item.TrySend(temp, 0, temp.Length);
                //        }
                //        if (!trysend)
                //            Global.programbiz.ServerLogInsert(devid, "", "세팅(해제)권한 전송 실패-send실패");
                //    }
             
                //}
                //catch (Exception)
                //{

                //}
              
            }
            else
            {
                if (this.Name != "BellaTCP")
                    return;

                if (bSetClearUserSettingTimer)
                    return;

                //00:30 ~ 05:30 1시간 간격
                //230125 by lim. 10,11시 부점세트권한 변경한다고 하여 1030,1130 추가함

                string HHmm = DateTime.Now.ToString("HHmm");
                if (!(HHmm == "0030" || HHmm == "0130" || HHmm == "0230" || HHmm == "0330" || HHmm == "0430" || HHmm == "0530"
                    || HHmm == "1030" || HHmm == "1130"))
                    return;
            }
        
            
            //배치 실패시 devicesendYN=N인거 다시 내림
            bSetClearUserSettingTimer = true;
            string brncd = "";
            Dictionary<string, string> SetClearUsers = new Dictionary<string, string>();
            //경비잠금해제가능직원
            //device 가 해제상태이면 경계가능직원 내리고 경계면 해제가능직원 내림
            DataTable dtUser = Global.linkDBbiz.SelectSetClearUserDeviceKB(-1);
            int deviceID = 0;
            EModel model = EModel.IF1000;
            int GuardType = 0;
            List<string> lstUserNumber = new List<string>();
            if (dtUser.Rows.Count > 0)
            {
                deviceID = (int)dtUser.Rows[0]["deviceID"];
                model = (EModel)dtUser.Rows[0]["deviceModel"];
                GuardType = Convert.ToInt32(dtUser.Rows[0]["guardType"].ToString());
                brncd = deviceID.ToString().PadLeft(8, '0').Substring(0, 4);
            }
            foreach (DataRow row in dtUser.Rows)
            {
                if (!SetClearUsers.ContainsKey(row["userNumber"].ToString()))
                {
                    SetClearUsers.Add(row["userNumber"].ToString(), row["guardType"].ToString());//1 경계 2해제
                }
                Global.programbiz.ServerLogInsert(deviceID, row["userNumber"].ToString(), row["guardType"].ToString() + "/세팅(해제)권한 전송");
                if (deviceID != (int)row["deviceID"])
                {
                    byte[] temp = DigetSDK.SetDisableAuthorityKBReq(deviceID, model, false, 0, GuardType, lstUserNumber);
                    List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                        Global.SendPort).ToList();
                    if (deviceSessionList.Count == 0)
                    {
                        Global.programbiz.ServerLogInsert(deviceID, "", "세팅(해제)권한 전송 실패-session없음");
                    }
                    else
                    {
                        bool trysend = false;
                        foreach (var item in deviceSessionList)
                        {
                            trysend = item.TrySend(temp, 0, temp.Length);
                        }
                        if(!trysend)
                            Global.programbiz.ServerLogInsert(deviceID, "", "세팅(해제)권한 전송 실패-send실패");
                    }
                    if (brncd != row["deviceID"].ToString().PadLeft(8, '0').Substring(0, 4))
                    {
                        //경영에서 올린건 안올려도 되고, 클라이언트로 들어온건 이미 보냈으므로 안보내도 됨
                        //Global.linkDBbiz.SendSetClearUserKB(brncd, SetClearUsers, "1", "N", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        SetClearUsers.Clear();
                        brncd = row["deviceID"].ToString().PadLeft(8, '0').Substring(0, 4);
                    }
                    lstUserNumber.Clear();
                    deviceID = (int)row["deviceID"];
                    model = (EModel)row["deviceModel"];
                    GuardType = Convert.ToInt32(row["guardType"].ToString());
                }
                lstUserNumber.Add(row["userNumber"].ToString());
            }
            if (lstUserNumber.Count > 0)
            {
              
                byte[] temp = DigetSDK.SetDisableAuthorityKBReq(deviceID, model, false, 0, GuardType, lstUserNumber);
                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.SocketSession.LocalEndPoint.Port ==
                    Global.SendPort).ToList();
                if (deviceSessionList.Count == 0)
                {
                    Global.programbiz.ServerLogInsert(deviceID, "", "세팅(해제)권한 전송 실패-session없음");
                }
                else
                {
                    bool trysend = false;
                    foreach (var item in deviceSessionList)
                    {
                        trysend=item.TrySend(temp, 0, temp.Length);
                    }
                    if (!trysend)
                        Global.programbiz.ServerLogInsert(deviceID, "", "세팅(해제)권한 전송 실패-send실패");
                }
                //Global.linkDBbiz.SendSetClearUserKB(brncd, SetClearUsers, "1", "N", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                SetClearUsers.Clear();
                brncd = deviceID.ToString().PadLeft(8, '0').Substring(0, 4);
                isskipmasterdifferencecheck = true;
            }
            bSetClearUserSettingTimer = false;
        }
        private static bool bUserKBTimer = false;
        private void UserKBTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;

            if (bUserKBTimer)
                return;
            //tb_user_kb  devicesendYN=N인거 다시 내림
            bUserKBTimer = true;
            //DataTable dt = Global.linkDBbiz.SelectUserTimerKB();
            bUserKBTimer = false;
        }
        /// <summary>
        /// 장치&사용자간 동기화 타이머
        /// </summary>
        /// <returns></returns>
        internal bool SyncSetting()
        {
            bool bRet = false;

            //DataTable dt = Global.syncbiz.SelectSyncOption();
            //SyncDirection = (DBSyncDirection)dt.Rows[0]["syncDirection"];
            //SyncType = (DBSyncTime)dt.Rows[0]["autoSyncType"];
            //SyncHour = Convert.ToInt32(dt.Rows[0]["autoSync"].ToString().Substring(0, 2));
            //SyncMinute = Convert.ToInt32(dt.Rows[0]["autoSync"].ToString().Substring(2, 2));

            if (syncTimer != null)
                syncTimer.Stop();
            
            switch (setting.autoSyncType)
            {
                case DBSyncTime.None:
                    {
                        bRet = true;
                    }
                    break;
                case DBSyncTime.Immediately:
                    {
                        //즉시동기화는 즉시가 실패했을 경우에 실패재시도 동기화 타이머를 돌린다.
                        TimeSpan dueTime = new TimeSpan(0, 1, 0);
                        TimeSpan IntervalTime = new TimeSpan(setting.SyncHour, setting.SyncMinute, 0);
                        //TimeSpan IntervalTime = new TimeSpan(setting.SyncHour, 0, 10);

                        syncTimer = new ThreadTimerHelper();
                        syncTimer.TimerEvent += Immediately_TimerEvent;
                        syncTimer.Start(dueTime, IntervalTime);
                        bRet = true;
                        Console.WriteLine("Run immediately sync timer....");
                    }
                    break;
                case DBSyncTime.Appointed:
                    {
                        syncTimer = new ThreadTimerHelper();
                        syncTimer.TimerEvent += Appointed_TimerEvent;
                        syncTimer.Start(0, 1000);
                        bRet = true;
                        Console.WriteLine("Run appointed sync timer....");
                    }
                    break;
            }

            return bRet;
        }

        /// <summary>
        /// 근태처리 타이머
        /// </summary>
        /// <returns></returns>
        internal bool WorkSetting()
        {
            bool bRet = false;

            //AutoWorkType = option.autoProcessType;
            //AutoWorkTime = option.autoProcess;

            if (workTimer != null)
                workTimer.Stop();

            switch (worksetting.autoProcessType)
            {
                case 1:     //매일 특정시간에
                    {
                        TimeSpan curTime = DateTime.Now.TimeOfDay;
                        TimeSpan startTime = new TimeSpan(worksetting.autoProcess, 0, 0);
                        TimeSpan dueTime = new TimeSpan(0,0,0);

                        if (curTime > startTime)
                            dueTime = new TimeSpan(24, 0, 0) - (curTime - startTime);
                        else
                            dueTime = startTime - curTime;

                        TimeSpan IntervalTime = new TimeSpan(24, 0, 0);

                        workTimer = new ThreadTimerHelper();
                        workTimer.TimerEvent += workTimer_TimerEvent;
                        workTimer.Start(dueTime, IntervalTime);
                        bRet = true;
                    }
                    break;
                case 2:     //매시 매분에
                    {
                        TimeSpan curTime = DateTime.Now.TimeOfDay;
                        TimeSpan startTime = new TimeSpan(DateTime.Now.Hour, worksetting.autoProcess, 0);
                        TimeSpan dueTime = new TimeSpan(0, 0, 0);

                        if (curTime > startTime)
                        {
                            dueTime = new TimeSpan(1, 0, 0) - (curTime - startTime);
                        }
                        else
                        {
                            dueTime = startTime - curTime;
                        }

                        TimeSpan IntervalTime = new TimeSpan(0, 60, 0);

                        workTimer = new ThreadTimerHelper();
                        workTimer.TimerEvent += workTimer_TimerEvent;
                        workTimer.Start(dueTime, IntervalTime);
                        bRet = true;

                    }
                    break;
                case 3:     //몇시간마다
                    {
                        workTimer = new ThreadTimerHelper();
                        workTimer.TimerEvent += workTimer_TimerEvent;
                        workTimer.Start(0, worksetting.autoProcess * 60 * 60);
                        bRet = true;
                    }
                    break;
                case 4:     //실시간
                    {
                        bRet = true;
                    }
                    break;
            }

            return bRet;
        }
        public void WeekSendEmail(DataTable weeksend)
        {
            try
            {
                DataTable dtToemail = Global.workbiz.SelectDTToemail();
                string msg = "";
                if (dtToemail.Rows.Count == 0)
                {
                    msg = "보내는사람 이메일 count=0";
                    CommonUtill.LogFile("WeekEmail", msg);
                    return;
                }

                if (weeksend.Rows.Count == 0)
                {
                    msg = " 근무시간 초과 근무자가 없습니다.";
                    CommonUtill.LogFile("WeekEmail"
                                , msg);
                    return;
                }

                DIGET_WORKOPTION workoption = Global.workbiz.SelectWorkOption(0);
                ST_SMTP smtp = new ST_SMTP();
                smtp.from_email = workoption.fromemail;
                smtp.from_pwd = workoption.frompw;
                smtp.smtp_host = workoption.smtphost;
                try
                {
                    smtp.smtp_port = Convert.ToInt32(workoption.smtpport);
                }
                catch { }
                if (String.IsNullOrEmpty(smtp.from_email)
                    || String.IsNullOrEmpty(smtp.from_pwd)
                    || String.IsNullOrEmpty(smtp.smtp_host)
                    || String.IsNullOrEmpty(workoption.smtpport)
                )
                {
                    msg = " SMTP 설정이 되어있지 않습니다.";
                    CommonUtill.LogFile("WeekEmail", msg);
                    return;
                }
                List<string> headers = new List<string>();
                headers.Add("사용자ID");
                headers.Add("사원번호");
                headers.Add("사용자명");
                headers.Add("부서명");
                headers.Add("직급");
                headers.Add("근무일");
                headers.Add("주간합계");
                headers.Add("잔여시간");

                // 보내는 메일 서버(SMTP)
                SmtpClient smtpServer = new SmtpClient(smtp.smtp_host, smtp.smtp_port);
                smtpServer.EnableSsl = true;
                smtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpServer.UseDefaultCredentials = false;
                smtpServer.Credentials = new System.Net.NetworkCredential(smtp.from_email, smtp.from_pwd);

                foreach (DataRow row in dtToemail.Rows)
                {
                    MailMessage mail = new MailMessage();

                    mail.From = new MailAddress(smtp.from_email);
                    mail.To.Add(new MailAddress(row["toemail"].ToString()));

                    mail.Subject = "주간 근태 알림";
                    mail.IsBodyHtml = true;
                    mail.Body = CommonUtill.CreateHTMLTableFromDatatable(weeksend, headers.ToArray());
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    mail.BodyEncoding = System.Text.Encoding.UTF8;

                    try
                    {
                        smtpServer.Send(mail);
                        CommonUtill.LogFile("WeekEmail", row["toemail"].ToString() + " Email 전송 완료 ");
                    }
                    catch (Exception ex)
                    {
                        msg = row["toemail"].ToString() + " Email 전송 실패 " + ex.Message;
                        CommonUtill.LogFile("WeekEmail", msg);
                        
                    }
                    finally
                    {
                        mail.Dispose();

                    }
                }
                
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("WeekEmail", " Exception : " + ex.Message);
            }
        }
        private void workTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            Global.workbiz.ServerWorkProcess(DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), "0");
            //이번주 근태 시간 초과자 알림 메일
            DIGET_WORKOPTION Opt = Global.workbiz.SelectWorkOption(0);
            if (Opt.UseMailWeek)
            {
                DateTime[] dtstartend = CommonUtill.SetWeek(DateTime.Now);
                DataTable dtWeek = Global.workbiz.SelectWorkWeek(dtstartend[0], dtstartend[1]);
                if (dtWeek.Rows.Count > 0)
                    WeekSendEmail(dtWeek);
                else
                    CommonUtill.LogFile("WeekEmail", "이번주 근태 시간 초과자가 없습니다.");
            }
            if (!Global.bLinkDBWork)
            {
                CommonUtill.LogFile("LinkDB", "근태 erp연동 사용안함");
                return;
            }
            if(workErpType==1)
                Global.linkDBbiz.dataSendEcountERP(DateTime.Now.AddDays(-2), DateTime.Now, "", 1);
            else if (workErpType == 2)
            {
                DataTable dt = Global.linkDBbiz.GetLinkDBBizmeka();
                if (dt.Rows.Count == 0)
                {
                    DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                    log.menu = "비즈메카";
                    log.mode = "비즈메카 ERP 설정";
                    log.userID = "Server";
                    log.note = "DB에 설정값 없음";
                    Global.programbiz.InsertClientLog(log);
                    return;
                }

                DataTable dtecount = Global.linkDBbiz.SelecteCountSendData(DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd")
                    , DateTime.Now.ToString("yyyy-MM-dd"), "", 1);////1: chktype을 true로 보내줌
                dtecount.AcceptChanges();

                Global.linkDBbiz.dataSendBizmekaERP(dtecount, "Server");
            }
            else
            {
                if (!Global.bLinkDBWork)
                {
                    CommonUtill.LogFile("SaveERP", "사용안함");
                    return;
                }
                
            }
        }
        private void SyncStatusNotify(int deviceID, ESyncStatus status, int successCount, int failCount)
        {
            //등록상태 전달
            List<byte> tempbody = new List<byte>();
            tempbody.AddRange(Utill.ConvertIntTo4ByteArray(deviceID));
            tempbody.Add((byte)status);
            tempbody.AddRange(Utill.ConvertIntTo4ByteArray(successCount));
            tempbody.AddRange(Utill.ConvertIntTo4ByteArray(failCount));

            byte[] ctemp = PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SC_SYNCSTATUSINFO, setting.tcpEncryptUse, 0, tempbody.ToArray());
            foreach (var item in GetAllSessions().Where(r => r.IsDevice == false && r.Model == 0))
            {
                item.TrySend(ctemp, 0, ctemp.Length);
            }
        }
        private void AllLickDBSyncData()
        {
            if (this.Name != "BellaTCP")
                return;
            //setting.syncDirection == DBSyncDirection.Twoway일때만 실행함

            byte[] temp = null;
            
            // 붙어있는 모든 장치들
            List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.SocketSession.LocalEndPoint.Port == 
                Global.SendPort).ToList();

            foreach (SHSession session in deviceSessionList)
            {
                //SHSessionMacPair dss = DeviceSessionPair.Value;
                DataTable dtUser = Global.userbiz.SelectUserInDeviceByDeviceID(session.DeviceID);
                DataTable dtVisitor = Global.visitbiz.SelectVisitInDeviceByDeviceID(session.DeviceID);
                dtUser.Merge(dtVisitor);

                DIGET_DEVICE diget_device = Global.devicebiz.SelectDeviceByID(session.DeviceID);//주장치 사용자전송 체크용                
                
                SyncStatusNotify(session.DeviceID, ESyncStatus.LinkDBStart, 0, dtUser.Rows.Count);

                if (setting.syncDirection == DBSyncDirection.Twoway)
                {
                    #region //전체삭제
                    //170111 lms 추가
                    if ((EModel)session.Model == EModel.SHF2000
                        || (EModel)session.Model == EModel.SHF2000N
                        || (EModel)session.Model == EModel.SHF3000)
                    {
                        //SHF는 삭제 안함. 모두 전송하면 삭제되니까
                    }
                    else
                    {
                        temp = DigetSDK.DelAllUser(session.DeviceID, (EModel)session.Model, setting.tcpEncryptUse, 0, EInitUser.ALL);
                        session.Send(temp, 0, temp.Length);
                        //170112 ksw 양방향시에 싱크 디비에 값 남길 필요 없음
                        //if (!session.TrySend(temp, 0, temp.Length))
                        //{
                        //    DIGET_TIMESYNC timesync = new DIGET_TIMESYNC();
                        //    timesync.timeSyncID = 0;
                        //    timesync.timeSyncdate = DateTime.Now;
                        //    timesync.deviceID = session.DeviceID;
                        //    timesync.userID = "";
                        //    timesync.userType = EUserType.ALL; //사용자id로 사용자 구분하기 db 프로시저 필요함
                        //    timesync.timeSyncType = setting.autoSyncType;
                        //    timesync.actionType = SyncAction.delete;
                        //    timesync.tryTime = DateTime.Now;
                        //    timesync.packetData = temp;

                        //    Global.syncbiz.InsertTimeSync(timesync);
                        //}


                    }
                    #endregion
                }

                int SuccessCount = 0;
                int totalcount = dtUser.Rows.Count;
                int currentcount = 0;
                foreach (DataRow row in dtUser.Rows)
                {
                    currentcount += 1;
                    string userid = (string)row["userID"];
                    //UserType usertype = String.IsNullOrEmpty(row["userType"].ToString()) ? UserType.USER : (UserType)row["userType"];
                    //DataTable facedt = Global.userbiz.SelectUserFace(userid, usertype);
                    //DIGET_USERINFO stinfo = Utill.ConvertDTToNet_USER(row, facedt);

                    //170111 lms 추가
                    if ((EModel)session.Model == EModel.SHF2000
                        || (EModel)session.Model == EModel.SHF2000N
                        || (EModel)session.Model == EModel.SHF3000)
                    {
                        temp = DigetSDK.RegUserCS(session.DeviceID, (EModel)session.Model, false, 0, (EUserType)row["userType"], userid, diget_device.cms_user_send);

                        temp = DigetSDK.RegAllUserSD(session.DeviceID, (EModel)session.Model, false, 0, totalcount, currentcount
                            , temp, diget_device.cms_user_send);
                    }
                    else
                    {
                        //170112 lms 방문자포함하도록 수정함
                        //DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(userid, DigetServer.setting.dbEncryptUse);
                        DIGET_USERINFO stinfo = Global.syncbiz.SelectSyncUserID(userid);

                        //사용자정보 포함한 패킷 만들기
                        //temp = DigetSDK.RegUserSD(session.DeviceID, (EModel)session.Model, false, 0, stinfo);

                        if (stinfo.userType == EUserType.VISITOR)
                        {
                            DIGET_VISITOR visitorinfo = Global.visitbiz.SelectVisitByID(userid, session.DeviceID);
                            visitorinfo.isTransfer = diget_device.cms_user_send;

                            //사용자정보 포함한 패킷 만들기
                            temp = DigetSDK.RegUserSD(session.DeviceID, (EModel)session.Model, false, 0, visitorinfo);
                        }
                        else
                        {
                            DIGET_USERINFO userinfo = Global.userbiz.SelectUserListOB(userid, DigetServer.setting.dbEncryptUse, session.DeviceID);
                            userinfo.isTransfer = diget_device.cms_user_send;

                            //사용자정보 포함한 패킷 만들기
                            temp = DigetSDK.RegUserSD(session.DeviceID, (EModel)session.Model, false, 0, userinfo);
                        }
                    }
                    
                    if (session.TrySend(temp, 0, temp.Length))
                    {
                        SuccessCount++;
                    }
                }

                //등록상태 전달
                SyncStatusNotify(session.DeviceID, ESyncStatus.LinkDBEnd, SuccessCount, dtUser.Rows.Count - SuccessCount);
            }
        }
        public class TimeSyncSendData
        {
            public int connectID { get; set; }
            public SHSession session { get; set; }
            public DataRow[] SyncValues { get; set; }
            public CancellationTokenSource cts { get; set; }
            public CancellationToken token { get; set; }
            public ManualResetEvent sendReset { get; set; }
        }
        private void TimeSyncAddSendProc(object obj)
        {
            try
            {
                TimeSyncSendData td = (TimeSyncSendData)obj;

                int SuccessCount = 0;
                //180219 add와 del을 구분해서 처리하도록 수정함.
                int index = 0;
                int count = Define.INCLUDE_COUNT;
                List<byte> sendUserList = new List<byte>();
                int includedCount = 0;
                int currentcount = 0;
                CommonUtill.LogFile("TimeSync", "처리중 : " + td.connectID.ToString() + "/" + td.SyncValues.Length.ToString() + "건");
                DIGET_DEVICE dd = Global.devicebiz.SelectDeviceByID(td.connectID);
                #region 추가
                int synccount = td.SyncValues.Length;
                foreach (DataRow syncvalue in td.SyncValues)
                {
                    byte[] packet = null;
                    if (syncvalue["packetData"] == DBNull.Value)
                    {
                        //삭제됨
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add,DateTime.Now, true);
                        synccount -= 1;
                        continue;
                    }
                    if (syncvalue["userID"].ToString() == "0000000000000000")
                    {
                        synccount -= 1;
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.add, DateTime.Now, true);
                         continue;
                    }
                    if ((SyncAction)syncvalue["actionType"] != SyncAction.add)
                    {
                        synccount -= 1;
                        continue;
                    }


                    string userid = "";
                    #region 추가 reguser packet생성
                    if ((int)syncvalue["userType"] == (int)EUserType.VISITOR)
                    {
                        DIGET_VISITOR stinfo = Global.visitbiz.SelectVisitByID(syncvalue["userID"].ToString(), td.session.DeviceID);
                        stinfo.isTransfer = dd.cms_user_send;
                        userid = stinfo.userID;
                        //사용자정보 포함한 패킷 만들기
                        if (userid == "") //지워진사용자
                        {
                            CommonUtill.LogFile("TimeSync", "지워진 사용자 : " + userid);
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.add, DateTime.Now, true);
                            synccount -= 1;
                            continue;
                        }
                        packet = DigetSDK.RegUserSD((int)syncvalue["deviceID"], dd.deviceModel, false, 0, stinfo
                            , (EModel)syncvalue["deviceModel"] == EModel.OTR600 ? ERegUserOption.FillCard : ERegUserOption.ALL);
                    }
                    else
                    {
                        DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(syncvalue["userID"].ToString(), DigetServer.setting.dbEncryptUse, td.session.DeviceID);
                        stinfo.isTransfer = dd.cms_user_send;
                        userid = stinfo.userID;
                        if (userid == "") //지워진사용자
                        {
                            CommonUtill.LogFile("TimeSync", "지워진 사용자 : " + userid);
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.add, DateTime.Now, true);

                            synccount -= 1;
                            continue;
                        }
                        //사용자정보 포함한 패킷 만들기
                        packet = DigetSDK.RegUserSD((int)syncvalue["deviceID"], dd.deviceModel, false, 0, stinfo
                            , (EModel)syncvalue["deviceModel"] == EModel.OTR600 ? ERegUserOption.FillCard : ERegUserOption.ALL);
                    }
                    #endregion
                    //trytime update
                    //Global.syncbiz.UpdateTimeSync((int)syncvalue["timeSyncID"], DateTime.Now, false);
                    //Console.WriteLine("TimeSync_add>>>"+ syncvalue["deviceID"].ToString() + "/" + userid + " : reguser 패킷생성");
                    //CommonUtill.LogFile("TimeSync", "add " + syncvalue["timeSyncID"].ToString() + " : " + (index + 1).ToString()
                    //    + "/" + SyncValues.Length.ToString()
                    //    + " deviceID : " + connectID.ToString()+"/" + userid + " : reguser 패킷생성");

                    includedCount += 1;
                    sendUserList.AddRange(packet);
                    //Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  index " + index.ToString()
                    //            + "/" + SyncValues.Length.ToString() + " : sendUserList.Add");

                    if ((index + 1) % count == 0 || index + 1 == synccount)
                    {
                        if ((index + 1) % count == 0)
                            currentcount = ((((index + 1) / count) - 1) * count) + 1;
                        else
                            currentcount = (((index + 1) / count) * count) + 1;

                        #region 사용자 타입별 데이터 전송
                        packet = DigetSDK.RegAllUserCS((int)syncvalue["deviceID"]
                                        , (EModel)syncvalue["deviceModel"]
                                        , false, 0
                                        , synccount, currentcount, includedCount, sendUserList.ToArray(), dd.cms_user_send, false);
                        #endregion
                        if (!td.session.TrySend(packet, 0, packet.Length))
                        {
                            Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송실패");
                            CommonUtill.LogFile("TimeSync", syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송실패");
                        }
                        else
                        {
                            Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송성공");
                            CommonUtill.LogFile("TimeSync", syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송성공");
                        }
                        includedCount = 0;
                        sendUserList.Clear();
                        Thread.Sleep(mnSleepTime);//acu는 1000줘야됨
                    }

                    index += 1;
                }
                #endregion
                #region 장치
                foreach (DataRow syncvalue in td.SyncValues)
                {
                    if ((SyncAction)syncvalue["actionType"] == SyncAction.add || (SyncAction)syncvalue["actionType"] == SyncAction.delete)
                    {
                        continue;
                    }
                    count += 1;
                    byte[] packet = null;
                    CommonUtill.LogFile("TimeSync", "device " + syncvalue["timeSyncID"].ToString() + " : " + count.ToString() + "/" + td.SyncValues.Length.ToString()
                        + " deviceID : " + td.connectID.ToString());


                    packet = (byte[])syncvalue["packetData"];

                    Console.WriteLine("TimeSync_device>>>" + syncvalue["deviceID"].ToString() + " : 전송");

                    if (td.session.TrySend(packet, 0, packet.Length))
                    {
                        CommonUtill.LogFile("TimeSync", syncvalue["deviceID"].ToString() + "/" + syncvalue["userID"].ToString() + " : 전송");
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.device ,DateTime.Now, false);
                        SuccessCount++;
                    }
                    else
                    {
                        CommonUtill.LogFile("TimeSync", syncvalue["deviceID"].ToString() + "/" + syncvalue["userID"].ToString() + " : 전송실패");
                        //수정됨
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.device, DateTime.Now, false);

                    }
                    Thread.Sleep(mnSleepTime);
                }
                #endregion
                //등록상태 전달
                SyncStatusNotify(td.connectID, ESyncStatus.SyncDBEnd, SuccessCount, synccount - SuccessCount);
            }
            catch (Exception ex)
            {
            }
        }
        private void TimeSyncAddSendProc_AcuIF(object obj)
        {
            string filename = "TimeSync_AcuIF";
            try
            {
                TimeSyncSendData td = (TimeSyncSendData)obj;

                int SuccessCount = 0;
                //180219 add와 del을 구분해서 처리하도록 수정함.
                int index = 0;
                int count = Define.INCLUDE_COUNT;
                List<byte> sendUserList = new List<byte>();
                int includedCount = 0;
                int currentcount = 0;
                //CommonUtill.LogFile(filename, "처리중 : " + td.connectID.ToString() + "/" + td.SyncValues.Length.ToString() + "건");
                DIGET_DEVICE dd = Global.devicebiz.SelectDeviceByID(td.connectID);
                #region 추가
                int synccount = td.SyncValues.Length;
                foreach (DataRow syncvalue in td.SyncValues)
                {
                    byte[] packet = null;
                    if (syncvalue["packetData"] == DBNull.Value)
                    {
                        //삭제됨
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "",SyncAction.add, DateTime.Now, true);
                        synccount -= 1;
                        continue;
                    }
                    if (syncvalue["userID"].ToString() == "0000000000000000")
                    {
                        synccount -= 1;
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, true);
                        continue;
                    }
                    if ((SyncAction)syncvalue["actionType"] != SyncAction.add)
                    {
                        synccount -= 1;
                        continue;
                    }


                    string userid = "";
                    #region 추가 reguser packet생성
                    if ((int)syncvalue["userType"] == (int)EUserType.VISITOR)
                    {
                        DIGET_VISITOR stinfo = Global.visitbiz.SelectVisitByID(syncvalue["userID"].ToString(), td.session.DeviceID);
                        stinfo.isTransfer = dd.cms_user_send;
                        userid = stinfo.userID;
                        //사용자정보 포함한 패킷 만들기
                        if (userid == "") //지워진사용자
                        {
                            CommonUtill.LogFile(filename, "지워진 사용자 : " + userid);
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, true);
                            synccount -= 1;
                            continue;
                        }
                        int fpcount = 0;
                        if (stinfo.userFpdata1.All(singleByte => singleByte == 0) == false)
                            fpcount++;

                        if (stinfo.userFpdata2.All(singleByte => singleByte == 0) == false)
                            fpcount++;

                        if (fpcount == 0)
                        {
                            synccount -= 1;
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, true);
                            continue;
                        }
                        packet = DigetSDK.RegUserSD((int)syncvalue["deviceID"], dd.deviceModel, false, 0, stinfo
                            , (EModel)syncvalue["deviceModel"] == EModel.OTR600 ? ERegUserOption.FillCard : ERegUserOption.ALL);
                    }
                    else
                    {
                        DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(syncvalue["userID"].ToString(), DigetServer.setting.dbEncryptUse, td.session.DeviceID);
                        stinfo.isTransfer = dd.cms_user_send;
                        userid = stinfo.userID;
                        if (userid == "") //지워진사용자
                        {
                            CommonUtill.LogFile(filename, "지워진 사용자 : " + userid);
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, true);

                            synccount -= 1;
                            continue;
                        }
                        int fpcount = 0;
                        if (stinfo.userFpdata1.All(singleByte => singleByte == 0) == false)
                            fpcount++;

                        if (stinfo.userFpdata2.All(singleByte => singleByte == 0) == false)
                            fpcount++;

                        if (fpcount == 0)
                        {
                            synccount -= 1;
                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, true);
                            continue;
                        }
                        //사용자정보 포함한 패킷 만들기
                        packet = DigetSDK.RegUserSD((int)syncvalue["deviceID"], dd.deviceModel, false, 0, stinfo
                            , (EModel)syncvalue["deviceModel"] == EModel.OTR600 ? ERegUserOption.FillCard : ERegUserOption.ALL);
                    }
                    #endregion
                    //trytime update
                    //Global.syncbiz.UpdateTimeSync((int)syncvalue["timeSyncID"], DateTime.Now, false);
                    //Console.WriteLine("TimeSync_add>>>"+ syncvalue["deviceID"].ToString() + "/" + userid + " : reguser 패킷생성");
                    CommonUtill.LogFile(filename, "add " +  (index + 1).ToString() + "/" + synccount.ToString()
                        + " deviceID : " + td.connectID.ToString() + "/" + userid + " : reguser 패킷생성");

                    includedCount += 1;
                    sendUserList.AddRange(packet);
                    //Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  index " + index.ToString()
                    //            + "/" + SyncValues.Length.ToString() + " : sendUserList.Add");

                    if ((index + 1) % count == 0 || index + 1 == synccount)
                    {
                        if ((index + 1) % count == 0)
                            currentcount = ((((index + 1) / count) - 1) * count) + 1;
                        else
                            currentcount = (((index + 1) / count) * count) + 1;

                        #region 사용자 타입별 데이터 전송
                        packet = DigetSDK.RegAllUserCS((int)syncvalue["deviceID"]
                                        , (EModel)syncvalue["deviceModel"]
                                        , false, 0
                                        , synccount, currentcount, includedCount, sendUserList.ToArray(), dd.cms_user_send, false);
                        #endregion
                        if (!td.session.TrySend(packet, 0, packet.Length))
                        {
                            Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송실패");
                            CommonUtill.LogFile(filename, syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송실패");
                        }
                        else
                        {
                            Console.WriteLine("TimeSync_add>>>" + syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송성공");
                            CommonUtill.LogFile(filename, syncvalue["deviceID"].ToString() + "/  current " + currentcount.ToString()
                                + "/" + synccount.ToString() + " : regalluser 전송성공");
                        }
                        includedCount = 0;
                        sendUserList.Clear();
                        Thread.Sleep(mnSleepTime);//acu는 1000줘야됨
                    }

                    index += 1;
                }
                #endregion
                #region 장치
                foreach (DataRow syncvalue in td.SyncValues)
                {
                    if ((SyncAction)syncvalue["actionType"] == SyncAction.add || (SyncAction)syncvalue["actionType"] == SyncAction.delete)
                    {
                        continue;
                    }
                    count += 1;
                    byte[] packet = null;
                    CommonUtill.LogFile("TimeSync_device", "device " + syncvalue["timeSyncID"].ToString() + " : " + count.ToString() + "/" + td.SyncValues.Length.ToString()
                        + " deviceID : " + td.connectID.ToString());


                    packet = (byte[])syncvalue["packetData"];

                    Console.WriteLine("TimeSync_device>>>" + syncvalue["deviceID"].ToString() + " : 전송");

                    if (td.session.TrySend(packet, 0, packet.Length))
                    {
                        CommonUtill.LogFile("TimeSync_device", syncvalue["deviceID"].ToString() + "/" + syncvalue["userID"].ToString() + " : 전송");
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.device, DateTime.Now, false);
                        SuccessCount++;
                    }
                    else
                    {
                        CommonUtill.LogFile("TimeSync_device", syncvalue["deviceID"].ToString() + "/" + syncvalue["userID"].ToString() + " : 전송실패");
                        //수정됨
                        Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.device, DateTime.Now, false);

                    }
                    Thread.Sleep(mnSleepTime);
                }
                #endregion
                //등록상태 전달
                SyncStatusNotify(td.connectID, ESyncStatus.SyncDBEnd, SuccessCount, synccount - SuccessCount);
            }
            catch (Exception ex)
            {
            }
        }
        #region//국민은행
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void SendWebUserInfo_KB(int deviceID,string userNumber="")
        {
            //
            //tb_user_kb deviceSendYN=N 인 정보를 리더기로 보냄
            SendAddUserKB(deviceID,userNumber);
            SendDeleteUserKB(deviceID,userNumber);
        }
        private void SendAddUserKB(int deviceID,string userNumber)
        {
            try
            {
                string fileName = "UserSync";
                //안내려가서 내려가야될 사용자, 리더기를 select 해준다
                DataTable dtUserTemp = Global.linkDBbiz.SelectUserTimerKB(deviceID, userNumber);//userID, empid,bkdataPrcssStusDstcd,deviceID,deviceModel
                if (dtUserTemp == null)
                {
                    CommonUtill.LogFile(fileName, deviceID.ToString() + " 사용자 동기화 : dt = null");
                    return;
                }
                DataRow[] rows = dtUserTemp.Select("bkdataPrcssStusDstcd <> 3");
                CommonUtill.LogFile(fileName, deviceID.ToString() + " 사용자 동기화 : " + rows.Length.ToString() + " 건 ");
                if (rows.Length == 0)
                    return;


                if (this.Name != "BellaTCP")
                return;
                if (bAllSyncDBSyncData)
                {
                    CommonUtill.LogFile(fileName, "TimeSync실행중");
                    return;
                }
                List<SHSession> deviceSessionList = null;
                for (int i = 0; i < 10; i++)
                {
                    deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();

                    if (deviceSessionList.Count == 0)
                    {
                        CommonUtill.LogFile(fileName, "session 없음 " + deviceID.ToString());
                        Thread.Sleep(1000);
                    }
                    else
                        break;
                }
                SHSession session = deviceSessionList[0];

                int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
                ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
                if (oldMaxWorkingThreads < 1000)
                {
                    ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
                }
                //bAllSyncDBSyncData = true;
            
                int index = 0;
                int count = Define.INCLUDE_COUNT;
                List<byte> sendUserList = new List<byte>();
                int includedCount = 0;
                int currentcount = 0;
                DIGET_DEVICE dd = Global.devicebiz.SelectDeviceByID(deviceID);
                #region 추가
                int synccount = rows.Length;
                foreach (DataRow syncvalue in rows)
                {
                    byte[] packet = null;

                    
                    string userid = "";
                    #region 추가 reguser packet생성

                    DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(syncvalue["userID"].ToString(), DigetServer.setting.dbEncryptUse, deviceID);
                    stinfo.isTransfer = dd.cms_user_send;
                    userid = stinfo.userID;
                    if (userid == "") //지워진사용자
                    {
                        CommonUtill.LogFile(fileName, "지워진 사용자 : " + userid);
                        Global.linkDBbiz.UpdateUserDeviceSendYNKB(deviceID, syncvalue["userID"].ToString(), syncvalue["bkdataPrcssStusDstcd"].ToString(), "Y");

                        synccount -= 1;
                        continue;
                    }
                    //사용자정보 포함한 패킷 만들기
                    packet = DigetSDK.RegUserSD((int)syncvalue["deviceID"], dd.deviceModel, false, 0, stinfo
                        , (EModel)syncvalue["deviceModel"] == EModel.OTR600 ? ERegUserOption.FillCard : ERegUserOption.ALL);
                    CommonUtill.LogFile(fileName, "장치 : "+syncvalue["deviceID"].ToString()+" 사용자 전송: " + userid);

                    #endregion

                    includedCount += 1;
                    sendUserList.AddRange(packet);

                    if ((index + 1) % count == 0 || index + 1 == synccount)
                    {
                        if ((index + 1) % count == 0)
                            currentcount = ((((index + 1) / count) - 1) * count) + 1;
                        else
                            currentcount = (((index + 1) / count) * count) + 1;

                        #region 사용자 타입별 데이터 전송
                        packet = DigetSDK.RegAllUserCS((int)syncvalue["deviceID"]
                                        , (EModel)syncvalue["deviceModel"]
                                        , false, 0
                                        , synccount, currentcount, includedCount, sendUserList.ToArray(), dd.cms_user_send, false);
                        #endregion
                        if (!session.TrySend(packet, 0, packet.Length))
                        {
                            CommonUtill.LogFile(fileName, syncvalue["deviceID"].ToString() + "/ " + currentcount.ToString()
                                + "번째 "+includedCount.ToString()+" / " + synccount.ToString() + " : regalluser 전송실패");
                        }
                        else
                        {
                            Console.WriteLine("regalluser " + syncvalue["deviceID"].ToString());
                            CommonUtill.LogFile(fileName, syncvalue["deviceID"].ToString() + "/ " + currentcount.ToString()
                                + "번째 " + includedCount.ToString() + " / " + synccount.ToString() + " : regalluser 전송성공");
                        }
                        includedCount = 0;
                        sendUserList.Clear();
                        Thread.Sleep(mnSleepTime);//acu는 1000줘야됨
                    }

                    index += 1;
                }
                #endregion
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", ex.Message + " " + ex.StackTrace);
            }
            finally
            {
                bAllSyncDBSyncData = false;
            }
        }
        private void SendDeleteUserKB(int deviceID, string userNumber)
        {
            if (this.Name != "BellaTCP")
                return;
            //안내려가서 내려가야될 사용자, 리더기를 select 해준다
            DataTable dtUserTemp = Global.linkDBbiz.SelectUserTimerKB(deviceID, userNumber);//userID, empid,bkdataPrcssStusDstcd,deviceID,deviceModel
            if (dtUserTemp == null)
            {
                CommonUtill.LogFile("DelMultiUser", deviceID.ToString() + " 사용자 동기화 : dt = null");
                return;
            }
            DataRow[] rows = dtUserTemp.Select("bkdataPrcssStusDstcd = 3");
            CommonUtill.LogFile("DelMultiUser", deviceID.ToString() + " 사용자 동기화 : " + rows.Length.ToString() + " 건 ");
            if (rows.Length == 0)
                return;            
            if (bAllSyncDBSyncData)
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                return;
            }
            List<SHSession> deviceSessionList = null;
            for (int i = 0; i < 10; i++)
            {
                deviceSessionList = GetAllSessions().Where(r => r.DeviceID == deviceID && r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();

                if (deviceSessionList.Count == 0)
                {
                    CommonUtill.LogFile("DelMultiUser", "session 없음 " + deviceID.ToString());
                    Thread.Sleep(1000);
                }
                else
                    break;
            }
            CommonUtill.LogFile("DelMultiUser", "deviceSessionList.Count == " + deviceSessionList.Count.ToString());
            SHSession session = deviceSessionList[0];

            int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
            ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
            if (oldMaxWorkingThreads < 1000)
            {
                ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
            }
            //bAllSyncDBSyncData = true;
            try
            {
                #region multiDic 만들기
                //ThreadPool.SetMaxThreads(50, 50);
                bool bResult = true;
                Dictionary<int, DelMultiUser> multiDic = new Dictionary<int, DelMultiUser>();
                DataRow[] tempFoundRows = null;
                int count = rows.Length;

                int loop = (count / 500) + ((count % 500 > 0) ? 1 : 0);
                for (int j = 0; j < loop; j++)
                {
                    string[] useridlist = null;
                    if (count - ((j + 1) * 500) > 0 || count % 500 == 0)
                    {
                        useridlist = new string[500];
                        tempFoundRows = new DataRow[500];
                    }
                    else
                    {
                        useridlist = new string[count % 500];
                        tempFoundRows = new DataRow[count % 500];
                    }

                    //CommonUtill.LogFile("DelMultiUser", "useridlist.Length=" + useridlist.Length.ToString());
                    for (int i = 0; i < useridlist.Length; i++)
                    {
                       // if (bAllSyncDBSyncData)
                       // { 
                       //     CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                       //     return;
                       //}
                        useridlist[i] = rows[(j * 500) + i]["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
                        tempFoundRows[i] = rows[(j * 500) + i];
                    }


                    foreach (var row in tempFoundRows)
                    {
                        if (!multiDic.ContainsKey((int)row["deviceID"]))
                        {
                            DIGET_DEVICE temp = Global.devicebiz.SelectDeviceByID((int)row["deviceID"]);

                            if (temp != null)
                                multiDic.Add((int)row["deviceID"], new DelMultiUser(temp.deviceModel, (int)row["deviceID"]));
                        }
                        multiDic[(int)row["deviceID"]].userids.Add(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                        CommonUtill.LogFile("DelMultiUser", "multiDic : " + row["deviceID"].ToString() + "/" + row["userID"].ToString() + " 전송준비");
                        
                    }
                }
                #endregion

                //CommonUtill.LogFile("DelMultiUser", "multiDic " + multiDic.Count.ToString() + " 건");
                #region//장치에 사용자 전송
                foreach (var dev in multiDic)
                {
                    //CommonUtill.LogFile("DelMultiUser", "obj.Key " + obj.Key.ToString() );

                    try
                    {
                        byte[][] packet = DigetSDK.DelMultiUser(dev.Value.deviceID
                                , dev.Value.model
                                , false
                                , 0
                                , dev.Value.userids.ToArray());
                        for (int index = 0; index < packet.Length; index++)
                        {
                            if (session.TrySend(packet[index], 0, packet[index].Length))
                            {
                                CommonUtill.LogFile("DelMultiUser", "삭제전송 장치ID " + dev.Value.deviceID.ToString() + " : "
                                        + " " + (index + 1).ToString() + "/" + packet.Length.ToString());
                            }
                            else
                            {
                                CommonUtill.LogFile("DelMultiUser", "삭제전송 실패 장치ID " + dev.Value.deviceID.ToString() + " : "
                                        + " " + (index + 1).ToString() + "/" + packet.Length.ToString());
                            }
                            Thread.Sleep(mnSleepTime);
                        }
                    }
                    catch (Exception ex)
                    {
                        foreach (string userid in dev.Value.userids)
                        {
                            CommonUtill.LogFile("DelMultiUser", "오류 장치ID " + session.DeviceID.ToString() + " : "
                                + userid + " " + ex.Message);
                        }
                    }

                }
                #endregion
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("DelMultiUser", "오류 장치ID " + deviceID.ToString() + " : "+ ex.Message);
            }
            finally
            {
                bAllSyncDBSyncData = false;
            }
        }
        #endregion

        private static bool bAllSyncDBSyncData = false;
        private void AllSyncDBSyncData_thread()
        {
            if (this.Name != "BellaTCP")
                return;
            if (bAllSyncDBSyncData)
            {
                CommonUtill.LogFile("TimeSync", "TimeSync실행중");
                return;
            }
            //180705
            //if (bLinkDBUserTimer)//외부 db 사용자 연동시 실행안되도록
            //    return;
            int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
            ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
            if (oldMaxWorkingThreads < 1000)
            {
                ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
            }

            
            try
            {
                //TB_TIMESYNC 에서 정보를 불러와서 동기화 시도
                //해당 장치에 맞는 애들끼리 필터링한다.
                DataTable dt = Global.syncbiz.SelectTimeSyncAdd();//180124 연결안된장치 데이터는 제외하고 가져온다
                IEnumerable<DataRow[]> rowdata = (from r in dt.AsEnumerable()
                                                  group r by r["deviceID"]).
                               Select(g => g.OrderBy(r => r["deviceID"]).ToArray());
                Dictionary<int, DataRow[]> syncDic = rowdata.ToDictionary(r => (int)r[0]["deviceID"]);

                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();

                CommonUtill.LogFile("TimeSync", "Start deviceSessionList : " + deviceSessionList.Count.ToString());

                //timesync에서 acu리더기인 경우 acuid로 변환해서 가져옴..acu로 내리기 위해서
                //if로 보내면 응답받고 timesync에서 삭제할 수도 있으므로 미리 갖고 있어야 함
                dt = Global.syncbiz.SelectTimeSyncACU();//acu-userid-deviceid순서

                //foreach (var connectID in DeviceSessionDic.Keys)
                #region session이 acu100 아닐때
                //190507 acu 리더기 if2000인 경우 if2000으로도 사용자가 내려감
                foreach (SHSession session in deviceSessionList)
                {
                    //if (bLinkDBUserTimer)//외부 db 사용자 연동시 실행안되도록
                    //{
                    //    CommonUtill.LogFile("TimeSync", "LinkDB실행중");
                    //    break;
                    //}
                    int connectID = session.DeviceID;
                    if ((EModel)session.Model == EModel.ACU100)
                        continue;
                    bAllSyncDBSyncData = true;

                    //CommonUtill.LogFile("TimeSync", "session.DeviceID : " + connectID.ToString() + "/" + ((EModel)session.Model).ToString());
                    bool syncdicContain = syncDic.Keys.Contains(connectID);
                    
                    //CommonUtill.LogFile("TimeSync", "syncdicContain=false( timesync 데이터 없음 )");
                    if (!syncdicContain)
                    {
                        continue;
                    }
                    DataRow[] SyncValues = null;
                    List<DataRow> otrSyncValues = new List<DataRow>();
                    #region SyncValues 가져오기
                    if (((EModel)session.Model) == EModel.ACU100)
                    {
                        
                    }
                    else
                    {
                        SyncValues = syncDic[connectID];
                    }
                    #endregion
                    if (session == null || SyncValues.Length == 0)
                        continue;
                    //SHSession dss = GetDeviceOnlineSession(connectID);
                    
                    //등록상태 전달
                    //SyncStatusNotify(connectID, ESyncStatus.SyncDBStart, 0, dt.Rows.Count);
                    TimeSyncSendData senduserdata = new TimeSyncSendData();
                    senduserdata.connectID = connectID;
                    senduserdata.session = session;
                    senduserdata.SyncValues = SyncValues;
                    int acuID = (connectID / 100000) * 100000;
                    List<SHSession> acuSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.DeviceID == acuID).ToList();

                    if (Define.isAcuReaderModelLan((EModel)session.Model) && acuSessionList.Count > 0)
                    {
                        //acu-IF리더기면 지문있을때만 전송함
                        ThreadPool.QueueUserWorkItem(TimeSyncAddSendProc_AcuIF, senduserdata);
                    }
                    else
                    {
                        ThreadPool.QueueUserWorkItem(TimeSyncAddSendProc, senduserdata);
                    }
                }
                #endregion

                string filename = "TimeSync_Acu";
                try
                {
                    #region acu100일때

                    foreach (SHSession session in deviceSessionList)
                    {
                        //if (bLinkDBUserTimer)//외부 db 사용자 연동시 실행안되도록
                        //{
                        //    CommonUtill.LogFile("TimeSync", "LinkDB실행중");
                        //    break;
                        //}
                        int connectID = session.DeviceID;//acuid
                        if ((EModel)session.Model != EModel.ACU100)
                            continue;
                        CommonUtill.LogFile(filename, "session.DeviceID : " + connectID.ToString() + "/" + ((EModel)session.Model).ToString());
                        DataRow[] SyncValues = dt.Select("acuid=" + connectID);

                        CommonUtill.LogFile(filename, "처리중 : " + connectID.ToString() + "/" + SyncValues.Length.ToString() + "건");
                        //등록상태 전달
                        SyncStatusNotify(connectID, ESyncStatus.SyncDBStart, 0, dt.Rows.Count);

                        int index = 0;
                        int SuccessCount = 0;
                        //180219 add와 del을 구분해서 처리하도록 수정함.
                        string userid = "";
                        #region 추가
                        if (SyncValues.Length > 0)
                            userid = SyncValues[0]["userid"].ToString();
                        List<int> deviceIDList = new List<int>();
                        Dictionary<string, List<int>> userlist = new Dictionary<string, List<int>>();
                        DIGET_USERINFO stinfo = null;
                        foreach (DataRow syncvalue in SyncValues)
                        {
                            //190507 acu 리더에 사용자동기화 시 acu로 보냄.(아래 주석 처리 빼면 acu로 안내려감)
                            //if (Define.isAcuReaderModelLan((EModel)syncvalue["acuReaderModel"]))
                            //{
                            //    continue;
                            //}

                            bAllSyncDBSyncData = true;

                            Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(syncvalue["timeSyncID"].ToString()), -1, "", SyncAction.add, DateTime.Now, false);


                            if (userid == syncvalue["userid"].ToString())
                            {
                                deviceIDList.Add((int)syncvalue["deviceID"]);
                            }
                            else
                            {
                                userlist.Add(userid, deviceIDList);
                                userid = syncvalue["userid"].ToString();
                                deviceIDList = new List<int>();
                                deviceIDList.Add((int)syncvalue["deviceID"]);
                            }
                            index += 1;
                        }
                        if (deviceIDList.Count > 0)
                        {
                            userlist.Add(userid, deviceIDList);
                        }
                        index = 0;
                        int count = Define.INCLUDE_COUNT_ACU;
                        List<byte> sendUserList = new List<byte>();
                        int includedCount = 0;
                        int currentcount = 0;
                        int cnt = 0;
                        int totalusers = userlist.Count;
                        foreach (KeyValuePair<string, List<int>> pair in userlist)
                        {
                            userid = pair.Key;
                            deviceIDList = pair.Value;
                            stinfo = Global.userbiz.SelectUserListOB(userid, DigetServer.setting.dbEncryptUse, session.DeviceID);
                            byte[] packet = null;
                            if (stinfo.userID == "")//그 사이에 사용자 삭제된 경우 제외
                            {
                                totalusers -= 1;
                                //continue; //모은거 전송은 해야되므로 continue  하면 안됨
                            }
                            else
                            {
                                cnt += 1;
                                packet = DigetSDK.RegUserSDForACU(connectID,
                                                                    (EModel)session.Model,
                                                                    false,
                                                                    0,
                                                                    stinfo,
                                                                    deviceIDList);
                                //acu에서는 추가 체크에 대해 추가만 하고 삭제는 안함
                                foreach (int devicetemp in deviceIDList)
                                {
                                    //trytime update
                                    //Console.WriteLine("TimeSync_add>>>" + devicetemp.ToString() + "/" + userid + " : reguser 패킷생성");
                                    CommonUtill.LogFile(filename, "add " + cnt.ToString() + "/" + SyncValues.Length.ToString()
                                        + " deviceID : " + devicetemp.ToString() + "/" + userid + " : reguser 패킷생성");
                                }
                                includedCount += 1;
                                sendUserList.AddRange(packet);
                            }
                            if ((index + 1) % count == 0 || index + 1 == totalusers)
                            {
                                if ((index + 1) % count == 0)
                                    currentcount = ((((index + 1) / count) - 1) * count) + 1;
                                else
                                    currentcount = (((index + 1) / count) * count) + 1;

                                #region 사용자 타입별 데이터 전송
                                packet = DigetSDK.RegAllUserCS(connectID
                                                , (EModel)session.Model
                                                , false
                                                , 0
                                                , SyncValues.Length
                                                , currentcount, includedCount, sendUserList.ToArray(), true, false);
                                #endregion
                                if (!session.TrySend(packet, 0, packet.Length))
                                {
                                    Console.WriteLine("TimeSync_add>>>" + connectID.ToString() + "/ current " + currentcount.ToString()
                                        + "/" + userlist.Count.ToString() + " : regalluser 전송실패");
                                    CommonUtill.LogFile(filename, connectID.ToString() + "/  current " + currentcount.ToString()
                                        + "/" + userlist.Count.ToString() + " : regalluser 전송실패");
                                }
                                else
                                {
                                    Console.WriteLine("TimeSync_add>>>" + connectID.ToString() + "/ current " + currentcount.ToString()
                                        + "/" + userlist.Count.ToString() + " : regalluser 전송성공");
                                    CommonUtill.LogFile(filename, connectID.ToString() + "/  current " + currentcount.ToString()
                                        + "/" + userlist.Count.ToString() + " : regalluser 전송성공");
                                }
                                includedCount = 0;
                                sendUserList.Clear();
                                Thread.Sleep(1000);
                            }
                            index += 1;

                        #endregion
                            //등록상태 전달
                            SyncStatusNotify(connectID, ESyncStatus.SyncDBEnd, SuccessCount, dt.Rows.Count - SuccessCount);
                        }
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    CommonUtill.LogFile(filename, ex.Message + " " + ex.StackTrace);
                }
                bAllSyncDBSyncData = false;
                CommonUtill.LogFile("TimeSync", "End");
                //if (!Global.clientSetting.companyName.Contains("KNUH"))
                //    TimeSyncMultiDelete();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                CommonUtill.LogFile("TimeSync", ex.Message + " " + ex.StackTrace);
            }
            finally
            {
                bAllSyncDBSyncData = false;
            }
        }
        private void TimeSyncDeleteSendProc(object obj)
        {
            try
            {
                TimeSyncSendData td = (TimeSyncSendData)obj;
                CommonUtill.LogFile("DelMultiUser", "deviceid " + td.connectID.ToString() + " 삭제 " + td.SyncValues.Length.ToString() + " 건");
                #region multiDic 만들기
                //ThreadPool.SetMaxThreads(50, 50);
                bool bResult = true;
                Dictionary<int, DelMultiUser> multiDic = new Dictionary<int, DelMultiUser>();
                DataRow[] tempFoundRows = null;
                int count = td.SyncValues.Length;

                int loop = (count / 500) + ((count % 500 > 0) ? 1 : 0);
                for (int j = 0; j < loop; j++)
                {
                    if (bAllSyncDBSyncData)
                        return;
                    string[] useridlist = null;
                    if (count - ((j + 1) * 500) > 0 || count % 500 == 0)
                    {
                        useridlist = new string[500];
                        tempFoundRows = new DataRow[500];
                    }
                    else
                    {
                        useridlist = new string[count % 500];
                        tempFoundRows = new DataRow[count % 500];
                    }

                    for (int i = 0; i < useridlist.Length; i++)
                    {
                        if (bAllSyncDBSyncData)
                            return;
                        useridlist[i] = td.SyncValues[(j * 500) + i]["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
                        tempFoundRows[i] = td.SyncValues[(j * 500) + i];
                    }


                    foreach (var row in tempFoundRows)
                    {
                        if (bAllSyncDBSyncData)
                            return;
                        if (!multiDic.ContainsKey((int)row["deviceID"]))
                        {
                            DIGET_DEVICE temp = Global.devicebiz.SelectDeviceByID((int)row["deviceID"]);

                            if (temp != null)
                                multiDic.Add((int)row["deviceID"], new DelMultiUser(temp.deviceModel, (int)row["deviceID"]));
                        }
                        if (multiDic.ContainsKey((int)row["deviceID"]))                        
                        {
                            DIGET_VISITOR stinfo = Global.visitbiz.SelectVisitByID(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                            if (!String.IsNullOrEmpty(stinfo.userID))
                            {
                                if (stinfo.validTimeEnd < DateTime.Now)
                                {
                                    multiDic[(int)row["deviceID"]].userids.Add(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                                    CommonUtill.LogFile("DelMultiUser", "multiDic : " + row["deviceID"].ToString() + "/" + row["userID"].ToString() + " 전송준비");
                                }
                                else
                                {
                                    //190529 삭제 사용자 timesync에 넣은 후 장치로 전송되기 전에 유효기간이 변경된 경우 timesync에서 삭제함
                                    Global.syncbiz.ApplyResultTimeSync(Convert.ToInt32(row["timeSyncID"].ToString())
                                        , (int)row["deviceID"], row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'), SyncAction.delete, DateTime.Now, true);
                                }
                            }
                            else //190819 추가
                            {
                                multiDic[(int)row["deviceID"]].userids.Add(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                                CommonUtill.LogFile("DelMultiUser", "multiDic : " + row["deviceID"].ToString() + "/" + row["userID"].ToString() + " 전송준비");
                            }
                        }
                    }
                }
                #endregion

                //CommonUtill.LogFile("DelMultiUser", "multiDic " + multiDic.Count.ToString() + " 건");
                #region//장치에 사용자 전송
                foreach (var dev in multiDic)
                {
                    //CommonUtill.LogFile("DelMultiUser", "obj.Key " + obj.Key.ToString() );

                    try
                    {
                        if (bAllSyncDBSyncData)
                            return;
                        //if (session.DeviceID != obj.Key && session.IsDevice == true)
                        //    continue;
                        //if (bAllSyncDBSyncData)
                        //    return;
                        //CommonUtill.LogFile("DelMultiUser", "session.DeviceID " + session.DeviceID.ToString() +" 전송준비" );
                        byte[][] packet = DigetSDK.DelMultiUser(dev.Value.deviceID
                                , dev.Value.model
                                , false
                                , 0
                                , dev.Value.userids.ToArray());
                        //foreach (string userid in obj.Value.userids)
                        //{
                        //    //지우는건 응답을 받은다음 지운다
                        //    Global.syncbiz.UpdateTimeSyncbyID(obj.Value.deviceID, userid, DateTime.Now, false);
                        //    //CommonUtill.LogFile("DelMultiUser", "삭제전송 장치ID " + session.DeviceID.ToString() + " : "
                        //    //    + userid );
                        //}
                        for (int index = 0; index < packet.Length; index++)
                        {
                            //multidel 중간에 regalluser가 들어오면 종료..->regalluser만 처리됨
                            if (bAllSyncDBSyncData)
                                return;
                            Console.WriteLine("Timesync_delete>>>" + dev.Value.deviceID.ToString() + " " + (index + 1).ToString() + "/count=" + packet.Length.ToString());
                            if (td.session.TrySend(packet[index], 0, packet[index].Length))
                            {
                                CommonUtill.LogFile("DelMultiUser", "삭제전송 장치ID " + dev.Value.deviceID.ToString() + " : "
                                        + " " + (index + 1).ToString() + "/" + packet.Length.ToString());
                            }
                            else
                            {
                                CommonUtill.LogFile("DelMultiUser", "삭제전송 실패 장치ID " + dev.Value.deviceID.ToString() + " : "
                                        + " " + (index + 1).ToString() + "/" + packet.Length.ToString());
                            }
                            Thread.Sleep(mnSleepTime);
                        }
                    }
                    catch (Exception ex)
                    {
                        foreach (string userid in dev.Value.userids)
                        {
                            if (bAllSyncDBSyncData)
                                return;
                            CommonUtill.LogFile("DelMultiUser", "오류 장치ID " + td.session.DeviceID.ToString() + " : "
                                + userid + " " + ex.Message);
                        }
                    }

                }
                #endregion
            }
            catch (Exception ex)
            {
            }
        }
        private void TimeSyncMultiDelete_thread()
        {
            if (this.Name != "BellaTCP")
                return;
            if (bAllSyncDBSyncData)
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                return;
            }
            if (!Global.clientSetting.companyName.Contains("한동대") && !Global.clientSetting.companyName.Contains("울산대(생활관)"))
            {
                StringBuilder temp = new StringBuilder();
                CommonUtill.GetPrivateProfileString("TimeSync", "Delete", "F", temp, temp.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
                if (temp.ToString() == "T")
                {
                    //timesync delete 리더기로 전송
                }
                else
                {
                    if (DateTime.Now.Hour >= 5)
                        return;
                }
            }
            try
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 시작");

                //if (bLinkDBUserTimer)
                //    return;
                //사용자외부동기화, timesync, 그 이후에 제일 마지막에 실행됨
                DataTable dt = Global.syncbiz.SelectTimeSyncDel();
                IEnumerable<DataRow[]> rowdata = (from r in dt.AsEnumerable()
                                                  group r by r["deviceID"]).
                                   Select(g => g.OrderBy(r => r["deviceID"]).ToArray());
                Dictionary<int, DataRow[]> syncDic = rowdata.ToDictionary(r => (int)r[0]["deviceID"]);

                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();

                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete Start deviceSessionList : " + deviceSessionList.Count.ToString());
                Console.WriteLine("TimeSyncMultiDelete Start --------------------");
                foreach (SHSession session in deviceSessionList)
                {
                    //if (bLinkDBUserTimer)
                    //{
                    //    CommonUtill.LogFile("DelMultiUser", "LinkDBUser실행중");
                    //    break;
                    //}
                    //otr600으로 세션이 생기는게 있어서 제외해줌
                    if (((EModel)session.Model) == EModel.OTR600)
                        continue;
                    if (bAllSyncDBSyncData)
                    {
                        CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                        return;
                    }
                    int connectID = session.DeviceID;
                    bool syncdicContain = syncDic.Keys.Contains(connectID);
                    if (!syncdicContain)
                    {
                        if (((EModel)session.Model) == EModel.ACU100)
                        {
                            foreach (KeyValuePair<int, DataRow[]> pair in syncDic)
                            {
                                int acuID = (pair.Key / 100000) * 100000;
                                if (connectID == acuID)
                                {
                                    syncdicContain = true;
                                }
                            }
                        }
                    }
                    if (!syncdicContain)
                    {
                        //CommonUtill.LogFile("DelMultiUser", "syncDic에 deviceid " + connectID.ToString() + " 없음");
                        continue;
                    }
                    //CommonUtill.LogFile("TimeSync", "DeviceID : "+connectID.ToString());
                    DataRow[] SyncValues = null;
                    List<DataRow> otrSyncValues = new List<DataRow>();
                    #region SyncValues 가져오기
                    if (((EModel)session.Model) == EModel.ACU100)
                    {
                        int index = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            if (bAllSyncDBSyncData)
                            {
                                CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                                return;
                            }
                            index += 1;
                            if ((int)row["actiontype"] != 1)
                                continue;
                            int acuID = (((int)row["deviceID"]) / 100000) * 100000;
                            if (connectID == acuID)
                            {
                                //CommonUtill.LogFile("DelMultiUser", "connectID : "+connectID.ToString()+" deviceid " + row["deviceID"].ToString()
                                //    + " 삭제 " + row["userID"].ToString()+" "+index.ToString()+"/"+dt.Rows.Count.ToString() + " 건");
                                otrSyncValues.Add(row);
                            }
                        }
                        SyncValues = otrSyncValues.ToArray();
                    }
                    else
                    {
                        SyncValues = dt.Select("deviceID=" + connectID + " and actionType = 1");
                    }
                    #endregion

                    if (session == null || SyncValues.Length == 0)
                    {
                        CommonUtill.LogFile("DelMultiUser", "deviceid " + connectID.ToString() + " 삭제 건 없음");
                        continue;
                    }
                    CommonUtill.LogFile("DelMultiUser", "deviceid " + connectID.ToString() + "/" + SyncValues.Length.ToString()+"건");
                    TimeSyncSendData senduserdata = new TimeSyncSendData();
                    senduserdata.connectID = connectID;
                    senduserdata.session = session;
                    senduserdata.SyncValues = SyncValues;
                    ThreadPool.QueueUserWorkItem(TimeSyncDeleteSendProc, senduserdata);
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 종료(오류) " + ex.Message);

            }
            finally
            {
                //bAllSyncDBSyncData = false;
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 종료");
            }
        }
        
        /*
        private void TimeSyncMultiDelete()//사용안함
        {
            if (this.Name != "BellaTCP")
                return;
            if (bAllSyncDBSyncData)
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSync실행중");
                return;
            }
            if (!Global.clientSetting.companyName.Contains("한동대"))
            {
                if (DateTime.Now.Hour >= 5)
                    return;
            }
            try
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 시작");

                //if (bLinkDBUserTimer)
                //    return;
                //사용자외부동기화, timesync, 그 이후에 제일 마지막에 실행됨
                DataTable dt = Global.syncbiz.SelectTimeSyncDel();
                IEnumerable<DataRow[]> rowdata = (from r in dt.AsEnumerable()
                                                  group r by r["deviceID"]).
                                   Select(g => g.OrderBy(r => r["deviceID"]).ToArray());
                Dictionary<int, DataRow[]> syncDic = rowdata.ToDictionary(r => (int)r[0]["deviceID"]);

                List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();

                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete Start deviceSessionList : " + deviceSessionList.Count.ToString());
                Console.WriteLine("TimeSyncMultiDelete Start --------------------");
                foreach (SHSession session in deviceSessionList)
                {
                    //if (bLinkDBUserTimer)
                    //{
                    //    CommonUtill.LogFile("DelMultiUser", "LinkDBUser실행중");
                    //    break;
                    //}
                    //otr600으로 세션이 생기는게 있어서 제외해줌
                    if (((EModel)session.Model) == EModel.OTR600)
                        continue;
                    if (bAllSyncDBSyncData)
                        return;
                    
                    int connectID = session.DeviceID;
                    bool syncdicContain = syncDic.Keys.Contains(connectID);
                    if (!syncdicContain)
                    {
                        if (((EModel)session.Model) == EModel.ACU100)
                        {
                            foreach (KeyValuePair<int, DataRow[]> pair in syncDic)
                            {
                                int acuID = (pair.Key / 100000) * 100000;
                                if (connectID == acuID)
                                {
                                    syncdicContain = true;
                                }
                            }
                        }
                    }
                    if (!syncdicContain)
                    {
                        //CommonUtill.LogFile("DelMultiUser", "syncDic에 deviceid "+deviceID.ToString() + " 없음");
                        continue;
                    }
                    //CommonUtill.LogFile("TimeSync", "DeviceID : "+connectID.ToString());
                    DataRow[] SyncValues = null;
                    List<DataRow> otrSyncValues = new List<DataRow>();
                    #region SyncValues 가져오기
                    if (((EModel)session.Model) == EModel.ACU100)
                    {
                        int index = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            if (bAllSyncDBSyncData)
                                return;
                            index += 1;
                            if ((int)row["actiontype"] != 1)
                                continue;
                            int acuID = (((int)row["deviceID"]) / 100000) * 100000;
                            if (connectID == acuID)
                            {
                                //CommonUtill.LogFile("DelMultiUser", "connectID : "+connectID.ToString()+" deviceid " + row["deviceID"].ToString()
                                //    + " 삭제 " + row["userID"].ToString()+" "+index.ToString()+"/"+dt.Rows.Count.ToString() + " 건");
                                otrSyncValues.Add(row);
                            }
                        }
                        SyncValues = otrSyncValues.ToArray();
                    }
                    else
                    {
                        SyncValues = dt.Select("deviceID=" + connectID + " and actionType = 1");
                    }
                    #endregion

                    if (session == null || SyncValues.Length == 0)
                    {
                        CommonUtill.LogFile("DelMultiUser", "deviceid " + connectID.ToString() + " 삭제 건 없음");
                        continue;
                    }
                    CommonUtill.LogFile("DelMultiUser", "deviceid " + connectID.ToString() + " 삭제 " + SyncValues.Length.ToString() + " 건");
                    #region multiDic 만들기
                    //ThreadPool.SetMaxThreads(50, 50);
                    bool bResult = true;
                    Dictionary<int, DelMultiUser> multiDic = new Dictionary<int, DelMultiUser>();
                    DataRow[] tempFoundRows = null;
                    int count = SyncValues.Length;

                    int loop = (count / 500) + ((count % 500 > 0) ? 1 : 0);
                    for (int j = 0; j < loop; j++)
                    {
                        if (bAllSyncDBSyncData)
                            return;
                        string[] useridlist = null;
                        if (count - ((j + 1) * 500) > 0 || count % 500 == 0)
                        {
                            useridlist = new string[500];
                            tempFoundRows = new DataRow[500];
                        }
                        else
                        {
                            useridlist = new string[count % 500];
                            tempFoundRows = new DataRow[count % 500];
                        }

                        for (int i = 0; i < useridlist.Length; i++)
                        {
                            if (bAllSyncDBSyncData)
                                return;
                            useridlist[i] = SyncValues[(j * 500) + i]["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
                            tempFoundRows[i] = SyncValues[(j * 500) + i];
                        }


                        foreach (var row in tempFoundRows)
                        {
                            if (bAllSyncDBSyncData)
                                return;
                            #region//180309 tb_userdevicelink에 없어도 사용자삭제 전송할수 있으므로 아래는 주석처리함
                            //DataTable link = Global.userbiz.SelectUserInDeviceByUserID(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                            //CommonUtill.LogFile("DelMultiUser","사용자ID "+row["userID"].ToString()+ " link " + link.Rows.Count.ToString() + " 건");

                            //foreach (DataRow drow in link.Rows)
                            //{
                            //if (!multiDic.ContainsKey((int)drow["deviceID"]))
                            //{
                            //    DIGET_DEVICE temp = Global.devicebiz.SelectDeviceByID((int)drow["deviceID"]);

                            //    if (temp != null)
                            //        multiDic.Add((int)drow["deviceID"], new DelMultiUser(temp.deviceModel));
                            //}
                            //if (multiDic.ContainsKey((int)drow["deviceID"]))
                            //    multiDic[(int)drow["deviceID"]].userids.Add(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                            //}
                            #endregion
                            if (!multiDic.ContainsKey((int)row["deviceID"]))
                            {
                                DIGET_DEVICE temp = Global.devicebiz.SelectDeviceByID((int)row["deviceID"]);

                                if (temp != null)
                                    multiDic.Add((int)row["deviceID"], new DelMultiUser(temp.deviceModel, (int)row["deviceID"]));
                            }
                            if (multiDic.ContainsKey((int)row["deviceID"]))
                                multiDic[(int)row["deviceID"]].userids.Add(row["userID"].ToString().PadLeft(Define.USERID_SIZE, '0'));
                        }
                    }
                    #endregion

                    //CommonUtill.LogFile("DelMultiUser", "multiDic " + multiDic.Count.ToString() + " 건");
                    #region//장치에 사용자 전송
                    foreach (var obj in multiDic)
                    {
                        //CommonUtill.LogFile("DelMultiUser", "obj.Key " + obj.Key.ToString() );

                        try                        
                        {
                            if (bAllSyncDBSyncData)
                                return;
                            //if (session.DeviceID != obj.Key && session.IsDevice == true)
                            //    continue;
                            //if (bAllSyncDBSyncData)
                            //    return;
                            //CommonUtill.LogFile("DelMultiUser", "session.DeviceID " + session.DeviceID.ToString() +" 전송준비" );
                            byte[][] packet = DigetSDK.DelMultiUser(obj.Value.deviceID
                                    , obj.Value.model
                                    , false
                                    , 0
                                    , obj.Value.userids.ToArray());
                            //foreach (string userid in obj.Value.userids)
                            //{
                            //    //지우는건 응답을 받은다음 지운다
                            //    Global.syncbiz.UpdateTimeSyncbyID(obj.Value.deviceID, userid, DateTime.Now, false);
                            //    //CommonUtill.LogFile("DelMultiUser", "삭제전송 장치ID " + session.DeviceID.ToString() + " : "
                            //    //    + userid );
                            //}
                            for (int index = 0; index < packet.Length; index++)
                            {
                                //multidel 중간에 regalluser가 들어오면 종료..->regalluser만 처리됨
                                if (bAllSyncDBSyncData)
                                    return;
                                Console.WriteLine("Timesync_delete>>>" + obj.Value.deviceID.ToString() + " " + (index + 1).ToString() + "/count=" + packet.Length.ToString());
                                if (session.TrySend(packet[index], 0, packet[index].Length))
                                {
                                    CommonUtill.LogFile("DelMultiUser", "삭제전송 장치ID " + obj.Value.deviceID.ToString() + " : "
                                            +  " " + (index + 1).ToString() + "/" + packet.Length.ToString());                                    
                                }
                                else
                                {
                                    CommonUtill.LogFile("DelMultiUser", "삭제전송 실패 장치ID " + obj.Value.deviceID.ToString() + " : "
                                            +  " " + (index + 1).ToString() + "/" + packet.Length.ToString());                                    
                                }
                                Thread.Sleep(mnSleepTime);
                            }
                        }
                        catch (Exception ex)
                        {
                            foreach (string userid in obj.Value.userids)
                            {
                                if (bAllSyncDBSyncData)
                                    return;
                                CommonUtill.LogFile("DelMultiUser", "오류 장치ID " + session.DeviceID.ToString() + " : "
                                    + userid + " " + ex.Message);
                            }
                        }

                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 종료(오류) "+ex.Message);

            }
            finally
            {
                //bAllSyncDBSyncData = false;
                CommonUtill.LogFile("DelMultiUser", "TimeSyncMultiDelete 종료");
            }
        }
        */
        private void Immediately_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            //if (Monitor.TryEnter(syncRoot))
            {
                try
                {
                    //161021 서버가 처음 실행시 장치로 사용자 전송해서 주석처리함(lms)
                    DataTable dt = Global.programbiz.SelectClientSetting(0);
                    int syncDirection = Convert.ToInt32(dt.Rows[0]["syncDirection"].ToString());

                    if (setting.syncDirection == DBSyncDirection.Twoway)
                    {
                        //양방향은 실시간에서는 동작하지 않음, 실기간 동기화로 대체
                        //if (Global.clientSetting.companyName == "Sun Medical Center")
                        //{
                        //    AllSyncDBSyncData();
                        //}
                        //else
                        //{
                            AllSyncDBSyncData_thread();
                        //}
                    }
                    else
                    {
                        //if (Global.clientSetting.companyName == "Sun Medical Center")
                        //{
                        //    AllSyncDBSyncData();
                        //}
                        //else
                        //{
                            AllSyncDBSyncData_thread();
                        //}
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    //Monitor.Exit(syncRoot);
                }
            }

        }
        private void Appointed_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            if (Monitor.TryEnter(syncRoot))
            {
                try
                {
                    if (DateTime.Now.Hour == setting.SyncHour
                        && DateTime.Now.Minute == setting.SyncMinute
                        && DateTime.Now.Second == 0)
                    {
                        //161021 주석처리함(lms) -> 170106 ksw 주석 해제 및 코드 변경
                        if (setting.syncDirection == DBSyncDirection.Twoway)
                        {
                            AllLickDBSyncData();
                            //AllSyncDBSyncData();
                        }
                        else
                        {
                            AllSyncDBSyncData_thread();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Monitor.Exit(syncRoot);
                }
            }
        }

        private static bool bDBBackup = false;
        private void DBBackupTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            if (bDBBackup)
                return;
            bDBBackup = true;
            string backupPath = "";//AppDomain.CurrentDomain.BaseDirectory + @"\DBBackup\";
            string backupFileName = ""; //backupPath + DateTime.Now.ToString("yyyy-MM-dd") + "_DigetSystem.bak";
            
            try
            {
                //using (SqlConnection connection = new SqlConnection(getConnectionStringMaster()))
                //{
                //    DataTable dt = new DataTable();

                //    string query = "SELECT file_id, name, physical_name  FROM sys.master_files WHERE database_id = db_id('DigetSystem') and name = 'DigetSystem'";
                //    using (SqlCommand cmd = new SqlCommand(query, connection))
                //    {
                //        SqlDataAdapter adpater = new SqlDataAdapter(cmd);
                //        adpater.Fill(dt);
                //        if (dt.Rows.Count > 0)
                //        {
                //            backupPath = dt.Rows[0]["physical_name"].ToString();
                //            backupPath = backupPath.Substring(0, backupPath.Length - 15);
                //            CommonUtill.LogFile("DBBackup", "sql DB 백업 : DB설치폴더 " + backupPath);
                //        }
                //    }
                //    if (backupPath == "")
                //    {
                //        CommonUtill.LogFile("DBBackup", "sql DB 백업 오류: DB설치폴더 없음");
                //        return;
                //    }
                //    //backupFileName = backupPath + DateTime.Now.ToString("yyyy-MM-dd") + "_DigetSystem.bak";
                //    string backupFileName2 = backupPath + "DigetSystem.bak";

                //    //query = String.Format("BACKUP DATABASE {0} TO DISK='{1}' WITH INIT;", Global.InitialCatalog, backupFileName);
                //    query = String.Format("BACKUP DATABASE {0} TO DISK='{1}' WITH INIT;", Global.InitialCatalog, backupFileName2);

                //    using (SqlCommand cmd = new SqlCommand(query, connection))
                //    {
                //        connection.Open();
                //        cmd.CommandTimeout = 300;
                //        cmd.ExecuteNonQuery();
                //        CommonUtill.LogFile("DBBackup", "sql DB 백업 : " + backupFileName2);
                //    }

                //}
                
            }
            catch (Exception ex)
            {
                string exmsg = ex.Message;
                CommonUtill.LogFile("DBBackup", "sql DB 백업 오류: " + ex.Message);
            }
            try
            {
                //근태 스케줄 생성
                Global.workbiz.ServerWorkPatternDayAdd();

                if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\config.ini"))
                {
                    //하루에 한번만 해야함. 연세대 근태 메일 전송(결근, 연차소진, 국내출장7일초과)
                    string fullpath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\" + "EmailLog" + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                    if (!File.Exists(fullpath))
                    {
                        mailsend();
                    }
                }
            }
            catch (Exception ex)
            {
                string exmsg = ex.Message;
                CommonUtill.LogFile("EmailSend", "오류: " + ex.Message);
            }
            try
            {
                //1월 외에는 다음년도 1월+해당년도2~12월까지의 년간타임테이블을 장치에 저장함(수동으로 사용자가 조작시)
                //1월에는 해당년도 년간타임테이블을 보내야됨 (자동으로 한번만)
                //if (DateTime.Now.Month == 1)
                //{
                    
                //장치년간+사용자년간을 장치로 전송

                //CommonUtill.LogFile("SendTimetable", "deviceSessionList : " + deviceSessionList.Count.ToString());

                if (DateTime.Now.Month != 12)
                {
                    
                    //SelectTimetableAutoSend sp에서 해당년도 타임테이블 전송안된것을 보냄
                    DataTable dtt = Global.devicebiz.SelectTimetableAutoSend(DBTimetableType.device);
                    foreach (DataRow row in dtt.Rows)
                    {
                        List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.DeviceID == (int)row["ID"] ).ToList();

                        foreach (SHSession session in deviceSessionList)
                        {
                            int connectID = session.DeviceID;
                            //년간테이블을 사용할때 timetable 전송 실패한 장치,사용자의 년간테이블을 가져옴
                            try
                            {
                                DIGET_TIMETABLE tt = new DIGET_TIMETABLE();
                                tt.deviceuserID = session.DeviceID.ToString();
                                tt.deviceModel = (EModel)session.Model;
                                tt.useType = (int)DBTimetableType.device;
                                tt.TimetableType = ESetTimetable.Year;
                                tt.VaildTimeStart = (DateTime)dtt.Rows[0]["VaildTimeStart"];
                                tt.VaildTimeEnd = (DateTime)dtt.Rows[0]["VaildTimeEnd"];
                                tt.dataInYear = (byte[])dtt.Rows[0]["dataInYear"];
                                tt.IsLeap = tt.dataInYear.Length == 365 * 2 ? false : true;

                                byte[] temp = DigetSDK.SetTimetable(false, 0, tt);
                                if (session.TrySend(temp, 0, temp.Length))
                                {
                                    //장치에 전송 성공시
                                    Global.devicebiz.UpdateTimetableModify(DBTimetableType.device, session.DeviceID.ToString(), DateTime.Now.Year.ToString(), 1);
                                    CommonUtill.LogFile("SendTimetable", "장치ID " + session.DeviceID.ToString() + " : " + DateTime.Now.Year.ToString() + " 년도 타임테이블 전송함");
                                }
                                else
                                    CommonUtill.LogFile("SendTimetable", "장치ID " + session.DeviceID.ToString() + " : " + DateTime.Now.Year.ToString() + " 년도 타임테이블 전송 실패함");
                                
                            }
                            catch (Exception ex)
                            {
                                CommonUtill.LogFile("SendTimetable", "장치ID " + session.DeviceID.ToString() + " : " + DateTime.Now.Year.ToString() + " 년도 타임테이블 전송 실패함 " + ex.Message);
                            }
                            
                            break; //한번 전송했으면 다음 장치로..
                        }//장치로전송
                    }//select 장치
                    #region 사용자 년간테이블 전송 부분은 사용자가 수동으로 하도록함.(장치에서 res를 받아서 처리해야하는데 server에는 구현이 안되어 있음)
                    /*
                    List<DeviceList> dlist = new List<DeviceList>();

                    DataRow[] dfoundRows = new DataRow[10];

                    foreach (DataRow drow in dfoundRows)
                    {                        
                        DIGET_DEVICE temp = Global.devicebiz.SelectDeviceByID((int)drow["deviceID"]);
                        if ((EModel)Convert.ToByte(drow["deviceModel"]) == EModel.OTR600)
                        {
                            dlist.Add(new DeviceList((int)drow["deviceID"]
                                        , (EModel)Convert.ToByte(drow["deviceModel"])
                                        , Convert.ToBoolean(drow["cmssend"])
                                        , false
                                        , temp.AcuReaderModel));
                                        //, EModel.IF1000));
                        }
                        else
                        {
                            dlist.Add(new DeviceList((int)drow["deviceID"]
                                        , (EModel)Convert.ToByte(drow["deviceModel"])
                                        , Convert.ToBoolean(drow["cmssend"])
                                        , false
                                        , (EModel)Convert.ToByte(drow["deviceModel"])));
                        }
                        
                    }
                    int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
                    ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
                    if (oldMaxWorkingThreads < 1000)
                    {
                        ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
                    }

                    DataRow[] ufoundRows = new DataRow[10];
                    foreach (DeviceList dl in dlist)
                    {
                        UserUpLoadListEX flex = new UserUpLoadListEX();
                        CancellationTokenSource cts = new CancellationTokenSource();

                        flex.dlist = dl;
                        flex.userDataRows = ufoundRows;
                        flex.cts = cts;
                        flex.token = cts.Token;
                        flex.sendReset = new ManualResetEvent(false);

                        cancelDic.Add(dl.deviceid, flex);

                        ThreadPool.QueueUserWorkItem(UserUploadProc, flex);
                    }
                                
                    //}
                     */
                    #endregion
                }
            }
            catch (Exception ex)
            {
                string exmsg = ex.Message;
                CommonUtill.LogFile("SendTimetable", "오류: " + ex.Message);
            }
            bDBBackup = false;
        }
        /*
        private void UserUploadProc(object obj)
        {
            try
            {
                int count = Define.INCLUDE_COUNT;
                List<byte> sendUserList = new List<byte>();
                int includedCount = 0;
                int currentcount = 0;
                UserUpLoadListEX flex = (UserUpLoadListEX)obj;

                if (flex.dlist.deviceModel == EModel.OTR620 || flex.dlist.deviceModel == EModel.IPG100)
                    count = 4;

                flex.totalUserCount = count * 2;

                #region  ACU에 등록된 IF1000으로 사용자 전송
                if (flex.dlist.deviceModel == EModel.OTR600 && Define.isAcuReaderModelLan(flex.dlist.sModel))
                {                   
                    List<DIGET_USERINFO> tempList = new List<DIGET_USERINFO>();

                    foreach (DataRow urow in flex.userDataRows)
                    {
                        if ((EUserType)urow["userType"] == EUserType.VISITOR)
                        {
                            DIGET_VISITOR stinfo = Global.visitbiz.SelectVisitByID(urow["userID"].ToString());

                            int fpcount = 0;
                            if (stinfo.userFpdata1.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (stinfo.userFpdata2.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (fpcount > 0)
                            {
                                tempList.Add(stinfo);
                            }
                        }
                        else if ((EUserType)urow["userType"] == EUserType.MEMBER)
                        {
                            DIGET_VISITOR stinfo = Global.memberbiz.SelectMemberByID(urow["userID"].ToString());

                            int fpcount = 0;
                            if (stinfo.userFpdata1.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (stinfo.userFpdata2.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (fpcount > 0)
                            {
                                tempList.Add(stinfo);
                            }
                        }
                        else
                        {
                            Global.clientSetting = Global.programbiz.SelectClientOBSetting();
                            DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(urow["userID"].ToString(), Global.clientSetting.dbEncryptUse);

                            int fpcount = 0;
                            if (stinfo.userFpdata1.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (stinfo.userFpdata2.All(singleByte => singleByte == 0) == false)
                                fpcount++;

                            if (fpcount > 0)
                            {
                                tempList.Add(stinfo);
                            }
                        }

                        if (tempList.Count >= Define.FP_USER_COUNT)
                        {
                            break;
                        }
                    }

                    flex.totalUserCount += tempList.Count * 2;

                    for (int index = 0; index < tempList.Count; index++)
                    {
                        if (flex.token.IsCancellationRequested)
                        {
                            throw new ThreadInterruptedException();
                        }

                        byte[] packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.sModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , tempList[index]
                                                    , ERegUserOption.FillCard);

                        includedCount += 1;
                        sendUserList.AddRange(packet);
                        flex.currentUserCount += 1;


                        if ((index + 1) % count == 0 || index + 1 == tempList.Count)
                        {
                            if ((index + 1) % count == 0)
                                currentcount = ((((index + 1) / count) - 1) * count) + 1;
                            else
                                currentcount = (((index + 1) / count) * count) + 1;


                            byte[] allPacket = DigetSDK.RegAllUserCS(flex.dlist.deviceid, flex.dlist.sModel, Global.clientSetting.tcpEncryptUse, 0, tempList.Count,
                                currentcount, includedCount, sendUserList.ToArray(), flex.dlist.isCmsSend, flex.dlist.delAll);


                            List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.DeviceID == flex.dlist.deviceid).ToList();
                            Command.TCP_SD_REGALLUSER_REQ req = new TCP_SD_REGALLUSER_REQ();
                            foreach (SHSession session in deviceSessionList)
                            {
                                req.ExecuteCommand(session, new SHRequestInfo(FPCommand.TCP_DS_REGUSER_REQ.ToString(), allPacket));
                                break;
                            }
                            
                            includedCount = 0;
                            sendUserList.Clear();                            

                            flex.sendReset.WaitOne();
                            flex.sendReset.Reset();

                            flex.token.WaitHandle.WaitOne(50);
                        }
                    }
                }
                #endregion

                #region 일반 장치로 사용자 전송
                

                for (int index = 0; index < count; index++)
                {
                    if (flex.token.IsCancellationRequested)
                    {
                        throw new ThreadInterruptedException();
                    }

                    byte[] packet = null;

                    if (flex.dlist.deviceModel == EModel.SHF2000 ||
                        flex.dlist.deviceModel == EModel.SHF2000N ||
                        flex.dlist.deviceModel == EModel.SHF3000N ||
                        flex.dlist.deviceModel == EModel.SHF3000)
                    {
                        packet = DigetSDK.RegUserCS(flex.dlist.deviceid, flex.dlist.deviceModel, Global.clientSetting.tcpEncryptUse, 0,
                            (EUserType)flex.userDataRows[index]["userType"], flex.userDataRows[index]["userID"].ToString(), flex.dlist.isCmsSend);
                    }
                    else
                    {
                        //초기화 전송
                        if ((EUserType)flex.userDataRows[index]["userType"] == EUserType.VISITOR)
                        {
                            DIGET_VISITOR stinfo = Global.visitbiz.SelectVisitByID(flex.userDataRows[index]["userID"].ToString());

                            if (flex.dlist.deviceModel == EModel.ACU100 ||
                                flex.dlist.deviceModel == EModel.LockACU ||
                                flex.dlist.deviceModel == EModel.LockLCU ||
                                flex.dlist.deviceModel == EModel.OTR600 ||
                                flex.dlist.deviceModel == EModel.OTR600A ||
                                flex.dlist.deviceModel == EModel.OTR610 ||
                                flex.dlist.deviceModel == EModel.OTR620 ||
                                flex.dlist.deviceModel == EModel.IPG100)
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo
                                                    , ERegUserOption.OnlyCard);
                            }
                            else
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo);
                            }
                        }
                        else if ((EUserType)flex.userDataRows[index]["userType"] == EUserType.MEMBER)
                        {
                            DIGET_VISITOR stinfo = Global.memberbiz.SelectMemberByID(flex.userDataRows[index]["userID"].ToString());

                            if (flex.dlist.deviceModel == EModel.ACU100 ||
                                flex.dlist.deviceModel == EModel.LockACU ||
                                flex.dlist.deviceModel == EModel.LockLCU ||
                                flex.dlist.deviceModel == EModel.OTR600 ||
                                flex.dlist.deviceModel == EModel.OTR600A ||
                                flex.dlist.deviceModel == EModel.OTR610 ||
                                flex.dlist.deviceModel == EModel.OTR620 ||
                                flex.dlist.deviceModel == EModel.IPG100)
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo
                                                    , ERegUserOption.OnlyCard);
                            }
                            else
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo);
                            }
                        }
                        else
                        {
                            DIGET_USERINFO stinfo = Global.userbiz.SelectUserListOB(flex.userDataRows[index]["userID"].ToString(), Global.clientSetting.dbEncryptUse);

                            if (flex.dlist.deviceModel == EModel.ACU100 ||
                                flex.dlist.deviceModel == EModel.LockACU ||
                                flex.dlist.deviceModel == EModel.LockLCU ||
                                flex.dlist.deviceModel == EModel.OTR600 ||
                                flex.dlist.deviceModel == EModel.OTR600A ||
                                flex.dlist.deviceModel == EModel.OTR610 ||
                                flex.dlist.deviceModel == EModel.OTR620 ||
                                flex.dlist.deviceModel == EModel.IPG100)
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo
                                                    , ERegUserOption.OnlyCard);
                            }
                            else
                            {
                                packet = DigetSDK.RegUserSD(flex.dlist.deviceid
                                                    , flex.dlist.deviceModel
                                                    , Global.clientSetting.tcpEncryptUse
                                                    , 0
                                                    , stinfo);
                            }
                        }
                    }

                    includedCount += 1;
                    sendUserList.AddRange(packet);
                    flex.currentUserCount += 1;
                    
                    if ((index + 1) % count == 0 || index + 1 == count)
                    {
                        if ((index + 1) % count == 0)
                            currentcount = ((((index + 1) / count) - 1) * count) + 1;
                        else
                            currentcount = (((index + 1) / count) * count) + 1;

                        DigetSDK.RegAllUserCS(flex.dlist.deviceid
                                        , flex.dlist.deviceModel
                                        , Global.clientSetting.tcpEncryptUse
                                        , 0
                                        , count, currentcount, includedCount, sendUserList.ToArray(), flex.dlist.isCmsSend, flex.dlist.delAll);

                        includedCount = 0;
                        sendUserList.Clear();

                        
                        flex.sendReset.WaitOne();
                        flex.sendReset.Reset();

                        flex.token.WaitHandle.WaitOne(50);
                    }
                }

                #endregion
            }
            catch (Exception)
            {

            }
        }
        */
        private Dictionary<int, UserUpLoadListEX> cancelDic = new Dictionary<int, UserUpLoadListEX>();

        public class UserUpLoadListEX
        {
            public DeviceList dlist { get; set; }
            public DataRow[] userDataRows { get; set; }
            public CancellationTokenSource cts { get; set; }
            public CancellationToken token { get; set; }
            public ManualResetEvent sendReset { get; set; }
            public int totalUserCount = 0;
            public int currentUserCount = 0;
        }
        public class DeviceList
        {
            public int deviceid { get; set; }
            public EModel deviceModel { get; set; }
            public bool isCmsSend { get; set; }
            public bool delAll { get; set; }
            public EModel sModel { get; set; }

            public DeviceList(int pdeviceid, EModel pdeviceModel, bool pisCmsSend, bool pdelAll, EModel sdeviceModel)
            {
                deviceid = pdeviceid;
                deviceModel = pdeviceModel;
                isCmsSend = pisCmsSend;
                delAll = pdelAll;
                sModel = sdeviceModel;
            }

        }
        
        private void mailsend()
        {
            if (this.Name != "BellaTCP")
                return;
            ST_SMTP smtp = GetMailSetting();
            if (String.IsNullOrEmpty(smtp.from_email) || String.IsNullOrEmpty(smtp.smtp_host) || String.IsNullOrEmpty(smtp.from_pwd))
            {
                return;
            }
            //0.결근한 사용자 
            //1.연차기간 지난 사용자
            //2.국내출장 연속7일 초과한 사용자
            DataTable dt = Global.workbiz.SelectUserAnnualAlarm(DateTime.Now.ToShortDateString());//"2017-09-21");
            string prevdamdangID = "";//담당자아이디
            string prevdamdangmail = "";
            string prevdamdangname = "";
            string contents = "";
            string foot = "<br /><br />7일 초과의 국내출장은 대학원으로 통보해야 합니다";
            if(dt==null || dt.Rows.Count==0)
                return;
            // 보내는 메일 서버(SMTP)
            try
            {
                SmtpClient smtpServer = new SmtpClient(smtp.smtp_host, smtp.smtp_port);
                smtpServer.EnableSsl = true;
                smtpServer.UseDefaultCredentials = false;
                smtpServer.Credentials = new System.Net.NetworkCredential(smtp.from_email, smtp.from_pwd);

                bool bOut = false;
                string header = DateTime.Now.AddDays(-1).ToShortDateString() + " 근태 보고 <br /><br /> ";
                string damdangmail = "";
                string damdangID = "";
                foreach (DataRow row in dt.Rows)
                {
                    damdangmail = row["damdangemail"].ToString();
                    if (String.IsNullOrEmpty(damdangmail))
                    {
                        continue;
                    }
                     damdangID = row["damdangID"].ToString();
                    if (prevdamdangID != damdangID)
                    {
                        #region 담당자에게 메일보내기
                        if (prevdamdangID != "")
                        {
                            try
                            {
                                MailMessage mail = new MailMessage();
                                mail.IsBodyHtml = true;
                                mail.Body = header + contents+(bOut?foot:"");

                                mail.From = new MailAddress(smtp.from_email);
                                mail.To.Add(new MailAddress(prevdamdangmail));

                                mail.Subject = DateTime.Now.AddDays(-1).ToShortDateString() + " 근태 보고";

                                smtpServer.Send(mail);
                                mail.Dispose();
                                CommonUtill.LogFile("EmailLog", prevdamdangID + " "+prevdamdangname+" "+ prevdamdangmail + " 메일보내기 성공 ");
                            }
                            catch (Exception ex)
                            {
                                CommonUtill.LogFile("EmailError", prevdamdangID + " " + prevdamdangname + " " + prevdamdangmail + " 메일보내기 오류 " + ex.Message);
                            }
                        }
                        #endregion
                        prevdamdangID = damdangID;
                        prevdamdangmail = damdangmail;
                        prevdamdangname = row["damdangName"].ToString();
                        contents = "";
                        bOut = false;
                    }
                    if (row["gubun"].ToString() == "0")
                    {
                        contents += "[결근]  아이디 : " + row["userID"].ToString()+ " , 이름 : " + row["userName"].ToString() + " , 학과 : " + row["departmentName"].ToString() + "<br />";
                    }
                    else if (row["gubun"].ToString() == "1")
                    {
                        contents += "[연차소진]  아이디 : " + row["userID"].ToString() + " , 이름 : " + row["userName"].ToString() + " , 학과 : " + row["departmentName"].ToString() + "<br />";
                    }
                    else if (row["gubun"].ToString() == "2")
                    {
                        contents += "[국내출장 연속 7일 초과]  아이디 : " + row["userID"].ToString() + " , 이름 : " + row["userName"].ToString() + " , 학과 : " + row["departmentName"].ToString() + "<br />";
                        bOut = true;
                    }
                }
                if (prevdamdangmail != "")
                {
                    try
                    {
                        MailMessage mail = new MailMessage();
                        mail.IsBodyHtml = true;
                        mail.Body = header + contents + (bOut ? foot : "");

                        mail.From = new MailAddress(smtp.from_email);
                        mail.To.Add(new MailAddress(prevdamdangmail));

                        mail.Subject = DateTime.Now.AddDays(-1).ToShortDateString() + " 근태 보고";

                        smtpServer.Send(mail);
                        mail.Dispose();
                        CommonUtill.LogFile("EmailLog", prevdamdangID + " " +prevdamdangname+" "+ prevdamdangmail + " 메일보내기 성공 ");

                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("EmailError", prevdamdangID + " " +prevdamdangname+" "+ prevdamdangmail + " 메일보내기 오류 " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("EmailError",  " 메일보내기 오류 " + ex.Message);
            }
        }
        #region 이메일 SMTP 가져오기
        
        public static ST_SMTP GetMailSetting()
        {
            //if(!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\config.ini"))
            //{
            //    CommonUtill.WritePrivateProfileString("EMAIL", "SENDER_MAIL", "", AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            //    CommonUtill.WritePrivateProfileString("EMAIL", "PW", "", AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            //    CommonUtill.WritePrivateProfileString("EMAIL", "SMTP_HOST", "", AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            //    CommonUtill.WritePrivateProfileString("EMAIL", "SMTP_PORT", "587", AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            //}
            ST_SMTP smtp = new ST_SMTP();
            StringBuilder temp = new StringBuilder();
            temp.Capacity = 100;
            CommonUtill.GetPrivateProfileString("EMAIL", "SENDER_MAIL", "", temp, temp.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            smtp.from_email = temp.ToString();
            
            CommonUtill.GetPrivateProfileString("EMAIL", "PW", "", temp, temp.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            smtp.from_pwd = temp.ToString();
            
            CommonUtill.GetPrivateProfileString("EMAIL", "SMTP_HOST", "", temp, temp.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            smtp.smtp_host = temp.ToString();
            
            CommonUtill.GetPrivateProfileString("EMAIL", "SMTP_PORT", "", temp, temp.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");
            
            try
            {
                int smtpok = 0;
                int.TryParse(temp.ToString(), out smtpok);

                smtp.smtp_port = smtpok;
            }
            catch { }
            return smtp;
        }
        #endregion
//원광대
        private void VerifySendTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            DataTable dt = Global.livebiz.SelectAccessLink();
            //전송실패한 기록 가져온다
            if (dt.Rows.Count == 0)
                return;
            var result = "";
            int count = 0;
            List<int> ErrorRow = new List<int>();
            string filename = "wku_access_timer";
            try
            {
                CommonUtill.LogFile(filename, "전송준비 : " + dt.Rows.Count.ToString() + " 건");
                //190313 gateResult 라고 함(유비벨록스 박재일)
                if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + @"\config.ini") == false)
                    CommonUtill.WritePrivateProfileString("wku_access", "url", "https://smartweb.wku.ac.kr/dorm/api/authDorm/gateResult"//"http://smartdorm.wku.ac.kr/sdms/api/authDorm/gaterResult"
                        , AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");

                StringBuilder strIniRead = new StringBuilder(Int16.MaxValue);
                CommonUtill.GetPrivateProfileString("wku_access", "url", "https://smartweb.wku.ac.kr/dorm/api/authDorm/gateResult"//"http://smartdorm.wku.ac.kr/sdms/api/authDorm/gaterResult"
                    , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
                string url = strIniRead.ToString();
                CommonUtill.GetPrivateProfileString("wku_access", "key", "1EE7682534EE5A11A26AAD8AA688F58B"
                    , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
                string key = strIniRead.ToString();

                CommonUtill.GetPrivateProfileString("wku_access", "log", "n"
                    , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
                bool blog = (strIniRead.ToString().ToLower() == "y" ? true : false);

                string year = "";
                CommonUtill.GetPrivateProfileString("wku_user", "year", "2018", strIniRead, strIniRead.Capacity
                    , AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
                year = strIniRead.ToString();
                string term = "";
                CommonUtill.GetPrivateProfileString("wku_user", "term", "1", strIniRead, strIniRead.Capacity
                    , AppDomain.CurrentDomain.BaseDirectory + @"\config.ini");
                term = strIniRead.ToString();

                //httpWebRequest.ServicePoint.Expect100Continue = false;
                string body = "";
                body = "{\"data\":[";
                foreach (DataRow row in dt.Rows)
                {
                    if (count > 100)
                        break;
                    if (count > 0)
                    {
                        body += ",";
                    }
                    
                    string ymd = "";
                    string cardno = "";
                    string deviceID = "";
                    try
                    {
                        deviceID = row["deviceID"].ToString();
                        ymd = ((DateTime)row["accessDate"]).ToString("yyyyMMddHHmmss");
                        //if (ymd == "20180330155658")
                        //{
                        //    Console.WriteLine(ymd);
                        //}
                        if (!Utill.IsEmptyArray((byte[])row["rfidData"]))
                        {
                            cardno = Utill.ConvertCardtoStudentNobyWKU((byte[])row["rfidData"], Global.clientSetting.companyName);
                        }
                        cardno = cardno.PadRight(14, ' ');
                        string groupname = (row["GroupName"] == DBNull.Value ? row["GroupName"].ToString() : "");
                        string errmsg = (row["errmsg"] == DBNull.Value ? "" : row["errmsg"].ToString());
                       
                        body += "{\"procdate\":\"" + ymd.Substring(0, 8) + "\","
                            + "\"proctime\":\"" + ymd.Substring(8, 6) + "\","
                            + "\"groupname\":\"" + groupname + "\","
                            + "\"devinfo\":\"" + row["deviceID"].ToString() + "\","
                            + "\"mediaclss\":\"" + ((EAuthMethod)row["authMethod"]).ToString().ToUpper() + "\","
                            + "\"year\":\"" + year + "\","
                            + "\"term\":\"" + term + "\","
                            + "\"studentno\":\"" + (cardno.Trim()==""?"":cardno.Substring(0, 13).Trim()) + "\","
                            + "\"issueseq\":\"" + (cardno.Trim()==""?"":cardno.Substring(13, 1).Trim()) + "\","
                            + "\"resultcode\":\"" + ((int)row["result"]).ToString("X2") + "\","
                            + "\"errmsg\":\"" + errmsg + "\","
                            + "\"authentkey\":\"" + key + "\""
                            + "}";
                        count++;
                    }
                    catch (Exception ex)
                    {
                        ErrorRow.Add(count + 1);
                        CommonUtill.LogFile(filename, "body 생성 실패 : " + ymd + "/" + cardno + "/" + deviceID + "/" + ex.Message);
                        return;
                    }
                }

                body += "]}";
                if (blog)
                {
                    CommonUtill.LogFile(filename, "url : " + url);
                    CommonUtill.LogFile(filename, "body : " + body);
                }
                CommonUtill.LogFile(filename, "전송시작");
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(body.ToString());
                    streamWriter.Flush();
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    //"{ \"head\": { \"errorCode\": \"99\", \"errorDesc\": \"Continue\" }, \"body\": {} }"
                    result = streamReader.ReadToEnd();
                    CommonUtill.LogFile(filename, "응답 : " + result);
                    streamReader.Close();
                }

                httpResponse.Close();
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile(filename, "전송실패 "+ex.Message+" / "+ex.StackTrace);
                return;
            }
            if (result == "")
                return;
            try
            {
                JSONParser myParser = new JSONParser(result);
                string procdate = myParser.GetStringValue("procdate");
                string proctime = myParser.GetStringValue("proctime");
                string procqty = myParser.GetStringValue("procqty");
                string resultcode = myParser.GetStringValue("resultcode");
                string reserrmsg = myParser.GetStringValue("errmsg");
                //CommonUtill.LogFile(filename, "procdate : " + procdate);
                //CommonUtill.LogFile(filename, "proctime : " + proctime);
                //CommonUtill.LogFile(filename, "procqty : " + procqty);
                //CommonUtill.LogFile(filename, "resultcode : " + resultcode);
                //CommonUtill.LogFile(filename, "errmsg : " + reserrmsg);

                if (resultcode.Trim() == "200")
                {
                    if (Convert.ToInt32(procqty.Trim()) != count)
                    {
                        CommonUtill.LogFile(filename, "응답 처리갯수: " + procqty + " 송신갯수:" + count.ToString());
                        return;
                    }
                    count = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (count > 100)
                            break;
                        if (ErrorRow.Contains(count))
                            continue;
                        count++;
                        try
                        {
                            //CommonUtill.LogFile(filename, "SaveAccessLink: " + ((DateTime)row["accessDate"]).ToString("yyyyMMddHHmmss") 
                            //    + row["deviceID"].ToString());
                            Global.livebiz.SaveAccessLink((DateTime)row["accessDate"], (int)row["deviceID"], (byte[])row["rfidData"], 1);
                        }
                        catch (Exception ex)
                        {
                            CommonUtill.LogFile(filename, "SaveAccessLink 오류 : " + ((DateTime)row["accessDate"]).ToString("yyyyMMddHHmmss")
                                + row["deviceID"].ToString() + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile(filename, "응답파싱실패 "+ex.Message);
            }
        }
        private string GetAutoUserDeleteReqTime(int deviceid) //yyyy-MM-dd HH:mm:ss 형식 맞아야함
        {

            StringBuilder strIniRead = new StringBuilder(Int16.MaxValue);

            CommonUtill.GetPrivateProfileString("AutoUserDeleteTime", deviceid.ToString(), "", strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + "\\config.ini");

            return strIniRead.ToString();

        }
		private static bool bAutoDeleteUser = false;
        private void AutoDeleteVisitorbySaveDays()
        {
            if (!String.IsNullOrEmpty(CommonDefine.AutoDelTimeVisitor))
            {
                //하루에 한번만
                if (CommonDefine.AutoDelTimeVisitor.Substring(0, 10) == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    CommonDefine.AutoDelTimeVisitor = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    return;
                }
            }
            
            DataTable dt = Global.visitbiz.AutoDeleteVisitorbySaveDays();
            string count = "";
            if (dt != null)
            {
                count = dt.Rows.Count.ToString();
            }
            CommonUtill.LogFile("DelMultiUser", "AutoDeleteVisitor : 삭제 방문자 " + count + "명");

            CommonDefine.AutoDelTimeVisitor = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        
        private void AutoEndVisitInfo()
        {
            //validTimeEnd 기간 지난 방문자 방문종료 처리 및 리더기에서 삭제
            //DataTable dt = Global.visitbiz.SelectEndVisitInfo();

            //DIGET_VISITOR visitor = new DIGET_VISITOR();
            //visitor.userID = mVisitID;
          
            //        visitor.visitEnd = dtVisitEnd; //방문종료 시
            //        //방문 종료 시 개인정보 삭제(얼굴, 지문)
            //        visitor.userFaceThumbnail = null;
            //        visitor.userFacedata = null;
            //        visitor.userFaceCount = 0;
            //        visitor.userFpdata1 = null;
            //        visitor.userFpdata2 = null;
            //        visitor.userFPCount = 0;
            //        //카드가 대여중이면 회수처리 하겠냐는 메세지
            //        if (visitor.cardStatus == EVisitCardStatus.대여)
            //        {
            //            visitor.cardStatus = EVisitCardStatus.회수;
            //        }
            //    }
            //    //방문종료에 값이 들어있으면 변경하지 않음
            //}nn

            //visitor.visitInfoID = Convert.ToInt32(dgvVisitInfo.SelectedRows[0].Cells["visitInfoID"].Value);
            
            //DBSaveVisitInfo(visitor);
            
        }
        private void DBSaveVisitInfo(DIGET_VISITOR visitor)
        {

            
            //#region 장치 저장
            //DataTable dt = mucVisit_IP.dgvDevice.DataSource as DataTable;

            //if (dt == null)
            //    return;

            //foreach (DataRow row in dt.Rows)
            //{
            //    //if (!object.ReferenceEquals(row[0, DataRowVersion.Original], row[0, DataRowVersion.Current]))
            //    //{
            //    //string temp = string.Format("{0}/{1}", row["deviceID"], row["chk"]);
            //    //MessageBox.Show(temp);

            //    if (Convert.ToBoolean(row["chk"]))
            //    {
            //        Global.visitbiz.InsertVisitInDevice((int)row["deviceID"], visitor.userID);
            //        SHClient.GetInstance().RegUser((int)row["deviceID"], (EModel)Convert.ToByte(row["deviceModel"]), visitor.userID, EUserType.VISITOR, Global.clientSetting.autoSyncType);

            //    }
            //    else
            //    {
            //        Global.visitbiz.DeleteVisitInDevice((int)row["deviceID"], visitor.userID);
            //        SHClient.GetInstance().DelUser((int)row["deviceID"], (EModel)Convert.ToByte(row["deviceModel"]), visitor.userID, EUserType.VISITOR, Global.clientSetting.autoSyncType);

            //    }
                
            //}

            //dt.AcceptChanges();
            //#endregion
            
        }
        
        private string getConnectionStringMaster()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = Global.DBIP;
            builder.UserID = Global.UserID;
            builder.Password = Global.Password;
            builder.InitialCatalog = "master";
            builder.IntegratedSecurity = false;
            return builder.ConnectionString;
        }

        
        #if DEBUG
        private void LogWriteTimer_TimerEvent(Timer arg1, object arg2)
        {
            System.Management.ManagementObjectSearcher searcher = 
                new System.Management.ManagementObjectSearcher("select * from Win32_PerfFormattedData_PerfOS_Processor");

            try
            {
                var cpuTimes = searcher.Get()
                    .Cast<System.Management.ManagementObject>()
                    .Select(mo => new
                    {
                        Name = mo["Name"],
                        Usage = mo["PercentProcessorTime"]
                    }
                    )
                    .ToList();

                var query = cpuTimes.Where(x => x.Name.ToString() == "_Total").Select(x => x.Usage);
                var cpuUsage = query.SingleOrDefault();

                Int64 tot = PerformanceInfo.GetTotalMemoryInMiB();

                string log = string.Empty;

                if (tot != -1)
                {
                    log = String.Format("{0:##0}%, {1:##0}%, {2} MB", 
                        cpuUsage, 
                        ((ramCounter.NextValue() / (1024 * 1024)) / tot) * 100, 
                        (ramCounter.NextValue() / (1024 * 1024)).ToString("F02"));
                }
                else
                {
                    log = String.Format("{0:##0}%, {1:##0}%, {2} MB",
                        cpuUsage,
                        -1,
                        -1);
                }

                Console.WriteLine(log);
                CommonUtill.LogFile("performance", log);
            }
            catch (Exception)
            {
                this.ramCounter.InstanceName = "Server.vshost";
            }
        }
        #endif

        private static bool bLinkDBUserTimer = false;
        private void LinkDBUserTimer_TimerEvent(Timer arg1, object arg2)
        {
            if (this.Name != "BellaTCP")
                return;
            //if (bAllSyncDBSyncData)
            //{
            //    CommonUtill.LogFile("UserSync", "TimeSync실행중");
            //    return;
            //}
           
            if (bLinkDBUserTimer)
                return;
            // USER_COLUMNS = new string[] { "입력안함", "ID", "이름", "사번", "카드1", "카드2", 
            // "출입시작일", "출입종료일", "사용자그룹" ,"변경체크값" ,"결과값","실행시간"};
            //CommonUtill.LogFile("UserSync", "외부DB 사용자 동기화 시작");
            
            DataTable dt = Global.linkDBbiz.SelectLinkDB();
            if (dt==null || dt.Rows.Count == 0)
                return;
            
            DataRow[] drUser = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.USER_db + "'");
            bool bUserUsed = drUser.Length > 0 ? (drUser[0]["linkUse"] != DBNull.Value && (bool)drUser[0]["linkUse"] ? true : false) : false;//0 근태, 1 식수 , 2 사용자
            if (!bUserUsed)
            {
                CommonUtill.LogFile("UserSync", "외부DB 사용자 동기화 : 사용안함" );
                return;
            }
            bLinkDBUserTimer = true;
            int dbgubun = drUser[0]["DBGubun"] != DBNull.Value ? Convert.ToInt32(drUser[0]["DBGubun"].ToString()) : 0; //0:mssql 1:oracle
            string InsertCode = drUser[0]["InsertCode"] != DBNull.Value ? drUser[0]["InsertCode"].ToString() : "";
            string DeleteCode = drUser[0]["DeleteCode"] != DBNull.Value ? drUser[0]["DeleteCode"].ToString() : "";
            Customizing = drUser[0]["Customizing"] != DBNull.Value ? drUser[0]["Customizing"].ToString() : "";//경북대병원
            CommonUtill.LogFile("UserSync", Global.clientSetting.companyName+"/외부DB 사용자 동기화 : 사용함");

            
            string gubun = ((int)LINKCOLUMN_GUBUN.USER_db).ToString();
            #region List<Column> columns 만들기
            List<ERPColumn> aColumns = new List<ERPColumn>();
            aColumns = Global.linkDBbiz.MakeLinkColumns(gubun);

            if (aColumns.Count == 0)
            {
                bLinkDBUserTimer = false;
                return;
            }
            #endregion

            ERPDBInfo erpDBInfo = new ERPDBInfo();
            ERPUserColumnCheck erpUsercolumnChk = Global.linkDBbiz.CheckUserColumn(aColumns, InsertCode, DeleteCode, Customizing);
            erpDBInfo = Global.linkDBbiz.GetErpDBInfo(drUser[0]);
            SyncErpUser(erpDBInfo, aColumns, erpUsercolumnChk);

            bLinkDBUserTimer = false;
        }
        
        private bool SyncErpUser_SaveSendNew(ERPData erpdata, ERPUserColumnCheck erpUsercolumnChk)
        {
            //DB는 삭제하지 않음
            string filename = "UserSync";
            
            DataTable dtUserDevice = new DataTable();

            dtUserDevice = Global.userbiz.SelectCheckDeviceAfterSaveUser(erpdata.digetUser, erpdata.UserGroup);
            
            try
            {
                //if (!Global.clientSetting.companyName.Contains("순천향"))
                //{
                    CommonUtill.LogFile(filename, erpdata.SyncCheckData + "/" + erpdata.digetUser.userID
                                    + " / " + erpdata.UserGroup
                                    + " / 장치에 추가 : " + dtUserDevice.Select("chk=1").Length.ToString() + " 건"
                                    + " / 장치에 삭제 : " + dtUserDevice.Select("chk=0").Length.ToString() + " 건");
                //}
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile(filename, erpdata.SyncCheckData + "/" + erpdata.digetUser.userID
                                + " / " + erpdata.UserGroup
                                + " /  건수 표시 오류 " + ex.Message);
            }
            //장치에 사용자 전송
            int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
            ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
            if (oldMaxWorkingThreads < 1000)
            {
                ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
            }

            foreach (DataRow dtrow in dtUserDevice.Rows)
            {
                SendUserData senduserdata = new SendUserData();
                senduserdata.deviceDataRow = dtrow;
                erpdata.digetUser.isTransfer = (bool)dtrow["cmssend"];//주장치 다 연결되어 있음
                senduserdata.erpData = erpdata;
                senduserdata.erpUsercolumnCheck = erpUsercolumnChk;
                ThreadPool.QueueUserWorkItem(SendUserProcNew, senduserdata);
                //bool tempresult = SendUserProc(senduserdata);
                //if (!tempresult)
                //    bSendResult = false;
            }
            dtUserDevice.Dispose();
            return true;
        }
        private void SendUserProcNew(object obj)
        {

            bool bSendResult = true;
            SendUserData data = (SendUserData)obj;
            DataRow dtrow = data.deviceDataRow;
            ERPUserColumnCheck erpUsercolumnChk = data.erpUsercolumnCheck;
            ERPData erpdata = data.erpData;
            string filename = "UserSync";
            //연결된 장치에 체크표시됨
            byte[] temp = null;
            bool tempresult = false;
            EModel devicemodel = (EModel)dtrow["deviceModel"];
            //CommonUtill.LogFile(filename, "장치아이디=" + dtrow["deviceID"].ToString() + " userID : " + erpdata.digetUser.userID);
            
            #region 일반 동기화
            if (Convert.ToBoolean(dtrow["chk"]))
            {
                if (erpdata.senddevice)
                {
                    temp = DigetSDK.RegUserSD((int)dtrow["deviceID"], (EModel)Convert.ToByte(dtrow["deviceModel"]), false, 0, erpdata.digetUser);
                    //연결안된 장치는 timesync에 넣고 true 처리. 연결 붙으면 처리됨.
                    tempresult = SendUserPacket((int)dtrow["deviceID"], erpdata.digetUser.userID, EUserType.USER, temp, SyncAction.add, devicemodel);
                    if (tempresult == false)
                        bSendResult = false;
                }
            }
            else
            {
                if (erpdata.senddevice)
                {
                    temp = DigetSDK.DelUser((int)dtrow["deviceID"], (EModel)Convert.ToByte(dtrow["deviceModel"]), false, 0, erpdata.digetUser.userID);
                    if (temp == null || temp.Length == 0)
                    {
                        CommonUtill.LogFile("TimeSync", "SyncErpUser deluser packet생성오류: " + dtrow["deviceID"].ToString() + " / " + erpdata.digetUser.userID);
                    }
                    tempresult = SendUserPacket((int)dtrow["deviceID"], erpdata.digetUser.userID, EUserType.USER, temp, SyncAction.delete, devicemodel);
                    if (tempresult == false)
                        bSendResult = false;
                }
            }
            #endregion
            
            //return bSendResult;
        }
        

        

        #region //JSon 파서
        public class JSONParser
        {
            private JsonTextParser parser;
            private JsonObjectCollection col;

            public JSONParser(string strData)
            {
                parser = new JsonTextParser();
                col = (JsonObjectCollection)parser.Parse(strData);
            }
            /**

            * (확장)JsonObjectCollection.GetStringValue(string name)
            * 
            * param name: 찾을 엘리먼트의 이름
            * return: 엘리먼트의 값
            * 
            */

            public string GetStringValue(string name)
            {
                try
                {

                    return (string)col[name].GetValue();
                }

                catch
                {
                    return null;
                }
            }


            /**
             * (확장)JsonObjectCollection.GetStringArrayValue(string name)
             * 
             * param name: 찾을 엘리먼트의 이름
             * return: 엘리먼트의 배열값
             * 
             */

            public string[] GetStringArrayValue(string name)
            {
                try
                {

                    JsonArrayCollection items = (JsonArrayCollection)col[name];

                    string[] item = new string[items.Count];

                    for (int count = 0; count < items.Count; count++)
                        item[count] = ((JsonStringValue)items[count]).Value;


                    if (item.Length == 0)
                    {
                        return null;
                    }
                    else
                    {
                        return item;
                    }
                }
                catch
                {
                    return null;
                }
            }

            /**
             * (확장)JsonObjectCollection.Remove(string name)
             * 
             * param name: 삭제할 엘리먼트의 이름
             * 
             */

            public void Remove(string name)
            {

                try
                {
                    JsonObject obj = col[name];
                    col.Remove(obj);
                }

                catch
                {

                }
            }
        }
        #endregion
        
        
        private void AutoDeleteUser(string Customizing)//사용안함
        {
            //사용자종료기간 만료 시 리더기에서 삭제, db 삭제, 인증결과 제외
            DataTable dtUser = Global.userbiz.SelectUserAllValidTimeDT(EUserType.USER, DateTime.Now);
//            DataTable dtDevice = Global.devicebiz.SelectDeviceMMList();
            int cnt = 0;
            if (dtUser.Rows.Count == 0)
            {
                CommonUtill.LogFile("UserSync", "AutoDeleteUser : 기간종료 사용자 없음");
                //CommonUtill.LogFile("DelUser", "AutoDeleteUser : 기간종료 사용자 없음");
            }
            else
                CommonUtill.LogFile("UserSync", "AutoDeleteUser : 기간종료 사용자 " + dtUser.Rows.Count.ToString() + "명");
            //CommonUtill.LogFile("DelUser", "AutoDeleteUser : 기간종료 사용자 " + dtUser.Rows.Count.ToString() + "명");

            //장치에 사용자 전송
            //ThreadPool.SetMaxThreads(50, 50);
            bool bResult = true;
            foreach (DataRow urow in dtUser.Rows)
            {
                DataTable dtUserDevice = Global.userbiz.SelectUserTabDeviceCMSList(urow["userID"].ToString());
                CommonUtill.LogFile("UserSync", "AutoDeleteUser : 기간종료 사용자 " + urow["userID"].ToString());
                //CommonUtill.LogFile("DelUser", "AutoDeleteUser : 기간종료 사용자 " + urow["userID"].ToString());
                foreach (DataRow dtdrow in dtUserDevice.Rows)
                {
                    if (!Convert.ToBoolean(dtdrow["chk"].ToString()))
                        continue;
                    //if (bLinkDBUserTimer)
                    //{
                    //    return;
                    //}
                    SendUserData senduserdata = new SendUserData();
                    senduserdata.deviceDataRow = dtdrow;
                    senduserdata.erpData = new ERPData();
                    senduserdata.erpData.digetUser = new DIGET_USERINFO_EX();
                    senduserdata.erpData.digetUser.userID = urow["userID"].ToString();
                    senduserdata.erpData.digetUser.userName = urow["userName"].ToString();
                    senduserdata.erpData.digetUser.userNumber = urow["userNumber"].ToString();
                    bool tempresult = SendDeleteUserProc(senduserdata);
                    if (!tempresult)
                        bResult = false;
                    //ThreadPool.QueueUserWorkItem(SendDeleteUserProc, senduserdata);
                }
                if (bResult)
                {
                    Global.userbiz.DeleteUser(urow["userID"].ToString(), Customizing);
                    CommonUtill.LogFile("UserSync", "AutoDeleteUser DB삭제 : " + urow["userID"].ToString() + " / " + urow["userNumber"].ToString()
                                + " / " + urow["userName"].ToString());
                    //CommonUtill.LogFile("DelUser", "AutoDeleteUser DB삭제 : " + urow["userID"].ToString() + " / " + urow["userNumber"].ToString()
                    //            + " / " + urow["userName"].ToString());
                }
            }
        }
        protected class DelMultiUser
        {
            public EModel model = EModel.MBIO3000;
            public int deviceID = 0;
            public List<string> userids = new List<string>();

            public DelMultiUser(EModel eModel,int did)
            {
                model = eModel;
                deviceID = did;
            }
        }
        

        private bool SendDeleteUserProc(object obj)
        {
            SendUserData senduserdata = (SendUserData)obj;
            string userid =   senduserdata.erpData.digetUser.userID ;
            string userNumber =   senduserdata.erpData.digetUser.userNumber ;
            string userName =   senduserdata.erpData.digetUser.userName ;
            DataRow drow = senduserdata.deviceDataRow;

            CommonUtill.LogFile("UserSync", "리더기 삭제 전송: " + drow["deviceID"].ToString() + " / " + userid + " / " + userNumber
                            + " / " + userName);
            //CommonUtill.LogFile("DelUser", "리더기 삭제 전송: " + drow["deviceID"].ToString()+" / "+userid + " / " + userNumber
            //                + " / " + userName );
            
            //모든리더기
            //Global.userbiz.DeleteUserInDevice((int)drow["deviceID"], userid);
            byte[] temp = DigetSDK.DelUser((int)drow["deviceID"], (EModel)Convert.ToByte(drow["deviceModel"]), false, 0, userid);
            if (temp == null || temp.Length == 0)
            {
                CommonUtill.LogFile("TimeSync", "AutoDeleteUser : " + drow["deviceID"].ToString() + " / " + userid);
            }
            bool tempresult = SendUserPacket((int)drow["deviceID"], userid, EUserType.USER, temp, SyncAction.delete, (EModel)drow["deviceModel"]);
            return tempresult;
        }

        private void SyncErpUser(ERPDBInfo erpDBInfo, List<ERPColumn> aColumns, ERPUserColumnCheck erpUsercolumnChk)
        {
            try
            {
                //외부DB의 User를 가져와서 저장
                DataTable dtLinkDBUser = Global.linkDBbiz.GetErpDBUser(erpDBInfo, aColumns, erpUsercolumnChk);
                if (dtLinkDBUser.Rows.Count == 0)
                {
                    return;
                }

                int resultCount = 0;

                foreach (DataRow row in dtLinkDBUser.Rows)
                {
                    #region//부산백병원은 사번이 아이디가 됨. 사번에 영문이 들어가면 안됨
                    if (erpUsercolumnChk.Customizing == "부산백병원")
                    {
                        try
                        {
                            double dd = Convert.ToInt64(row["inout_no"].ToString());
                        }
                        catch
                        {
                            continue;
                        }
                    }
                    #endregion
                    //ERPColumn : Value 만들기
                    ERPData erpdata = null;
                    try
                    {
                        erpdata = Global.linkDBbiz.MakeErpData(aColumns, row, erpUsercolumnChk, Customizing);
                    }
                    catch
                    {
                        continue;
                    }
                    if (erpUsercolumnChk.Customizing != "부산백병원") //부산백병원은 사번과 똑같이 만든다
                    {
                        if (!erpUsercolumnChk.loadID)
                        {
                            #region //사번이 있는지 체크해서 있으면 해당 ID를 가져와야 업데이트가 됨, 없으면 new ID 생성

                            string userID = "";
                            if (erpUsercolumnChk.Customizing == "유비벨록스")
                            {
                                if (!String.IsNullOrEmpty(erpdata.digetUser.memo))
                                {
                                    userID = Global.userbiz.SelectUserIDbyCard(erpdata.digetUser.userCardNo1, erpdata.digetUser.memo);
                                    if (userID == "추가")
                                        userID = "";
                                    else if (userID == "무시")
                                        continue;
                                }
                                else
                                    continue;
                            }
                            else
                            {
                                //사번으로 아이디 찾기
                                userID = Global.userbiz.GetUserIDbyUserNumber(erpdata.digetUser.userNumber);
                            }
                            erpdata.digetUser.userID = userID;
                            if (userID == "")
                            {
                                string newID = "";
                                newID = Global.userbiz.GetMaxUserID(Customizing).ToString().PadLeft(Define.USERID_SIZE, '0');

                                erpdata.digetUser.userID = newID;
                            }
                            else
                            {
                                CommonUtill.LogFile("UserSync", erpdata.digetUser.userNumber + " 사번검색됨 userID = " + erpdata.digetUser.userID);
                            }
                            #endregion
                        }
                    }

                    #region tb_User에 추가,수정 또는 삭제(주석)
                    //int result = 0;
                    // //추가던지 삭제던지 db에는 update를 한다.(스케줄종료기간때문에)
                    ////변경체크값이 추가면 Insert 또는 Update
                    ////기존 아이디가 있으면 덮어씌우고, 없으면 insert.. 
                    //result = Global.userbiz.SaveUserbySync(erpdata.digetUser);
                    ////result = Global.userbiz.InsertUser(erpdata.digetUser, false);
                    //if (result > 0)
                    //{
                    //    CommonUtill.LogFile("UserSync", "DB추가 성공 : " + erpdata.digetUser.userID + " / " + erpdata.digetUser.userNumber
                    //        + " / " + erpdata.digetUser.userName
                    //        + " / " + erpdata.UserGroup
                    //        + " / " + Utill.ConvertByteArrayToHexString(erpdata.digetUser.userCardNo1)
                    //        + " / 종료일 " + erpdata.digetUser.validTimeEnd.ToString("yyyy-MM-dd HH:mm:ss")
                    //        );
                    //}
                    //else
                    //{
                    //    CommonUtill.LogFile("UserSync", "DB추가 실패 : " + erpdata.digetUser.userID + " / " + erpdata.digetUser.userNumber
                    //        + " / " + erpdata.digetUser.userName
                    //        + " / " + erpdata.UserGroup
                    //        + " / " + Utill.ConvertByteArrayToHexString(erpdata.digetUser.userCardNo1));
                    //    continue;
                    //}
                    
                    //try
                    //{
                    //    resultCount += result;

                    //}
                    //catch (Exception ex)
                    //{
                    //    CommonUtill.LogFile("UserSync", "DB저장 실패 : " + erpdata.digetUser.userID + " / " + erpdata.digetUser.userNumber
                    //            + " / " + erpdata.digetUser.userName
                    //            + " / " + erpdata.UserGroup
                    //         + " / " + Utill.ConvertByteArrayToHexString(erpdata.digetUser.userCardNo1) + " " + ex.Message);
                    //}
                    #endregion

                    //사용자그룹이 있으면 연결된 장치에 전송, 
                    //사용자그룹이 없으면 전체 장치에 전송 안됨
//                    DataTable dtUserDevice = Global.linkDBbiz.GetUserDevice(erpdata.digetUser.userID, erpdata.UserGroup, erpdata.SyncCheckData, erpUsercolumnChk);
                    DataTable dtUserDevice = Global.userbiz.SelectCheckDeviceAfterSaveUser(erpdata.digetUser,erpdata.UserGroup);
                    try
                    {
                        CommonUtill.LogFile("UserSync", erpdata.SyncCheckData + "/" + erpdata.digetUser.userID
                                        + " / " + erpdata.UserGroup
                                        + " / 연결된 장치 : " + dtUserDevice.Select("chk=1").Length.ToString() + " 건");
                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("UserSync", erpdata.SyncCheckData + "/" + erpdata.digetUser.userID
                                        + " / " + erpdata.UserGroup
                                        + " / 연결된 장치 : 건수 표시 오류 " + ex.Message);
                    }
                    long sunbun = 0;
                    if (erpUsercolumnChk.bIndex)
                        sunbun = Convert.ToInt64(row[erpUsercolumnChk.Indexcolumn].ToString());
                    bool bSendResult = true; //모두 성공하면 true
                    erpdata.senddevice = true;
                    if (erpUsercolumnChk.bResult)
                    {
                        Global.linkDBbiz.ResultErpDBUser(erpDBInfo, erpdata.digetUser.userID, erpdata.digetUser.userNumber, sunbun, erpUsercolumnChk, "P", erpdata.keyWhereQuery);     //" = 'P'"; 진행중                        
                    }
                    //장치에 사용자 전송
                    int oldMaxWorkingThreads, oldMaxCompletionPortThreads;
                    ThreadPool.GetMaxThreads(out oldMaxWorkingThreads, out oldMaxCompletionPortThreads);
                    if (oldMaxWorkingThreads < 1000)
                    {
                        ThreadPool.SetMaxThreads(1000, oldMaxCompletionPortThreads);
                    }

                    foreach (DataRow dtrow in dtUserDevice.Rows)
                    {
                        SendUserData senduserdata = new SendUserData();
                        senduserdata.deviceDataRow = dtrow;
                        senduserdata.erpData = erpdata;
                        senduserdata.erpUsercolumnCheck = erpUsercolumnChk;
                        ThreadPool.QueueUserWorkItem(SendUserProcNew, senduserdata);
                        //bool tempresult = SendUserProc(senduserdata);
                        //if (!tempresult)
                        //    bSendResult = false;
                    }
                    dtUserDevice.Dispose();
                    //결과값을 외부DB에 저장, 성공 시resultData , 실패시 N
                    if (erpUsercolumnChk.bResult)
                    {
                        Global.linkDBbiz.ResultErpDBUser(erpDBInfo, erpdata.digetUser.userID, erpdata.digetUser.userNumber, sunbun, erpUsercolumnChk
                            , (bSendResult ? erpUsercolumnChk.resultData : "N"), erpdata.keyWhereQuery);
                    }
                    //if (erpUsercolumnChk.Customizing == "부산백병원")
                    //    Thread.Sleep(1000); //리더기에서 등록 처리하는 시간
                }//foreach (DataRow row in dt.Rows)
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", "SyncErpUser 오류 " + ex.Message + " " + ex.StackTrace);
                // throw ex;
            }
            finally
            {
                //CommonUtill.LogFile("UserSync", "외부DB 사용자 동기화 완료");
            }
        }
        
        public class SendUserData
        {
            public DataRow deviceDataRow { get; set; }
            public ERPUserColumnCheck erpUsercolumnCheck { get; set; }
            public ERPData erpData { get; set; }
            public CancellationTokenSource cts { get; set; }
            public CancellationToken token { get; set; }
            public ManualResetEvent sendReset { get; set; }
            public int totalUserCount = 0;
            public int currentUserCount = 0;
        }
        private bool SendUserPacket(int deviceID, string userID, EUserType userType , byte[] packet, SyncAction syncMode, EModel devicemodel)
        {
            bool bSend = false; //tb_timesync 또는 tb_timesyncSHF 에 넣으면 true로 변경한다
            //외부DB사용자동기화에서 사용
            //무조건 tb_timesyncshf에 넣고, shfdummy에서 성공시 result=T를 업데이트 함.
            //왜냐하면 session에 send를 했을때 SHFdummy가 순차적으로 실행되므로 중간에 서버가 종료되면 send된 패킷이 처리가 안되고 사라져버린다.
            DIGET_TIMESYNC timesync = new DIGET_TIMESYNC();
            //if (devicemodel.ToString().ToUpper().Contains("SHF"))
            //{
                timesync = new DIGET_TIMESYNC();
                timesync.timeSyncID = 0;
                timesync.timeSyncdate = DateTime.Now;
                timesync.deviceID = deviceID;
                timesync.userID = userID;
                timesync.timeSyncType = DigetServer.setting.autoSyncType;
                timesync.userType = userType;
                if (syncMode == SyncAction.add)
                {
                    timesync.actionType = SyncAction.add;
                }
                else if (syncMode == SyncAction.delete)
                {
                    timesync.actionType = SyncAction.delete;
                }
                timesync.tryTime = DateTime.Now;
                timesync.packetData = packet;
                //timesync.isTransfer = isTransfer;

                if (devicemodel.ToString().ToUpper().Contains("SHF"))
                {
                    if (Global.syncbiz.InsertTimeSyncSHF(timesync) > 0)
                        bSend = true;
                }
                else
                {
                    if (Global.syncbiz.InsertTimeSync(timesync) > 0)//180124 무조건 timesync에 넣도록 수정함
                        bSend = true;
                }
                
                try
                {
                    //180207 mslim 수정 : timesync에 넣으니까 안보내도 됨
                    //List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true && r.LocalEndPoint.Port == Global.SendPort).ToList();
                    ////CommonUtill.LogFile(filename, "장치 전송 SendUserPacket : deviceSessionList count = " + deviceSessionList.Count.ToString());
                    //foreach (var item in deviceSessionList)
                    //{
                    //    if (item.DeviceID == deviceID)
                    //    {
                    //        item.Send(packet, 0, packet.Length);
                    //        bSend = true;
                    //        break;
                    //    }
                    //}
                    
                }
                catch (Exception ex)
                {
                   
                }
                finally
                {
                    //Monitor.Exit(syncRoot);
                }
            
            return bSend;
        }

        private void deviceTimer_Elapsed(Object sender, System.Timers.ElapsedEventArgs e)
        {
            if (Monitor.TryEnter(syncRoot))
            {
                try
                {
                    DataTable dtChange = Global.linkDBbiz.SelectHealthCheckChange();
                    foreach (DataRow row in dtChange.Rows)
                    {
                        Global.linkDBbiz.SendDeviceHealthCheck(row["fngprRecogMchtlID"].ToString().PadLeft(8, '0'), row["fngprRecogMchtlStusDstcd"].ToString(), row["abnmlStusMsg"].ToString());
                    }
                    //int sesscnt = GetAllSessions().Count();
                    //CommonUtill.LogFile("Session", "Count = "+sesscnt.ToString());

                    List<SHSession> clientSessionList = GetAllSessions().Where(r => r.IsDevice == false && r.Model == 0).ToList();
                    List<SHSession> deviceSessionList = GetAllSessions().Where(r => r.IsDevice == true).ToList();

                    #region 연결된 단말기 정보 보내기
                    Dictionary<int, SHSession> sessionDic = new Dictionary<int, SHSession>();

                    foreach (var item in deviceSessionList)
                    {
                        if (!sessionDic.ContainsKey(item.DeviceID))
                        {
                            sessionDic.Add(item.DeviceID, item);
                        }

                        lock (SessionClosedDeviceDic)
                        {
                            if (SessionClosedDeviceDic.ContainsKey(item.DeviceID))
                            {
                                SessionClosedDeviceDic.Remove(item.DeviceID);
                            }
                        }
                    }

                    List<byte> body = new List<byte>();
                    body.AddRange(Utill.ConvertIntTo2ByteArray(sessionDic.Count));
                    foreach (var item in sessionDic)
                    {
                        body.AddRange(Utill.ConvertIntTo4ByteArray(item.Value.DeviceID));
                        body.Add(Convert.ToByte(item.Value.Model));
                        body.AddRange(Utill.ConvertIPToByteArray(item.Value.RemoteEndPoint.Address.ToString()));
                        body.Add(Convert.ToByte(item.Value.CustomType));
                    }

                    byte[] btemp = PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SC_CONNECT_DEVICE
                                       , setting.tcpEncryptUse
                                       , 0
                                       , body.ToArray());

                    foreach (var item in clientSessionList)
                    {
                        bool result = item.TrySend(btemp, 0, btemp.Length);
                        if (!result)
                        {
                            //클라이언트 닫으면 실패남
                            //CommonUtill.LogFile("SendFail", "TCP_SC_CONNECT_DEVICE Client 송신실패-DigetServer Restart");
                            //System.Windows.Forms.Application.Restart();
                        }
                    }
                    #endregion

                    #region 연결 끊김 통보
                    lock (SessionClosedDeviceDic)
                    {
                        foreach (var item in SessionClosedDeviceDic)
                        {
                            DIGET_ACCESS verify = new DIGET_ACCESS();
                            verify.accessDate = DateTime.Now;
                            verify.deviceID = item.Key;
                            verify.EModel = EModel.SW;
                            verify.accessDate = DateTime.Now;
                            verify.userType = (int)EUserType.SERVER;
                            verify.userID = "0000000000000000";
                            verify.userName = string.Empty;
                            verify.authEstimate = EAuthEstimate.Reder;
                            verify.result = (byte)EResult.SUCCESS;
                            verify.authMethod = EAuthMethod.NONE;
                            verify.authMode = EAuthMode.DEVICE_DISCONNECT;
                            verify.AuthMode1 = EMealType.None;
                            verify.foodPrice = 0;
                            verify.rfidData = new byte[Define.RFID_SIZE];
                            verify.faceSize = 0;

                            //인증기록 DB 저장
                            int accessID = Global.livebiz.InsertHistory(item.Key, string.Empty, verify);

                            byte[] verifyData = DigetSDK.VerifySC(item.Key, EModel.SW, setting.tcpEncryptUse, 0, verify);

                            List<byte> rcbody = new List<byte>();
                            rcbody.Add((byte)EAlarm.EVENT_DEVICE_DISCONNECT);
                            rcbody.AddRange(new byte[Define.MAC_SIZE]);

                            byte[] disconnectAlarmData = PacketParse.Packing((byte)FPCommand.TCP_SD_FIRSTALARM_RES
                                , setting.tcpEncryptUse
                                , (int)item.Value
                                , item.Key
                                , 0
                                , rcbody.ToArray());

                            foreach (SHSession clientsession in GetAllSessions().Where(r => r.IsDevice == false && r.Model == 0).ToList())
                            {
                                if (verifyData != null)
                                {
                                    bool result = clientsession.TrySend(verifyData, 0, verifyData.Length);
                                    if(!result)
                                        CommonUtill.LogFile("SendFail", "연결끊김 Verify : Client 송신실패");

                                }
                                clientsession.TrySend(disconnectAlarmData, 0, disconnectAlarmData.Length);
                            }
                        }

                        SessionClosedDeviceDic.Clear();
                    }
                    #endregion
                
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Monitor.Exit(syncRoot);
                }
            }

        }

        /// <summary>
        /// 서버 멈출 때 오버라이트 함수
        /// </summary>
        protected override void OnStopped()
        {
            //서버를 정상종료할 때
            CommonUtill.LogFile("Server", "DigetServer OnStopped");
            if (this.Config.Mode == SocketMode.Tcp)
            {
                if (syncTimer != null)
                {
                    syncTimer.Dispose();
                    syncTimer = null;
                }

                if (deviceTimer != null)
                {
                    deviceTimer.Dispose();
                    deviceTimer = null;
                }
                if (deviceClearTimeSettingTimer != null)
                {
                    deviceClearTimeSettingTimer.Stop();
                    deviceClearTimeSettingTimer.Dispose();
                    deviceClearTimeSettingTimer = null;
                    CommonUtill.LogFile("Server", "DigetServer OnStopped : deviceClearTimeSettingTimer 종료");
                }
                if (SetClearUserSettingBatchTimer != null)
                {
                    SetClearUserSettingBatchTimer.Stop();
                    SetClearUserSettingBatchTimer.Dispose();
                    SetClearUserSettingBatchTimer = null;
                    CommonUtill.LogFile("Server", "DigetServer OnStopped : SetClearUserSettingTimer 종료");
                }
                if (UserKBTimer != null)
                {
                    UserKBTimer.Stop();
                    UserKBTimer.Dispose();
                    UserKBTimer = null;
                    CommonUtill.LogFile("Server", "DigetServer OnStopped : UserKBTimer 종료");
                }

                //if (workTimer != null)
                //{
                //    workTimer.Dispose();
                //    workTimer = null;
                //}
                //if (LinkDBUserTimer != null)
                //{
                //    LinkDBUserTimer.Stop();
                //    LinkDBUserTimer.Dispose();
                //    LinkDBUserTimer = null;
                //    CommonUtill.LogFile("Server", "DigetServer OnStopped : LinkDBUserTimer 종료");
                //}
                //if (DBBackupTimer != null)
                //{
                //    DBBackupTimer.Stop();
                //    DBBackupTimer.Dispose();
                //    DBBackupTimer = null;
                //    CommonUtill.LogFile("DBBackup", "DigetServer OnStopped : DBBackupTimer 종료");
                //}
                //if (AutoDeleteUserTimer != null)
                //{
                //    AutoDeleteUserTimer.Stop();
                //    AutoDeleteUserTimer.Dispose();
                //    AutoDeleteUserTimer = null;
                //    CommonUtill.LogFile("UserSync", "DigetServer OnStopped : AutoDeleteUserTimer 종료");
                //    //CommonUtill.LogFile("DelUser", "DigetServer OnStopped : AutoDeleteUserTimer 종료");
                //}
                //if (AutoFoodTimer != null)
                //{
                //    AutoFoodTimer.Stop();
                //    AutoFoodTimer.Dispose();
                //    AutoFoodTimer = null;
                //}
                //if (AutoWorkTempKICTimer != null)
                //{
                //    AutoWorkTempKICTimer.Stop();
                //    AutoWorkTempKICTimer.Dispose();
                //    AutoWorkTempKICTimer = null;
                //}
                foreach (var item in GetAllSessions().Where(r => r.IsDevice == false && r.Model == 0))
                {
                    byte[] buf = PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SC_SERVER_CLOSE, setting.tcpEncryptUse, item.ClientID);
                    item.TrySend(buf, 0, buf.Length);
                }

            }


            base.OnStopped();
        }

        
    }

    public static class PerformanceInfo
    {
        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetPerformanceInfo([Out] out PerformanceInformation PerformanceInformation, [In] int Size);

        [StructLayout(LayoutKind.Sequential)]
        public struct PerformanceInformation
        {
            public int Size;
            public IntPtr CommitTotal;
            public IntPtr CommitLimit;
            public IntPtr CommitPeak;
            public IntPtr PhysicalTotal;
            public IntPtr PhysicalAvailable;
            public IntPtr SystemCache;
            public IntPtr KernelTotal;
            public IntPtr KernelPaged;
            public IntPtr KernelNonPaged;
            public IntPtr PageSize;
            public int HandlesCount;
            public int ProcessCount;
            public int ThreadCount;
        }

        public static Int64 GetPhysicalAvailableMemoryInMiB()
        {
            try
            {
                PerformanceInformation pi = new PerformanceInformation();
                if (GetPerformanceInfo(out pi, Marshal.SizeOf(pi)))
                {
                    return Convert.ToInt64((pi.PhysicalAvailable.ToInt64() * pi.PageSize.ToInt64() / 1048576));
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public static Int64 GetTotalMemoryInMiB()
        {
            try
            {
                PerformanceInformation pi = new PerformanceInformation();
                if (GetPerformanceInfo(out pi, Marshal.SizeOf(pi)))
                {
                    return Convert.ToInt64((pi.PhysicalTotal.ToInt64() * pi.PageSize.ToInt64() / 1048576));
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}
