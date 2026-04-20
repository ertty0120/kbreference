/*=========================================================================================
'   Author :  Bella
'
'   Company:  SHSystem
'
'   Date   :  November 1, 2015
'   
'   Comment:  사용자, 장치&사용자동기화 DB관리 클래스
'=========================================================================================*/

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Shsystem;
using Shsystem.DigetClass;
using System.Text;
using System.Linq;
using System.Net;
using System.Threading;
using System.Net.Json;

namespace Common.Biz
{
    public class userBiz : BizCommon
    {

        public userBiz(string server, string uid, string pwd, string catalog)
            : base(server, uid, pwd, catalog) 
        {
            
        }

        protected override void OnDBNotify(BizCommon.InfoEventArgs e)
        {
            base.OnDBNotify(e);
        }

        #region 사용자정보
        public string GetUserIDbyUserNumber(string userNumber)
        {
            #region //사번이 있는지 체크해서 있으면 해당 ID를 가져와야 업데이트가 됨, 없으면 new ID 생성
            string userID = "";
            DataTable dtUserID = SelectUserDTByKeyword(userNumber, KEYWORDTYPE.UserNum);
            if (dtUserID.Rows.Count > 0)
            {
                //CommonUtill.LogFile("ChkUserNumber", userNumber + " 사번검색됨 cnt = " + dtUserID.Rows.Count.ToString());

                foreach (DataRow temprow in dtUserID.Rows)
                {
                    if (temprow["userNumber"] != DBNull.Value && temprow["userNumber"].ToString() == userNumber)
                    {
                        userID = temprow["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
                        //CommonUtill.LogFile("ChkUserNumber", userNumber + " 사번검색됨 userid = " + userID);
                        break;
                    }
                }
            }
            dtUserID.Dispose();
            #endregion
            return userID;
        }
        public string GetUserNumberbyUserID(string userID)
        {
            string userNumber = "";
            DataTable dtUserID = SelectUserDTByKeyword(userID, KEYWORDTYPE.UserID);
            if (dtUserID.Rows.Count > 0)
            {
                userNumber = dtUserID.Rows[0]["userNumber"].ToString();
            }
            dtUserID.Dispose();
            return userNumber;
        }
        public string GetUserNumberbyUserID_ECOPROGEM(string userID)
        {
            #region //아이디가 있는지 체크해서 있으면 해당 사번을 가져옴
            string userNumber = "";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TELNUMBER_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;

            userNumber = (string)ExecuteScalar(cmd);
            #endregion
            return userNumber;
        }
        public int CheckUserLoginMobile(string loginID, string loginPW, bool clientEncrpyt)
        {
            //if (clientEncrpyt)
            //    loginPW = Encrypt.AES_packet_dec_str(loginPW);

            int count = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_COUNT_SELECT";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = loginPW;

            count = (int)ExecuteScalar(cmd);
            return count;
        }

        public int CheckUserLoginSW(string loginID, string loginPW, bool dbencrpy)
        {
            if (dbencrpy && loginPW.Trim().Length > 0)
                loginPW = Encrypt.AES_packet_enc_str(loginPW);

            int count = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_COUNT_SELECT";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = loginPW;

            count = (int)ExecuteScalar(cmd);
            return count;
        }

        public int CheckUserAuthSW(string userid, int loginAuthID)
        {
            int count = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_AUTH_CHK_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = loginAuthID;

            count = (int)ExecuteScalar(cmd);
            return count;
        }

        public bool ChkUserProgramAdmin()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ADMIN_CHECK_SELECT";
            bool ret = (bool)ExecuteScalar(cmd);

            return ret;
        }

        //public bool CheckRFOverlap(byte[] userCard, string userid)
        //{
        //    if (userCard == null || userCard.Length == 0 || Utill.IsEmptyArray( userCard))
        //        return false;
        //    bool ret = false;
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "SP_RF_OVERLAP_CHECK_SELECT";//사용자 카드만 체크함
        //    cmd.Parameters.Add("@userCard", SqlDbType.VarBinary).Value = userCard;
        //    cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid;

        //    ret = (bool)ExecuteScalar(cmd);
        //    return ret;
        //}


        public int SelectUserCountByKeyword(string Keyword, KEYWORDTYPE type)
        {
            int count = 0;
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@userCardNo", SqlDbType.Binary).Value = DBNull.Value;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;


            switch (type)
            {
                case KEYWORDTYPE.UserID:
                    cmd.Parameters.RemoveAt("@userID");
                    cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = Keyword.PadLeft(Define.USERID_SIZE, '0');
                    break;

                case KEYWORDTYPE.UserName:
                    cmd.Parameters.RemoveAt("@userName");
                    cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserNum:
                    cmd.Parameters.RemoveAt("@userNumber");
                    cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserDepartment:
                    cmd.Parameters.RemoveAt("@departmentID");
                    cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserPosition:
                    cmd.Parameters.RemoveAt("@positionID");
                    cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.loginAuthID:
                    cmd.Parameters.RemoveAt("@loginAuthID");
                    cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.authMethod:
                    cmd.Parameters.RemoveAt("@authMethod");
                    cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserGroup:
                    cmd.Parameters.RemoveAt("@userGroupID");
                    cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = Keyword;
                    break;
            }

            dt = ExecuteAdapterDt(cmd);

            if (dt != null)
                count = dt.Rows.Count;

            return count;
        }
        public int SelectUserPWCountByKeyword(string loginPW, bool dbencrpy)
        {
            //if (dbencrpy && loginPW.Trim().Length > 0)
            //    loginPW = Encrypt.AES_packet_enc_str(loginPW);
            int count = 0;
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userCardNo", SqlDbType.Binary).Value = DBNull.Value;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = loginPW;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);

            if (dt != null)
                count = dt.Rows.Count;

            return count;
        }
        public int SelectUserRFCountByKeyword(byte[] Data)
        {
            int count = 0;
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@userCardNo", SqlDbType.Binary).Value = Data;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;


            dt = ExecuteAdapterDt(cmd);

            if (dt != null)
                count = dt.Rows.Count;

            return count;
        }
        public string GetUserTypeName(string mcode, int code)
        {
            string result = code.ToString();
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DETAIL_COMBO_SELECT";
            cmd.Parameters.Add("@mcode", SqlDbType.NVarChar).Value = mcode;
            cmd.Parameters.Add("@gcode1", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@gcode2", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@gcode3", SqlDbType.NVarChar).Value = "";

            dt = ExecuteAdapterDt(cmd);
            if (dt.Rows.Count > 0)
            {
                DataRow[] dr = dt.Select("code=" + code);
                if (dr.Length > 0)
                {
                    result = dr[0]["name"].ToString();
                }
            }
            return result;
        }

        public DataTable SelectUserDTByKeyword(string Keyword, KEYWORDTYPE type)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;

            switch (type)
            {
                case KEYWORDTYPE.UserID:
                    cmd.Parameters.RemoveAt("@userID");
                    cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = Keyword.PadLeft(Define.USERID_SIZE, '0');
                    break;

                case KEYWORDTYPE.UserName:
                    cmd.Parameters.RemoveAt("@userName");
                    cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserNum:
                    cmd.Parameters.RemoveAt("@userNumber");
                    cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserDepartment:
                    cmd.Parameters.RemoveAt("@departmentID");
                    cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserPosition:
                    cmd.Parameters.RemoveAt("@positionID");
                    cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.loginAuthID:
                    cmd.Parameters.RemoveAt("@loginAuthID");
                    cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.authMethod:
                    cmd.Parameters.RemoveAt("@authMethod");
                    cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserGroup:
                    cmd.Parameters.RemoveAt("@userGroupID");
                    cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = Keyword;
                    break;
            }

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public string SelectUserIDbyCard(byte[] card, string memo)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CARD_SELECT";
            cmd.Parameters.Add("@card", SqlDbType.VarBinary).Value = @card;
            dt = ExecuteAdapterDt(cmd);
            if (dt.Rows.Count == 0)
            {
                return "추가";
            }
            else
            {
                if (dt.Rows[0]["memo"] != DBNull.Value && dt.Rows[0]["memo"].ToString() == memo)
                {
                    return "무시";
                }
                else
                {
                    return dt.Rows[0]["userid"].ToString();
                }
            }
        }
        public DataTable SelectUserIDbyCardNo(string cardno)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CARDNO_NVARCHAR_SELECT";
            cmd.Parameters.Add("@cardno", SqlDbType.NVarChar).Value = @cardno;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public string SelectUserIDbyMemo(string memo)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_MEMO_SELECT";
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = @memo;
            return (string)ExecuteScalar(cmd);
        }
        public DataTable SelectUserAllDTByKeyword(string Keyword, KEYWORDTYPE type, EUserType selecttype)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_GRID_EX_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@selectType", SqlDbType.Int).Value = Convert.ToInt32(selecttype);
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;


            switch (type)
            {
                case KEYWORDTYPE.UserID:
                    cmd.Parameters.RemoveAt("@userID");
                    cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = Keyword.PadLeft(Define.USERID_SIZE, '0');
                    break;

                case KEYWORDTYPE.UserName:
                    cmd.Parameters.RemoveAt("@userName");
                    cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserNum:
                    cmd.Parameters.RemoveAt("@userNumber");
                    cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.UserDepartment:
                    cmd.Parameters.RemoveAt("@departmentID");
                    cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserPosition:
                    cmd.Parameters.RemoveAt("@positionID");
                    cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.loginAuthID:
                    cmd.Parameters.RemoveAt("@loginAuthID");
                    cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.authMethod:
                    cmd.Parameters.RemoveAt("@authMethod");
                    cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.UserGroup:
                    cmd.Parameters.RemoveAt("@userGroupID");
                    cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = Keyword;
                    break;
            }

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserAllDTBySearch(UserSearchEventArgs args, EUserType selecttype)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_SEARCH_SELECT";

            cmd.Parameters.Add("@chkUserType", SqlDbType.Bit).Value = args.bUserType;  //사용자타입 검색 여부
            cmd.Parameters.Add("@UserType", SqlDbType.Int).Value = (int)args.eUserType; //사용자타입
            cmd.Parameters.Add("@chkUserGuard", SqlDbType.Bit).Value = args.bUserGuardType;//경해제권한 검색여부
            cmd.Parameters.Add("@UseUserGuard", SqlDbType.Bit).Value = args.bUseGuardType;//경해제권한
            cmd.Parameters.Add("@chkttOpen", SqlDbType.Bit).Value = args.bttOpen;//인증허가
            cmd.Parameters.Add("@chkttClose", SqlDbType.Bit).Value = args.bttClose;//인증불가
            cmd.Parameters.Add("@chkttDevice", SqlDbType.Bit).Value = args.bttDevice;//장치기본설정
            cmd.Parameters.Add("@chkttYear", SqlDbType.Bit).Value = args.bttYear;//년간테이블
            cmd.Parameters.Add("@chkttStart", SqlDbType.Bit).Value = args.bttDayStart;//시작일
            cmd.Parameters.Add("@ttStart_Start", SqlDbType.NVarChar).Value = args.ttStart_Start;
            cmd.Parameters.Add("@ttStart_End", SqlDbType.NVarChar).Value = args.ttStart_End;
            cmd.Parameters.Add("@chkttEnd", SqlDbType.Bit).Value = args.bttDayEnd;//종료일
            cmd.Parameters.Add("@ttEnd_Start", SqlDbType.NVarChar).Value = args.ttEnd_Start;
            cmd.Parameters.Add("@ttEnd_End", SqlDbType.NVarChar).Value = args.ttEnd_End;
            cmd.Parameters.Add("@selectType", SqlDbType.Int).Value = Convert.ToInt32(selecttype);//EUserType
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserAllValidTimeDT(EUserType selecttype, DateTime dtEnd)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_VALIDTIME_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@selectType", SqlDbType.Int).Value = Convert.ToInt32(selecttype);
            cmd.Parameters.Add("@validTimeEnd", SqlDbType.DateTime).Value = dtEnd;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserAutoDel(DateTime start, DateTime end, string search)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERAUTODEL_SELECT";
            cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserNotAccess(int days)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_NOTACCESS_SELECT";

            cmd.Parameters.Add("@days", SqlDbType.Int).Value = days;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserDetailbyName(string userName)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_DETAIL_NAME_SELECT";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = userName;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable NetAuthUserPWD(int deviceID, string userID, string authPW, bool dbencrpy)
        {
            //if (dbencrpy && authPW.Trim().Length > 0)
            //    authPW = Encrypt.AES_packet_enc_str(authPW);

            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPWD_CHECK_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            //cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = (userID == null) ? "" : userID;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = authPW;
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable NetAuthUserPWDExist(int deviceID, string authPW, bool dbencrpy)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPWD_EXIST_CHECK_SELECT";
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = authPW;
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable NetAuthUserRF(int deviceID, byte[] rfdata)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERRF_CHECK_SELECT";
            cmd.Parameters.Add("@userCard", SqlDbType.VarBinary).Value = rfdata;
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;


            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable NetAuthUserTimetable(int deviceID, string userID, int userType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTIMETABLE_CHECK_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = userType;
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;


            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable NetAuthTypeUserData(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_NETAUTH_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserFPList(string userid = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERFP_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserFaceList(string userid = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERFACE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectGridEXUserList()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserExcept(long startid, long endid)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_EXCEPT_SELECT";
            cmd.Parameters.Add("@startuserid, ", SqlDbType.BigInt).Value = startid;
            cmd.Parameters.Add("@enduserid, ", SqlDbType.BigInt).Value = endid;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectGridEXUserPhonebookList()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_PHONEBOOK_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectGridEXUserPhonebookByKeyword(string Keyword, KEYWORDTYPE type)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GRID_EX_PHONEBOOK_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.VarChar).Value = "";

            switch (type)
            {
                case KEYWORDTYPE.UserID:
                    cmd.Parameters.RemoveAt("@userID");
                    cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = Keyword.PadLeft(Define.USERID_SIZE, '0');
                    break;

                case KEYWORDTYPE.UserName:
                    cmd.Parameters.RemoveAt("@userName");
                    cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = Keyword;
                    break;


                case KEYWORDTYPE.UserDepartment:
                    cmd.Parameters.RemoveAt("@departmentID");
                    cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;


                case KEYWORDTYPE.UserGroup:
                    cmd.Parameters.RemoveAt("@userGroupID");
                    cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = Keyword;
                    break;
            }

            return ExecuteAdapterDt(cmd);
        }
        public DataTable SelectGridEXUserAllLinkChk(int deviceID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_GRID_EX_LINKCHK_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectGridEXUserAllList(EUserType selecttype)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_GRID_EX_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@selectType", SqlDbType.Int).Value = Convert.ToInt32(selecttype);
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserAllGridEXbyUserID(string userID)
        {
            //170112 서버에서 SHF 인증기록을 신규프로토콜로 변환 시 사용자이름을 가져오기 위해서 사용함 
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALL_GRID_EX_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@selectType", SqlDbType.Int).Value = Convert.ToInt32(EUserType.ALL);
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserGridtoExcel_NotUsed()
        {
            string query = "SELECT A.[userID]"
              + ",A.[userNumber]"
              + ",A.[userName]"
              + ",A.[userTelNumber] "
              + ",(select departmentName From TB_DEPARTMENT WHERE departmentID =  A.[departmentID]) AS departmentName"
              + ",(select positionName From TB_POSITION WHERE positionID =  A.[positionID]) AS positionName"
              + ",A.[userCardNo1]"
              + ",A.[userCardNo2]"
              + ",A.[userFPdata1]"
              + ",A.[userFPdata2]"
              + ",(select loginAuthName From TB_LOGINAUTH WHERE loginAuthID = A.[loginAuthID]) AS loginAuthName"
              + ",A.[loginID]"
              + ",A.[loginPW]"
              + ",A.[userEmail]"
              + ",A.[userInDay]"
              + ",A.[userOutDay]"
              + ",(select name from tb_detail where mcode='U0006' and code = A.[userType]) as userTypeName"
              + ",(select name from tb_detail where mcode='U0001' and code = A.[userStatus]) as userStatusName"
              + ",A.[authPW]"
              + ",(CASE WHEN A.guardtype = 0 "
              + "		 THEN '사용안함'"
              + "		 ELSE '사용함' END) as guardtypeName"
              + ",(select name from tb_detail where mcode='D0026' and code = A.[timetableUse]) as timetableUseName"
              + " FROM [dbo].[TB_USER] A";
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = query;
            dt = ExecuteAdapterDtText(cmd);
            return dt;
        }
        public DataTable SelectUserGridtoExcel()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_EXCEL_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }


        public DataTable SelectUserList(string userID = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserListByEMPID(string usernumber = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = usernumber == "" ? "" : usernumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserListByDeptID(int departmentID = 1)
        {
            //방문자 키오스크에서 사용
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_DEPT_SELECT";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = departmentID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectEngUserListByDeptID(int departmentID = 1)
        {
            //방문자 키오스크에서 사용
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ENG_DEPT_SELECT";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = departmentID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserListByUserName(string userName)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GUEST_USERNAME_SELECT";
            cmd.Parameters.Add("@userName", SqlDbType.VarChar).Value = userName;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectEngUserListByEngUserName(string userName)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GUEST_ENG_USERNAME_SELECT";
            cmd.Parameters.Add("@userName", SqlDbType.VarChar).Value = userName;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        
        public DataTable SelectUserListEx(string[] userIDs)
        {
            string temp = string.Join(",", userIDs.Select(item => item.PadLeft(Define.USERID_SIZE, '0')));
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_LIST_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = temp;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserByLoginID(string loginID = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = loginID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserByInfousedInsert()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_INFOUSE_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserByInfousedUpdate(string userid)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_INFOUSE_UPDATE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectDTUserDeviceByKeyword(string Keyword, KEYWORDTYPE type, string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_DEVICE_TABGRID_SELECT";

            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@deviceName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@deviceIP", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@deviceGroupID", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID;

            switch (type)
            {
                case KEYWORDTYPE.deviceID:
                    cmd.Parameters.RemoveAt("@deviceID");
                    cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = Convert.ToInt32(Keyword);
                    break;

                case KEYWORDTYPE.deviceName:
                    cmd.Parameters.RemoveAt("@deviceName");
                    cmd.Parameters.Add("@deviceName", SqlDbType.NVarChar).Value = Keyword;
                    break;

                case KEYWORDTYPE.deviceIP:
                    cmd.Parameters.RemoveAt("@deviceIP");
                    cmd.Parameters.Add("@deviceIP", SqlDbType.NVarChar).Value = Keyword;
                    break;
                case KEYWORDTYPE.deviceGroup:
                    cmd.Parameters.RemoveAt("@deviceGroupID");
                    cmd.Parameters.Add("@deviceGroupID", SqlDbType.NVarChar).Value = Keyword;
                    break;
            }

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUseIDCheck(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USE_ID_CHECK_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserDeviceValidTime_Healthmax(string userID,int deviceID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_DEVICE_VAILDTIME_HM_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DIGET_USERINFO_EX SelectUserListOB(string userID, bool dbEncrypt, int deviceID = 0)
        {
            DIGET_USERINFO_EX mstuser = new DIGET_USERINFO_EX();

            DataTable userListDT = SelectUserList(userID);
            if (userListDT.Rows.Count == 0)
                return mstuser;

            // 기본정보
            mstuser.userID = userListDT.Rows[0]["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
            mstuser.userName = userListDT.Rows[0]["userName"].ToString();
            mstuser.userType = (EUserType)userListDT.Rows[0]["userType"];
            mstuser.departmentID = string.IsNullOrEmpty(userListDT.Rows[0]["departmentID"].ToString()) ? 1 : (int)userListDT.Rows[0]["departmentID"];
            mstuser.departmentName = userListDT.Rows[0]["departmentName"].ToString();
            mstuser.Damdang = userListDT.Rows[0]["damdang"] != DBNull.Value ? (int)userListDT.Rows[0]["damdang"] : 0;

            mstuser.authMethod = 0;
            mstuser.authMethod = (EAuthMethod)userListDT.Rows[0]["authMethod"];
            mstuser.userImage = userListDT.Rows[0]["userImage"] != DBNull.Value ? (byte[])userListDT.Rows[0]["userImage"] : null;

            mstuser.userCardNo1 = userListDT.Rows[0]["userCardNo1"] == null ? null : (byte[])userListDT.Rows[0]["userCardNo1"];
            if (mstuser.userCardNo1.Length > 0)
                mstuser.userCardCount++;

            mstuser.userCardNo2 = userListDT.Rows[0]["userCardNo2"] == null ? null : (byte[])userListDT.Rows[0]["userCardNo2"];
            if (mstuser.userCardNo2.Length > 0)
                mstuser.userCardCount++;

            mstuser.userFpdata1 = userListDT.Rows[0]["userFpdata1"] == null ? null : (byte[])userListDT.Rows[0]["userFpdata1"];
            if (mstuser.userFpdata1.Length == Define.USER_FP_SIZE)
                mstuser.userFPCount++;


            mstuser.userFpdata2 = userListDT.Rows[0]["userFpdata2"] == null ? null : (byte[])userListDT.Rows[0]["userFpdata2"];
            if (mstuser.userFpdata2.Length == Define.USER_FP_SIZE)
                mstuser.userFPCount++;


            mstuser.authPW = userListDT.Rows[0]["authPW"].ToString();
            mstuser.authPWConfirm = "";
            mstuser.uniquePW = Convert.ToBoolean(userListDT.Rows[0]["uniquePW"]);

            //상세
            mstuser.loginAuthID = userListDT.Rows[0]["loginAuthID"] != DBNull.Value ? (int)userListDT.Rows[0]["loginAuthID"] : 1;
            mstuser.loginID = userListDT.Rows[0]["loginID"].ToString();
            mstuser.loginPW = userListDT.Rows[0]["loginPW"].ToString();
            mstuser.userEmail = userListDT.Rows[0]["userEmail"].ToString();
            mstuser.positionID = userListDT.Rows[0]["positionID"] != DBNull.Value ? (int)userListDT.Rows[0]["positionID"] : 0;
            mstuser.positionName = userListDT.Rows[0]["positionName"].ToString();
            mstuser.userTelNumber = userListDT.Rows[0]["userTelNumber"].ToString();
            mstuser.userInDay = (DateTime)userListDT.Rows[0]["userInDay"];
            mstuser.userOutDay = (DateTime)userListDT.Rows[0]["userOutDay"];
            mstuser.workexclude = userListDT.Rows[0]["workexclude"] != DBNull.Value ? Convert.ToBoolean(userListDT.Rows[0]["workexclude"]) : false;
            mstuser.workstartday = (DateTime)userListDT.Rows[0]["workstartday"];
            mstuser.workendday = (DateTime)userListDT.Rows[0]["workendday"];
            mstuser.setTimeSchedule = (ESetTimetable)userListDT.Rows[0]["timeTableUse"];

            if (mstuser.setTimeSchedule == ESetTimetable.Year)
            {
                bool hasSchedule = false;
                DataTable dt = SelectTimetableMix(userID, DBTimetableType.user);
                if (dt.Rows.Count > 0)
                {
                    DataRow defaultRow = null;

                    for (int index = 0; index < dt.Rows.Count; index++)
                    {
                        if (Convert.ToInt32(dt.Rows[index]["deviceID"]) == deviceID)
                        {
                            hasSchedule = true;

                            byte[] dataInYear = (byte[])dt.Rows[index]["dataInYear"];
                            if (!dataInYear.All(singleByte => singleByte == 0))
                            {
                                mstuser.isLeap = (dataInYear.Length == 365 * 2) ? false : true;
                                mstuser.scheduleData = dataInYear;
                            }
                            break;
                        }
                        else if (Convert.ToInt32(dt.Rows[index]["deviceID"]) == 0)
                        {
                            defaultRow = dt.Rows[index];
                        }
                    }

                    if (!hasSchedule && defaultRow != null)
                    {
                        byte[] dataInYear = (byte[])defaultRow["dataInYear"];
                        if (!dataInYear.All(singleByte => singleByte == 0))
                        {
                            mstuser.isLeap = (dataInYear.Length == 365 * 2) ? false : true;
                            mstuser.scheduleData = dataInYear;
                        }
                    }
                }
            }
            else if (mstuser.setTimeSchedule == ESetTimetable.Time)
            {
                mstuser.validTimeStart = (DateTime)userListDT.Rows[0]["VaildTimeStart"];
                mstuser.validTimeEnd = (DateTime)userListDT.Rows[0]["VaildTimeEnd"];
            }
            
            mstuser.guardType = userListDT.Rows[0]["guardType"] != DBNull.Value ? (int)userListDT.Rows[0]["guardType"] : 0;
            mstuser.userStatus = userListDT.Rows[0]["userStatus"] != DBNull.Value ? (int)userListDT.Rows[0]["userStatus"] : 0;

            mstuser.userNumber = userListDT.Rows[0]["userNumber"].ToString();   //현재사용안함

            mstuser.useInfo = userListDT.Rows[0]["useInfo"] != DBNull.Value ? Convert.ToBoolean(userListDT.Rows[0]["useInfo"]) : false;
            mstuser.infoName = userListDT.Rows[0]["infoname"].ToString();
            mstuser.infoIP = userListDT.Rows[0]["infoip"].ToString();
            mstuser.mobilIP = userListDT.Rows[0]["mobileip"].ToString();
            mstuser.audioPort = userListDT.Rows[0]["audioport"] != DBNull.Value ? (int)userListDT.Rows[0]["audioport"] : 11152;
            mstuser.videoPort = userListDT.Rows[0]["videoport"] != DBNull.Value ? (int)userListDT.Rows[0]["videoport"] : 11142;
            mstuser.isInfo = userListDT.Rows[0]["isinfo"] != DBNull.Value ? (bool)userListDT.Rows[0]["isinfo"] : false;
            mstuser.officephone = userListDT.Rows[0]["officephone"].ToString();
            mstuser.memo = userListDT.Rows[0]["memo"].ToString();
            mstuser.userEngName = (userListDT.Columns.Contains("userEngName") && userListDT.Rows[0]["userEngName"] != DBNull.Value
                ? userListDT.Rows[0]["userEngName"].ToString() : "");
            //mstuser.CheckSum = DigetSDK.getUserCRC(mstuser);
            mstuser.CheckSum = userListDT.Rows[0]["crc"] != DBNull.Value ? Convert.ToInt32(userListDT.Rows[0]["crc"].ToString()) : 0;
            mstuser.PhoneSort = userListDT.Rows[0]["PhoneSort"] != DBNull.Value ? (int)userListDT.Rows[0]["PhoneSort"] : 1;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = (int)mstuser.userType;
            //cmd.Parameters.Add("@imageType", SqlDbType.NVarChar).Value = 0;//0:thumbnail 1:facedata
            DataTable resultDT = ExecuteAdapterDt(cmd);
            foreach (DataRow dr in resultDT.Rows)
            {
                if ((int)dr["imageType"] == 0) //thumbnail
                    mstuser.userFaceThumbnail.Add((byte[])dr["faceDataImage"]);
                else
                    mstuser.userFacedata.Add((byte[])dr["faceDataImage"]);
            }
            mstuser.userFaceCount = mstuser.userFaceThumbnail.Count;

            //if (dbEncrypt)
            //{
            //    if (mstuser.userFpdata1 != null)
            //        mstuser.userFpdata1 = Encrypt.AES_packet_dec(mstuser.userFpdata1, (uint)mstuser.userFpdata1.Length);

            //    if (mstuser.userFpdata2 != null)
            //        mstuser.userFpdata2 = Encrypt.AES_packet_dec(mstuser.userFpdata2, (uint)mstuser.userFpdata2.Length);

            //    if(mstuser.authPW.Trim().Length > 0)
            //        mstuser.authPW = Encrypt.AES_packet_dec_str(mstuser.authPW);

            //    if (mstuser.loginPW.Trim().Length > 0)
            //        mstuser.loginPW = Encrypt.AES_packet_dec_str(mstuser.loginPW);
            //}

            return mstuser;
        }
        public DIGET_USERINFO_EX SelectUserListOBByEMPID(string EMPID, bool dbEncrypt, int deviceID = 0)
        {
            DIGET_USERINFO_EX mstuser = new DIGET_USERINFO_EX();

            DataTable userListDT = SelectUserListByEMPID(EMPID);
            if (userListDT.Rows.Count == 0)
                return mstuser;

            // 기본정보
            mstuser.userID = userListDT.Rows[0]["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
            mstuser.userName = userListDT.Rows[0]["userName"].ToString();
            mstuser.userType = (EUserType)userListDT.Rows[0]["userType"];
            mstuser.departmentID = string.IsNullOrEmpty(userListDT.Rows[0]["departmentID"].ToString()) ? 1 : (int)userListDT.Rows[0]["departmentID"];
            mstuser.departmentName = userListDT.Rows[0]["departmentName"].ToString();
            mstuser.Damdang = userListDT.Rows[0]["damdang"] != DBNull.Value ? (int)userListDT.Rows[0]["damdang"] : 0;

            mstuser.authMethod = 0;
            mstuser.authMethod = (EAuthMethod)userListDT.Rows[0]["authMethod"];
            mstuser.userImage = userListDT.Rows[0]["userImage"] != DBNull.Value ? (byte[])userListDT.Rows[0]["userImage"] : null;

            mstuser.userCardNo1 = userListDT.Rows[0]["userCardNo1"] == null ? null : (byte[])userListDT.Rows[0]["userCardNo1"];
            if (mstuser.userCardNo1.Length > 0)
                mstuser.userCardCount++;

            mstuser.userCardNo2 = userListDT.Rows[0]["userCardNo2"] == null ? null : (byte[])userListDT.Rows[0]["userCardNo2"];
            if (mstuser.userCardNo2.Length > 0)
                mstuser.userCardCount++;

            mstuser.userFpdata1 = userListDT.Rows[0]["userFpdata1"] == null ? null : (byte[])userListDT.Rows[0]["userFpdata1"];
            if (mstuser.userFpdata1.Length == Define.USER_FP_SIZE)
                mstuser.userFPCount++;


            mstuser.userFpdata2 = userListDT.Rows[0]["userFpdata2"] == null ? null : (byte[])userListDT.Rows[0]["userFpdata2"];
            if (mstuser.userFpdata2.Length == Define.USER_FP_SIZE)
                mstuser.userFPCount++;


            mstuser.authPW = userListDT.Rows[0]["authPW"].ToString();
            mstuser.authPWConfirm = "";
            mstuser.uniquePW = Convert.ToBoolean(userListDT.Rows[0]["uniquePW"]);

            //상세
            mstuser.loginAuthID = userListDT.Rows[0]["loginAuthID"] != DBNull.Value ? (int)userListDT.Rows[0]["loginAuthID"] : 1;
            mstuser.loginID = userListDT.Rows[0]["loginID"].ToString();
            mstuser.loginPW = userListDT.Rows[0]["loginPW"].ToString();
            mstuser.userEmail = userListDT.Rows[0]["userEmail"].ToString();
            mstuser.positionID = userListDT.Rows[0]["positionID"] != DBNull.Value ? (int)userListDT.Rows[0]["positionID"] : 0;
            mstuser.positionName = userListDT.Rows[0]["positionName"].ToString();
            mstuser.userTelNumber = userListDT.Rows[0]["userTelNumber"].ToString();
            mstuser.userInDay = (DateTime)userListDT.Rows[0]["userInDay"];
            mstuser.userOutDay = (DateTime)userListDT.Rows[0]["userOutDay"];
            mstuser.workexclude = userListDT.Rows[0]["workexclude"] != DBNull.Value ? Convert.ToBoolean(userListDT.Rows[0]["workexclude"]) : false;
            mstuser.workstartday = (DateTime)userListDT.Rows[0]["workstartday"];
            mstuser.workendday = (DateTime)userListDT.Rows[0]["workendday"];
            mstuser.setTimeSchedule = (ESetTimetable)userListDT.Rows[0]["timeTableUse"];

            if (mstuser.setTimeSchedule == ESetTimetable.Year)
            {
                bool hasSchedule = false;
                DataTable dt = SelectTimetableMix(mstuser.userID, DBTimetableType.user);
                if (dt.Rows.Count > 0)
                {
                    DataRow defaultRow = null;

                    for (int index = 0; index < dt.Rows.Count; index++)
                    {
                        if (Convert.ToInt32(dt.Rows[index]["deviceID"]) == deviceID)
                        {
                            hasSchedule = true;

                            byte[] dataInYear = (byte[])dt.Rows[index]["dataInYear"];
                            if (!dataInYear.All(singleByte => singleByte == 0))
                            {
                                mstuser.isLeap = (dataInYear.Length == 365 * 2) ? false : true;
                                mstuser.scheduleData = dataInYear;
                            }
                            break;
                        }
                        else if (Convert.ToInt32(dt.Rows[index]["deviceID"]) == 0)
                        {
                            defaultRow = dt.Rows[index];
                        }
                    }

                    if (!hasSchedule && defaultRow != null)
                    {
                        byte[] dataInYear = (byte[])defaultRow["dataInYear"];
                        if (!dataInYear.All(singleByte => singleByte == 0))
                        {
                            mstuser.isLeap = (dataInYear.Length == 365 * 2) ? false : true;
                            mstuser.scheduleData = dataInYear;
                        }
                    }
                }
            }
            else if (mstuser.setTimeSchedule == ESetTimetable.Time)
            {
                mstuser.validTimeStart = (DateTime)userListDT.Rows[0]["VaildTimeStart"];
                mstuser.validTimeEnd = (DateTime)userListDT.Rows[0]["VaildTimeEnd"];
            }

            mstuser.guardType = userListDT.Rows[0]["guardType"] != DBNull.Value ? (int)userListDT.Rows[0]["guardType"] : 0;
            mstuser.userStatus = userListDT.Rows[0]["userStatus"] != DBNull.Value ? (int)userListDT.Rows[0]["userStatus"] : 0;

            mstuser.userNumber = userListDT.Rows[0]["userNumber"].ToString();   //현재사용안함

            mstuser.useInfo = userListDT.Rows[0]["useInfo"] != DBNull.Value ? Convert.ToBoolean(userListDT.Rows[0]["useInfo"]) : false;
            mstuser.infoName = userListDT.Rows[0]["infoname"].ToString();
            mstuser.infoIP = userListDT.Rows[0]["infoip"].ToString();
            mstuser.mobilIP = userListDT.Rows[0]["mobileip"].ToString();
            mstuser.audioPort = userListDT.Rows[0]["audioport"] != DBNull.Value ? (int)userListDT.Rows[0]["audioport"] : 11152;
            mstuser.videoPort = userListDT.Rows[0]["videoport"] != DBNull.Value ? (int)userListDT.Rows[0]["videoport"] : 11142;
            mstuser.isInfo = userListDT.Rows[0]["isinfo"] != DBNull.Value ? (bool)userListDT.Rows[0]["isinfo"] : false;
            mstuser.officephone = userListDT.Rows[0]["officephone"].ToString();
            mstuser.memo = userListDT.Rows[0]["memo"].ToString();
            mstuser.userEngName = (userListDT.Columns.Contains("userEngName") && userListDT.Rows[0]["userEngName"] != DBNull.Value
                ? userListDT.Rows[0]["userEngName"].ToString() : "");
            //mstuser.CheckSum = DigetSDK.getUserCRC(mstuser);
            mstuser.CheckSum = userListDT.Rows[0]["crc"] != DBNull.Value ? Convert.ToInt32(userListDT.Rows[0]["crc"].ToString()) : 0;
            mstuser.PhoneSort = userListDT.Rows[0]["PhoneSort"] != DBNull.Value ? (int)userListDT.Rows[0]["PhoneSort"] : 1;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = mstuser.userID == "" ? "" : mstuser.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = (int)mstuser.userType;
            //cmd.Parameters.Add("@imageType", SqlDbType.NVarChar).Value = 0;//0:thumbnail 1:facedata
            DataTable resultDT = ExecuteAdapterDt(cmd);
            foreach (DataRow dr in resultDT.Rows)
            {
                if ((int)dr["imageType"] == 0) //thumbnail
                    mstuser.userFaceThumbnail.Add((byte[])dr["faceDataImage"]);
                else
                    mstuser.userFacedata.Add((byte[])dr["faceDataImage"]);
            }
            mstuser.userFaceCount = mstuser.userFaceThumbnail.Count;

            //if (dbEncrypt)
            //{
            //    if (mstuser.userFpdata1 != null)
            //        mstuser.userFpdata1 = Encrypt.AES_packet_dec(mstuser.userFpdata1, (uint)mstuser.userFpdata1.Length);

            //    if (mstuser.userFpdata2 != null)
            //        mstuser.userFpdata2 = Encrypt.AES_packet_dec(mstuser.userFpdata2, (uint)mstuser.userFpdata2.Length);

            //    if(mstuser.authPW.Trim().Length > 0)
            //        mstuser.authPW = Encrypt.AES_packet_dec_str(mstuser.authPW);

            //    if (mstuser.loginPW.Trim().Length > 0)
            //        mstuser.loginPW = Encrypt.AES_packet_dec_str(mstuser.loginPW);
            //}

            return mstuser;
        }
        private DataTable SelectTimetableMix(string id, DBTimetableType useType)
        {
            //1월이 아니면 해당연도2월~12월 + 다음년도1월 년간테이블을 가져옴. 1월이면 해당년도의 연간테이블을 가져옴
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLE_MIX_SELECT";
            cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.Add("@useType", SqlDbType.Int).Value = useType;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public List<DIGET_USERINFO_EX> SelectUserListOBEx(string[] userids)//사용자 전송시 사용
        {
            List<DIGET_USERINFO_EX> al = new List<DIGET_USERINFO_EX>();

            DataTable dt = SelectUserListEx(userids);
            if (dt.Rows.Count <= 0)
                return al;

            foreach (DataRow dr in dt.Rows)
            {
                DIGET_USERINFO_EX mstuser = new DIGET_USERINFO_EX();
                // 기본정보
                mstuser.userID = dr["userID"].ToString().PadLeft(Define.USERID_SIZE, '0');
                mstuser.userName = dr["userName"].ToString();
                mstuser.userType = (EUserType)dr["userType"];
                mstuser.departmentID = string.IsNullOrEmpty(dr["departmentID"].ToString()) ? 1 : (int)dr["departmentID"];
                mstuser.departmentName = dr["departmentName"].ToString();

                mstuser.authMethod = 0;
                mstuser.authMethod = (EAuthMethod)dr["authMethod"];
                mstuser.userImage = dr["userImage"] != DBNull.Value ? (byte[])dr["userImage"] : null;

                mstuser.userCardNo1 = dr["userCardNo1"] == null ? null : (byte[])dr["userCardNo1"];
                if (mstuser.userCardNo1.Length > 0)
                    mstuser.userCardCount++;

                mstuser.userCardNo2 = dr["userCardNo2"] == null ? null : (byte[])dr["userCardNo2"];
                if (mstuser.userCardNo2.Length > 0)
                    mstuser.userCardCount++;

                mstuser.userFpdata1 = dr["userFpdata1"] == null ? null : (byte[])dr["userFpdata1"];
                if (mstuser.userFpdata1.Length == Define.USER_FP_SIZE)
                    mstuser.userFPCount++;


                mstuser.userFpdata2 = dr["userFpdata2"] == null ? null : (byte[])dr["userFpdata2"];
                if (mstuser.userFpdata2.Length == Define.USER_FP_SIZE)
                    mstuser.userFPCount++;


                mstuser.authPW = dr["authPW"].ToString();
                mstuser.authPWConfirm = "";
                mstuser.uniquePW = Convert.ToBoolean(dr["uniquePW"]);

                //상세
                mstuser.loginAuthID = dr["loginAuthID"] != DBNull.Value ? (int)dr["loginAuthID"] : 1;
                mstuser.loginID = dr["loginID"].ToString();
                mstuser.loginPW = dr["loginPW"].ToString();
                mstuser.userEmail = dr["userEmail"].ToString();
                mstuser.positionID = dr["positionID"] != DBNull.Value ? (int)dr["positionID"] : 0;
                mstuser.positionName = dr["positionName"].ToString();
                mstuser.userTelNumber = dr["userTelNumber"].ToString();
                mstuser.userInDay = (DateTime)dr["userInDay"];
                mstuser.userOutDay = (DateTime)dr["userOutDay"];

                mstuser.setTimeSchedule = (ESetTimetable)dr["timeTableUse"];
                mstuser.validTimeStart = (DateTime)dr["VaildTimeStart"];
                mstuser.validTimeEnd = (DateTime)dr["VaildTimeEnd"];
                mstuser.guardType = dr["guardType"] != DBNull.Value ? (int)dr["guardType"] : 0;
                mstuser.userStatus = dr["userStatus"] != DBNull.Value ? (int)dr["userStatus"] : 0;

                mstuser.userNumber = dr["userNumber"].ToString();   //현재사용안함

                mstuser.useInfo = dr["useInfo"] != DBNull.Value ? Convert.ToBoolean(dr["useInfo"]) : false;
                mstuser.infoName = dr["infoname"].ToString();
                mstuser.infoIP = dr["infoip"].ToString();
                mstuser.mobilIP = dr["mobileip"].ToString();
                mstuser.audioPort = dr["audioport"] != DBNull.Value ? (int)dr["audioport"] : 11152;
                mstuser.videoPort = dr["videoport"] != DBNull.Value ? (int)dr["videoport"] : 11142;
                mstuser.isInfo = dr["isinfo"] != DBNull.Value ? (bool)dr["isinfo"] : false;
                mstuser.officephone = dr["officephone"].ToString();
                mstuser.memo = dr["memo"].ToString();
                //mstuser.CheckSum = DigetSDK.getUserCRC(mstuser);
                mstuser.CheckSum = dr["crc"] != DBNull.Value ? Convert.ToInt32(dr["crc"].ToString()) : 0;

                al.Add(mstuser);
            }

            return al;
        }

        public List<DIGET_USERINFO_EX> SelectUserAllListOB(bool dbEncrypt) //사용안함
        {
            List<DIGET_USERINFO_EX> list = new List<DIGET_USERINFO_EX>();

            DataTable dt = SelectUserList("");
            if (dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                DIGET_USERINFO_EX mstuser = new DIGET_USERINFO_EX();
                // 기본정보
                mstuser.userID = row["userID"].ToString();
                mstuser.userName = row["userName"].ToString();
                mstuser.userType = (EUserType)row["userType"];
                mstuser.departmentID = (int)row["departmentID"];
                mstuser.departmentName = row["departmentName"].ToString();

                mstuser.authMethod = 0;
                mstuser.authMethod = (EAuthMethod)row["authMethod"];
                mstuser.userImage = row["userImage"] != DBNull.Value ? (byte[])row["userImage"] : null;

                mstuser.userCardNo1 = row["userCardNo1"] == null ? null : (byte[])row["userCardNo1"];
                if (mstuser.userCardNo1.Length > 0)
                    mstuser.userCardCount++;

                mstuser.userCardNo2 = row["userCardNo2"] == null ? null : (byte[])row["userCardNo2"];
                if (mstuser.userCardNo2.Length > 0)
                    mstuser.userCardCount++;

                mstuser.userFpdata1 = row["userFpdata1"] == null ? null : (byte[])row["userFpdata1"];
                if (mstuser.userFpdata1.Length == Define.USER_FP_SIZE)
                    mstuser.userFPCount++;


                mstuser.userFpdata2 = row["userFpdata2"] == null ? null : (byte[])row["userFpdata2"];
                if (mstuser.userFpdata2.Length == Define.USER_FP_SIZE)
                    mstuser.userFPCount++;


                mstuser.authPW = row["authPW"].ToString();
                mstuser.authPWConfirm = "";
                mstuser.uniquePW = Convert.ToBoolean(row["uniquePW"]);

                //상세
                mstuser.loginAuthID = row["loginAuthID"] != DBNull.Value ? (int)row["loginAuthID"] : 1;
                mstuser.loginID = row["loginID"].ToString();
                mstuser.loginPW = row["loginPW"].ToString();
                mstuser.userEmail = row["userEmail"].ToString();
                mstuser.positionID = row["positionID"] != DBNull.Value ? (int)row["positionID"] : 0;
                mstuser.userTelNumber = row["userTelNumber"].ToString();
                mstuser.userInDay = (DateTime)row["userInDay"];
                mstuser.userOutDay = (DateTime)row["userOutDay"];
                mstuser.setTimeSchedule = (ESetTimetable)row["timeTableUse"];
                mstuser.validTimeStart = (DateTime)row["VaildTimeStart"];
                mstuser.validTimeEnd = (DateTime)row["VaildTimeEnd"];
                mstuser.guardType = row["guardType"] != DBNull.Value ? (int)row["guardType"] : 0;
                mstuser.userStatus = row["userStatus"] != DBNull.Value ? (int)row["userStatus"] : 0;

                mstuser.userNumber = row["userNumber"].ToString();   //현재사용안함

                mstuser.useInfo = Convert.ToBoolean(row["useInfo"]);
                mstuser.infoName = row["infoname"].ToString();
                mstuser.infoIP = row["infoip"].ToString();
                mstuser.mobilIP = row["mobileip"].ToString();
                mstuser.audioPort = row["videoport"] != DBNull.Value ? (int)row["videoport"] : 11142;
                mstuser.videoPort = row["audioport"] != DBNull.Value ? (int)row["audioport"] : 11152;
                mstuser.isInfo = row["isinfo"] != DBNull.Value ? (bool)row["isinfo"] : false;

                mstuser.memo = row["memo"].ToString();


                SqlCommand cmd2 = new SqlCommand();
                cmd2.CommandText = "SP_FACEIMAGE_SELECT";
                cmd2.Parameters.Add("@userID", SqlDbType.NVarChar).Value = mstuser.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd2.Parameters.Add("@userType", SqlDbType.Int).Value = (int)mstuser.userType;
                //cmd.Parameters.Add("@imageType", SqlDbType.NVarChar).Value = 0;//0:thumbnail 1:facedata
                dt = ExecuteAdapterDt(cmd2);
                foreach (DataRow dr in dt.Rows)
                {
                    if ((int)dr["imageType"] == 0) //thumbnail
                        mstuser.userFaceThumbnail.Add((byte[])dr["faceDataImage"]);
                    else
                        mstuser.userFacedata.Add((byte[])dr["faceDataImage"]);
                }
                mstuser.userFaceCount = mstuser.userFaceThumbnail.Count;


                //if (dbEncrypt)
                //{
                //    if (mstuser.userFpdata1 != null)
                //        mstuser.userFpdata1 = Encrypt.AES_packet_dec(mstuser.userFpdata1, (uint)mstuser.userFpdata1.Length);

                //    if (mstuser.userFpdata2 != null)
                //        mstuser.userFpdata2 = Encrypt.AES_packet_dec(mstuser.userFpdata2, (uint)mstuser.userFpdata2.Length);

                //    if (mstuser.authPW.Trim().Length > 0)
                //        mstuser.authPW = Encrypt.AES_packet_dec_str(mstuser.authPW);

                //    if (mstuser.loginPW.Trim().Length > 0)
                //        mstuser.loginPW = Encrypt.AES_packet_dec_str(mstuser.loginPW);
                //}



                list.Add(mstuser);
            }

            return list;
        }

        public int SaveTimetableDay(string userID, string eventday, int typeID )
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLEDAY_SAVE";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0'); ;
            cmd.Parameters.Add("@eventDay", SqlDbType.VarChar).Value = eventday;
            cmd.Parameters.Add("@timetableTypeID", SqlDbType.Int).Value = typeID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }
        public DataTable SelectTimetableDay(string userID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLEDAY_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0'); ;
            DataTable dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int DeleteTimetableDay(string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLEDAY_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0'); 
            result = ExecuteNonQuery(cmd);

            return result;
        }

        public int UpdateTimetable(DIGET_TIMETABLE list)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLE_SAVE";

            cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = list.deviceuserID;
            cmd.Parameters.Add("@useType", SqlDbType.Int).Value = list.useType;
            cmd.Parameters.Add("@nowyear", SqlDbType.VarChar).Value = list.nowyear;
            cmd.Parameters.Add("@dataInYear", SqlDbType.VarBinary).Value = list.dataInYear;
            cmd.Parameters.Add("@SetTimeSchedule", SqlDbType.Int).Value = list.TimetableType;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.VaildTimeStart;
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.VaildTimeEnd;
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = list.deviceID;
            cmd.Parameters.Add("@scheduleName", SqlDbType.NVarChar).Value = list.scheduleName;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }
        public int DeleteUserTimetable(string userID, int userType)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TIMETABLE_DELETE";
            cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@useType", SqlDbType.Int).Value = userType;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int SaveUserClinet(DIGET_USERINFO_EX list, bool dbEncrypt, int savetype)
        {
            int result = 0;            
            SqlCommand cmd = new SqlCommand();
            //SP_USER_SAVE
            //이미지 없을때 null로 보내도 프로시져에서 null로 안바뀜. 
            //단말기 사용자 가져올때 사용자이미지가 없으므로 그때는 null값 보내면 무시하게 되어있음            
            //사용자관리 메뉴에서 저장 시에는 SP_USER_CLIENT_SAVE 사용해야함  160527 lms
            cmd.CommandText = "SP_USER_CLIENT_SAVE";

            if (string.IsNullOrEmpty(list.infoName.Trim()))
                list.infoName = list.userName;

            cmd.Parameters.Add("@savetype", SqlDbType.Int).Value = savetype;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;           //사원번호
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = (int)list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;       //사용자타입
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage; //list.userImage;160527 lms 수정
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@uniquePW", SqlDbType.Bit).Value = list.uniquePW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timetableUse", SqlDbType.Int).Value = list.setTimeSchedule;

            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //2016-08-02 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;

            cmd.Parameters.Add("@useInfo", SqlDbType.Int).Value = Convert.ToInt32(list.useInfo);//내선사용
            cmd.Parameters.Add("@infoname", SqlDbType.NVarChar).Value = list.infoName;
            cmd.Parameters.Add("@infoip", SqlDbType.NVarChar).Value = list.infoIP;
            cmd.Parameters.Add("@mobileip", SqlDbType.NVarChar).Value = list.mobilIP;
            cmd.Parameters.Add("@videoport", SqlDbType.Int).Value = list.videoPort;
            cmd.Parameters.Add("@audioport", SqlDbType.Int).Value = list.audioPort;
            cmd.Parameters.Add("@isinfo", SqlDbType.Bit).Value = list.isInfo;//안내
            cmd.Parameters.Add("@officephone", SqlDbType.NVarChar).Value = list.officephone;           //내선번호
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;
            cmd.Parameters.Add("@userEngName", SqlDbType.NVarChar).Value = list.userEngName;
            cmd.Parameters.Add("@damdang", SqlDbType.Int).Value = list.Damdang;
            cmd.Parameters.Add("@workexclude ", SqlDbType.Bit).Value = list.workexclude;
            cmd.Parameters.Add("@workstartday ", SqlDbType.DateTime).Value = list.workstartday;
            cmd.Parameters.Add("@workendday", SqlDbType.DateTime).Value = list.workendday;
            cmd.Parameters.Add("@PhoneSort", SqlDbType.Int).Value = list.PhoneSort;
            cmd.Parameters.Add("@crc", SqlDbType.Int).Value = list.CheckSum;

            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            //1미만:실패, 1000:인증데이터 비밀번호 중복,2627:insert시 로그인 아이디 중복, 2000:insert시 아이디 존재 , 3000:update시 아이디 없음, 
            if (result < 1 || result == 1000 || result == 2001 || result == 2002 || result == 2003 || result == 2627 || result == 3000)
                return result;
            
            return result;
        }
        public int SaveUserClinet_KERI(DIGET_USERINFO_EX list)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CLIENT_KERI_SAVE";
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;           //사원번호
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@userEngName", SqlDbType.NVarChar).Value = list.userEngName;
            cmd.Parameters.Add("@officephone", SqlDbType.NVarChar).Value = list.officephone;           //내선번호
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            //1미만:실패, 1000:인증데이터 비밀번호 중복,2627:insert시 로그인 아이디 중복, 2000:insert시 아이디 존재 , 3000:update시 아이디 없음, 
            
            return result;
        }
        
        public int InsertUser(DIGET_USERINFO_EX list, bool dbEncrypt, int savetype)
        {
            int result = 0;
            if (list.userType == EUserType.VISITOR) //방문자면
                return 0;


            SqlCommand cmd = new SqlCommand();
            //SP_USER_SAVE
            //이미지 없을때 null로 보내도 프로시져에서 null로 안바뀜. 
            //단말기 사용자 가져올때 사용자이미지가 없으므로 그때는 null값 보내면 무시하게 되어있음            
            //사용자관리 메뉴에서 저장 시에는 SP_USER_CLIENT_SAVE 사용해야함  160527 lms
            cmd.CommandText = "SP_USER_CLIENT_SAVE";


            //if (dbEncrypt)
            //{
            //    if (list.userFpdata1 != null)
            //        list.userFpdata1 = Encrypt.AES_packet_enc(list.userFpdata1, (uint)list.userFpdata1.Length, 4000);

            //    if (list.userFpdata2 != null)
            //        list.userFpdata2 = Encrypt.AES_packet_enc(list.userFpdata2, (uint)list.userFpdata2.Length, 4000);

            //    if (list.authPW.Trim().Length > 0)
            //        list.authPW = Encrypt.AES_packet_enc_str(list.authPW);

            //    if (list.loginPW.Trim().Length > 0)
            //        list.loginPW = Encrypt.AES_packet_enc_str(list.loginPW);
            //}

            if (string.IsNullOrEmpty(list.infoName.Trim()))
                list.infoName = list.userName;

            cmd.Parameters.Add("@savetype", SqlDbType.Int).Value = savetype;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;           //사원번호
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = (int)list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;       //사용자타입
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage; //list.userImage;160527 lms 수정
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@uniquePW", SqlDbType.Bit).Value = list.uniquePW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timetableUse", SqlDbType.Int).Value = list.setTimeSchedule;

            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //2016-08-02 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;

            cmd.Parameters.Add("@useInfo", SqlDbType.Int).Value = Convert.ToInt32(list.useInfo);//내선사용
            cmd.Parameters.Add("@infoname", SqlDbType.NVarChar).Value = list.infoName;
            cmd.Parameters.Add("@infoip", SqlDbType.NVarChar).Value = list.infoIP;
            cmd.Parameters.Add("@mobileip", SqlDbType.NVarChar).Value = list.mobilIP;
            cmd.Parameters.Add("@videoport", SqlDbType.Int).Value = list.videoPort;
            cmd.Parameters.Add("@audioport", SqlDbType.Int).Value = list.audioPort;
            cmd.Parameters.Add("@isinfo", SqlDbType.Bit).Value = list.isInfo;//안내
            cmd.Parameters.Add("@officephone", SqlDbType.NVarChar).Value = list.officephone;           //내선번호
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;
            cmd.Parameters.Add("@userEngName", SqlDbType.NVarChar).Value = list.userEngName;
            cmd.Parameters.Add("@damdang", SqlDbType.Int).Value = list.Damdang;
            cmd.Parameters.Add("@workexclude ", SqlDbType.Bit).Value = list.workexclude;
            cmd.Parameters.Add("@workstartday ", SqlDbType.DateTime).Value = list.workstartday;
            cmd.Parameters.Add("@workendday", SqlDbType.DateTime).Value = list.workendday;
            cmd.Parameters.Add("@PhoneSort", SqlDbType.Int).Value = list.PhoneSort;
            cmd.Parameters.Add("@crc", SqlDbType.Int).Value = list.CheckSum;

            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            //1미만:실패, 1000:인증데이터 비밀번호 중복,2627:insert시 로그인 아이디 중복, 2000:insert시 아이디 존재 , 3000:update시 아이디 없음, 
            if (result < 1 || result == 1000 || result == 2001 || result == 2002 || result == 2003 || result == 2627 || result == 3000)
                return result;
            InsertFaceImage(list);

            //DIGET_TIMETABLE dbtimetable = new DIGET_TIMETABLE();
            //dbtimetable.deviceuserID = list.userID.PadLeft(Define.USERID_SIZE, '0');
            //dbtimetable.useType = DBTimetableType.user;
            //dbtimetable.dataInYear = list.scheduleData;
            //dbtimetable.TimetableType = list.setTimeSchedule;
            //dbtimetable.VaildTimeStart = list.vaildTimeStart;
            //dbtimetable.VaildTimeEnd = list.vaildTimeEnd;

            //UpdateTimetable(dbtimetable);


            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            OnDBNotify(args);

            return result;
        }
        public int InsertUser(DIGET_USERINFO list, bool dbEncrypt)
        {
            //장치사용자가져오기 버튼 클릭시에만 사용함
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SAVE";


            //if (dbEncrypt)
            //{
            //    if (list.userFpdata1 != null)
            //        list.userFpdata1 = Encrypt.AES_packet_enc(list.userFpdata1, (uint)list.userFpdata1.Length, 4000);

            //    if (list.userFpdata2 != null)
            //        list.userFpdata2 = Encrypt.AES_packet_enc(list.userFpdata2, (uint)list.userFpdata2.Length, 4000);

            //    list.authPW = Encrypt.AES_packet_enc_str(list.authPW);
            //}


            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = DBNull.Value;// list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = DBNull.Value;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = DBNull.Value;//160818 ksw : 0;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.validTimeStart; //160818 ksw: Convert.ToDateTime("1900-01-01 00:00:00");
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.validTimeEnd; //160818 ksw: Convert.ToDateTime("2037-12-31 00:00:00");
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = DBNull.Value;//list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = (object)DBNull.Value;//list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = DBNull.Value;//1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = DBNull.Value;//"";
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = DBNull.Value;//"";
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@uniquePW", SqlDbType.Bit).Value = list.uniquePW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = DBNull.Value;//"";
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@crc", SqlDbType.Int).Value = list.CheckSum;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            //얼굴 저장
            InsertFaceImage(list);

            DIGET_TIMETABLE dbtimetable = new DIGET_TIMETABLE();
            dbtimetable.deviceuserID = list.userID.PadLeft(Define.USERID_SIZE, '0');
            dbtimetable.useType = DBTimetableType.user;
            dbtimetable.dataInYear = list.scheduleData;
            dbtimetable.TimetableType = list.setTimeSchedule;
            dbtimetable.VaildTimeStart = list.validTimeStart;
            dbtimetable.VaildTimeEnd = list.validTimeEnd;
            dbtimetable.nowyear = DateTime.Now.Year.ToString();
            UpdateTimetable(dbtimetable);

            //170120 lms 주석처리 : 없어도 장치사용자가져오기 후 그리드리프레쉬 함
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            //OnDBNotify(args);

            return result;
        }

        public DataTable CheckUser(EModel eModel, DIGET_USERINFO list)
        {
            //장치사용자가져오기 버튼 클릭시에만 사용함
            DataTable result = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SP_CHECK_USER_SELECT";

                cmd.Parameters.Add("@deviceModel", SqlDbType.Int).Value = eModel;
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
                cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
                cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
                cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
                cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
                cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
                cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
                cmd.Parameters.Add("@uniquePW", SqlDbType.Bit).Value = list.uniquePW;
                cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
                cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result = ExecuteAdapterDt(cmd);
            }
            catch (Exception)
            {
            }
            return result;
        }

        public int InsertFaceImage(DIGET_USERINFO stUserInfo)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
            result = ExecuteNonQuery(cmd);

            //face_count만큼 thumnailimage와 faceimage insert
            for (int i = 0; i < stUserInfo.userFaceThumbnail.Count; i++)
            {
                cmd = new SqlCommand();
                cmd.CommandText = "SP_FACEIMAGE_INSERT";
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
                cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 0; //0:thumbnail, 1:face
                cmd.Parameters.Add("@sort", SqlDbType.Int).Value = i;
                MemoryStream ms = new MemoryStream(stUserInfo.userFaceThumbnail[i]);
                cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = ms.ToArray(); //Image.FromStream(ms);
                //cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = stUserInfo.Face_thumbnail_buf[i];
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result = ExecuteNonQuery(cmd);
            }
            //face_count만큼 thumnailimage와 faceimage insert
            for (int i = 0; i < stUserInfo.userFacedata.Count; i++)
            {
                cmd = new SqlCommand();
                cmd.CommandText = "SP_FACEIMAGE_INSERT";
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
                cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 1; //0:thumbnail, 1:face
                cmd.Parameters.Add("@sort", SqlDbType.Int).Value = i;
                MemoryStream ms = new MemoryStream(stUserInfo.userFacedata[i]);
                //cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = Image.FromStream(ms);
                cmd.Parameters.Add("@faceDataImage", SqlDbType.VarBinary).Value = stUserInfo.userFacedata[i];
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result = ExecuteNonQuery(cmd);
            }
            return result;
        }
        public int InsertFaceImage(DIGET_USERINFO_EX stUserInfo)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
            result = ExecuteNonQuery(cmd);

            //face_count만큼 thumnailimage와 faceimage insert
            for (int i = 0; i < stUserInfo.userFaceThumbnail.Count; i++)
            {
                cmd = new SqlCommand();
                cmd.CommandText = "SP_FACEIMAGE_INSERT";
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
                cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 0; //0:thumbnail, 1:face
                cmd.Parameters.Add("@sort", SqlDbType.Int).Value = i;
                MemoryStream ms = new MemoryStream(stUserInfo.userFaceThumbnail[i]);
                cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = ms.ToArray(); //Image.FromStream(ms);
                //cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = stUserInfo.Face_thumbnail_buf[i];
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result = ExecuteNonQuery(cmd);
            }
            //face_count만큼 thumnailimage와 faceimage insert
            for (int i = 0; i < stUserInfo.userFacedata.Count; i++)
            {
                cmd = new SqlCommand();
                cmd.CommandText = "SP_FACEIMAGE_INSERT";
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = stUserInfo.userID.PadLeft(Define.USERID_SIZE, '0');
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = stUserInfo.userType;
                cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 1; //0:thumbnail, 1:face
                cmd.Parameters.Add("@sort", SqlDbType.Int).Value = i;
                MemoryStream ms = new MemoryStream(stUserInfo.userFacedata[i]);
                //cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = Image.FromStream(ms);
                cmd.Parameters.Add("@faceDataImage", SqlDbType.VarBinary).Value = stUserInfo.userFacedata[i];
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result = ExecuteNonQuery(cmd);
            }
            return result;
        }
        public int SaveUserbyExcel(DIGET_USERINFO_EX list)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_EXCEL_SAVE";
            //기존 아이디가 있으면 덮어씌우고, 없으면 insert.. 
            //엑셀에 없는 값들은 없는대로 덮어쓴다.

            //if (dbEncrypt)
            //{
            //    if (list.userFpdata1 != null)
            //        list.userFpdata1 = Encrypt.AES_packet_enc(list.userFpdata1, (uint)list.userFpdata1.Length, 4000);

            //    if (list.userFpdata2 != null)
            //        list.userFpdata2 = Encrypt.AES_packet_enc(list.userFpdata2, (uint)list.userFpdata2.Length, 4000);

            //    list.authPW = Encrypt.AES_packet_enc_str(list.authPW);
            //}

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            //cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //20170629 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;

            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int SaveUserbySync(DIGET_USERINFO_EX list)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SYNC_SAVE";
            //기존 아이디가 있으면 덮어씌우고, 없으면 insert.. 
            //엑셀에 없는 값들은 없는대로 덮어쓴다.

            //if (dbEncrypt)
            //{
            //    if (list.userFpdata1 != null)
            //        list.userFpdata1 = Encrypt.AES_packet_enc(list.userFpdata1, (uint)list.userFpdata1.Length, 4000);

            //    if (list.userFpdata2 != null)
            //        list.userFpdata2 = Encrypt.AES_packet_enc(list.userFpdata2, (uint)list.userFpdata2.Length, 4000);

            //    list.authPW = Encrypt.AES_packet_enc_str(list.authPW);
            //}

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            //cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //20170629 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;
            cmd.Parameters.Add("@SaveAccess", SqlDbType.NVarChar).Value = list.SaveAccess;
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;

            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            OnDBNotify(args);
            return result;
        }

        public DataTable SelectCheckDeviceAfterSaveUser(DIGET_USERINFO_EX list,string userGroupName)
        {
            //총 장치가 100개일때 tb_userdevicelink 의 변경 여부를 체크해서 추가해야 될 장치에 chk=1, 삭제해야 될 장치는 0을 보내준다
            //chk 1 갯수와 chk 0 갯수를 더해도 전체 장치의 숫자가 되지 않는다
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SAVE_CHK_DEVICE_SELECT";           

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            //cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //20170629 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;
            cmd.Parameters.Add("@SaveAccess", SqlDbType.NVarChar).Value = list.SaveAccess;
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = userGroupName;

            DataTable result = ExecuteAdapterDt(cmd);
                        
            return result;
        }
        public DataTable SelectCheckDeviceAfterSaveUser_Healthmax(DIGET_USERINFO_EX list, string userGroupName)
        {
            //총 장치가 100개일때 tb_userdevicelink 의 변경 여부를 체크해서 추가해야 될 장치에 chk=1, 삭제해야 될 장치는 0을 보내준다
            //chk 1 갯수와 chk 0 갯수를 더해도 전체 장치의 숫자가 되지 않는다
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SAVE_CHK_DEVICE_HM_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            //cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //20170629 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;
            cmd.Parameters.Add("@SaveAccess", SqlDbType.NVarChar).Value = list.SaveAccess;
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = userGroupName;

            DataTable result = ExecuteAdapterDt(cmd);

            return result;
        }
        public DataTable SelectCheckDeviceAfterSaveUser_HDU(DIGET_USERINFO_EX list, string userGroupName)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SAVE_CHK_DEVICE_HDU_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userTelNumber", SqlDbType.NVarChar).Value = list.userTelNumber;
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@userInDay", SqlDbType.DateTime).Value = list.userInDay;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = list.userType;
            cmd.Parameters.Add("@userStatus", SqlDbType.Int).Value = list.userStatus;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1 == null ? (object)DBNull.Value : list.userCardNo1;
            cmd.Parameters.Add("@userCardNo2", SqlDbType.VarBinary).Value = list.userCardNo2 == null ? (object)DBNull.Value : list.userCardNo2;
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = list.userFpdata1 == null ? (object)DBNull.Value : list.userFpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = list.userFpdata2 == null ? (object)DBNull.Value : list.userFpdata2;
            //cmd.Parameters.Add("@userImage", SqlDbType.VarBinary).Value = list.userImage == null ? (object)DBNull.Value : list.userImage;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = list.loginID;
            cmd.Parameters.Add("@loginPW", SqlDbType.NVarChar).Value = list.loginPW;
            cmd.Parameters.Add("@authPW", SqlDbType.NVarChar).Value = list.authPW;
            cmd.Parameters.Add("@userEmail", SqlDbType.NVarChar).Value = list.userEmail;
            cmd.Parameters.Add("@guardType", SqlDbType.Int).Value = list.guardType;
            cmd.Parameters.Add("@timeTableUse", SqlDbType.Int).Value = list.setTimeSchedule;
            cmd.Parameters.Add("@VaildTimeStart", SqlDbType.DateTime).Value = list.validTimeStart;  //20170629 추가
            cmd.Parameters.Add("@VaildTimeEnd", SqlDbType.DateTime).Value = list.validTimeEnd;
            cmd.Parameters.Add("@SaveAccess", SqlDbType.NVarChar).Value = list.SaveAccess;
            cmd.Parameters.Add("@memo", SqlDbType.NVarChar).Value = list.memo;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = userGroupName;
            DataTable result = ExecuteAdapterDt(cmd);

            return result;
        }
        
        public int SaveUserbyAJ(DIGET_USERINFO_EX list)
        {//아주대병원
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_AJ_SAVE";
            //없는 아이디면 tb_userdevicelink에 모든 장치랑 연결시켜놓는다.
            //있는 아이디면 이름만 변경    
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = list.userName;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = list.userNumber;
            cmd.Parameters.Add("@userCardNo1", SqlDbType.VarBinary).Value = list.userCardNo1;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            OnDBNotify(args);
            return result;
        }

        public int UpdateUserFPByID(string userid, byte[] fpdata1, byte[] fpdata2, bool dbEncrypt)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_FP_UPDATE";

            //if (dbEncrypt)
            //{
            //    if (fpdata1 != null)
            //        fpdata1 = Encrypt.AES_packet_enc(fpdata1, (uint)fpdata1.Length, 4000);

            //    if (fpdata2 != null)
            //        fpdata2 = Encrypt.AES_packet_enc(fpdata2, (uint)fpdata2.Length, 4000);
            //}

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userFpdata1", SqlDbType.VarBinary).Value = fpdata1;
            cmd.Parameters.Add("@userFpdata2", SqlDbType.VarBinary).Value = fpdata2;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateUserRFByID(string userid, byte[] rfdata1, byte[] rfdata2)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CARD_UPDATE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0'); ;
            cmd.Parameters.Add("@userRfdata1", SqlDbType.VarBinary).Value = rfdata1;
            cmd.Parameters.Add("@userRfdata2", SqlDbType.VarBinary).Value = rfdata2;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateUserFaceByID(string userid, EUserType usertype, byte[] faceimage, byte[] facetemplate, int sort)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();

            cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_INSERT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = usertype;
            cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 0; //0:thumbnail, 1:face
            cmd.Parameters.Add("@sort", SqlDbType.Int).Value = sort;
            cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = faceimage;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_INSERT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = usertype;
            cmd.Parameters.Add("@imageType", SqlDbType.Int).Value = 1; //0:thumbnail, 1:face
            cmd.Parameters.Add("@sort", SqlDbType.Int).Value = sort;
            cmd.Parameters.Add("@faceDataImage", SqlDbType.Image).Value = facetemplate;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;

        }
        public int UpdateUserByID(DIGET_USERINFO_EX list, bool dbEncrypt)
        {
            //if (dbEncrypt)
            //{
            //    if (list.userFpdata1 != null)
            //        list.userFpdata1 = Encrypt.AES_packet_enc(list.userFpdata1, (uint)list.userFpdata1.Length, 4000);

            //    if (list.userFpdata2 != null)
            //        list.userFpdata2 = Encrypt.AES_packet_enc(list.userFpdata2, (uint)list.userFpdata2.Length, 4000);

            //    list.authPW = Encrypt.AES_packet_enc_str(list.authPW);
            //}


            int result = 0;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "SP_USER_MINIPART_UPDATE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = list.userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = list.departmentID;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = list.positionID;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = list.authMethod;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = list.loginAuthID;
            cmd.Parameters.Add("@userOutDay", SqlDbType.DateTime).Value = list.userOutDay;
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = list.userGroupID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            //사용자 일괄변경시에만 사용함. 
            //170119 lms 만명시 속도 느려짐.없어도 일괄변경 후 gridrefresh를 하기때문에 빼도 됨.
            // 다른 메뉴 클릭 시에도 사용자그리드를 refresh 하기때문에 이벤트 보내지 않아도 됨.
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            //OnDBNotify(args);

            return result;
        }

        public int UpdateUserByloginAuthID(string userID, int loginAuthID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "SP_USER_LOGINAUTHID_UPDATE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = loginAuthID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }

        public int DeleteUser(string userID, string Customizing)
        {
            string spname = "SP_USER_DELETE";
            //if (Customizing == "경북대병원" || Customizing == "바디채널" || Customizing.Contains("한동대")
            //    || Customizing.Contains("아주대병원아카데미팀") || Customizing.Contains("원광대학교"))
            //{
                spname = "SP_USER_EXCEPTACCESS_DELETE";
            //}
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = spname;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);

            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            OnDBNotify(args);
            return result;
        }

        public int DeleteUserList(string userIDlist, string Customizing)
        {
            string spname = "SP_USER_IDLIST_DELETE";
            //if (Customizing == "경북대병원" || Customizing == "바디채널" || Customizing.Contains("한동대"))
            //{
            spname = "SP_USER_IDLIST_EXCEPTACCESS_DELETE"; //방문자는 삭제 안함
            //}
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = spname;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userIDlist;
            result = ExecuteNonQuery(cmd);
            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USER);
            OnDBNotify(args);
            return result;
        }

        public void NotifyDBEvent(string text)
        {
            InfoEventArgs args = new InfoEventArgs(text, DBEvent.USER);
            OnDBNotify(args);
        }

        public int SelectUserType(string userID)
        {
            int usertype = -1;  //사용자타입(0:일반,1관리자,2:순찰자,3:방문자) 사용자 없음 -1
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTYPE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);

            if (dt.Rows.Count > 0)
                usertype = (int)dt.Rows[0]["userType"];

            return usertype;
        }

        //항목설정
        public DataTable SelectCoustomColumns(int menuValue)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GRIDVISIBLE_SELECT";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            cmd.Parameters.Add("@memuID", SqlDbType.NVarChar).Value = menuValue;

            return ExecuteAdapterDt(cmd);
        }

        public int SaveCoustomColumns(int menuValue, string[] menuNames, bool[] menuVisibles, bool[] menuLocks, int[] menuWidths)
        {
            int result = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GRIDVISIBLE_SAVE";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            cmd.Parameters.Add("@memuID", SqlDbType.NVarChar).Value = menuValue.ToString();

            cmd.Parameters.Add("@columnsNmSort", SqlDbType.NVarChar).Value = makeString(menuNames, ',');
            cmd.Parameters.Add("@columnsVisible", SqlDbType.NVarChar).Value = makeString(menuVisibles, ',');
            cmd.Parameters.Add("@columnsLock", SqlDbType.NVarChar).Value = makeString(menuLocks, ',');
            cmd.Parameters.Add("@columnsWidth", SqlDbType.NVarChar).Value = makeString(menuWidths, ',');

            result = ExecuteNonQuery(cmd);

            return result;
        }
        public int DeleteGridVisible(int menuValue)
        {
            int result = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GRIDVISIBLE_DELETE";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            cmd.Parameters.Add("@memuID", SqlDbType.NVarChar).Value = menuValue.ToString();

            result = ExecuteNonQuery(cmd);

            return result;
        }

        public double GetMaxUserID(string Customizing = "", long startid = 1, int ismax = 0, long endid = 9999999999999999)
        {
            if (startid <= 1)
            {
                if (Customizing.Contains("한동대"))
                {
                    //방문자=30000001부터
                    startid = 1001;
                    endid = 8000;
                    ismax = 1;
                }
                else if (Customizing.Contains("KNUH") || Customizing.Contains("경북대병원"))
                {
                    startid = 1;
                    ismax = 1;
                }
                else if (Customizing.Contains("원광대학교"))
                {
                    startid = 1001;
                    ismax = 1;
                }
            }
            if (Customizing == "광주희망병원")
            {
                startid = 80000001;
            }
            //[SP_DEVICEID_MAX]
            double nUserID = 1;
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERID_MAX";
            cmd.Parameters.Add("@startid", SqlDbType.BigInt).Value = startid;
            cmd.Parameters.Add("@endid", SqlDbType.BigInt).Value = endid;
            cmd.Parameters.Add("@ismax", SqlDbType.Int).Value = ismax; //0:빈값, 1:max+1

            dt = ExecuteAdapterDt(cmd);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["Column1"] == DBNull.Value)
                        nUserID = 1;
                    else
                        nUserID = Convert.ToInt64(dt.Rows[0]["Column1"].ToString());
                    //int.TryParse(dt.Rows[0]["deviceID"].ToString(), out nDeviceID);
                }
            }
            catch (Exception ex)
            {

            }
            return nUserID;
        }

        private string makeString<T>(T[] array, char separator)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var val in array)
            {
                if (val is bool)
                    sb.Append(Convert.ToInt32(val));
                else
                    sb.Append(val);
                sb.Append(separator);
            }
            //string result = sb.ToString().Substring(0, sb.ToString().Length - 1);
            //Console.WriteLine("makeString Result : {0}", result);
            return sb.ToString().Substring(0, sb.ToString().Length - 1);
        }

        #endregion

        #region 사용자 실시간 화면
        public DataTable SelectUseLiveSetting(ELiveType liveType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LIVESETING_SELECT";
            cmd.Parameters.Add("@loginid", SqlDbType.NVarChar).Value = Global.LoginID;
            cmd.Parameters.Add("@col7", SqlDbType.Int).Value = liveType;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public int SaveUseLiveSetting(int index, bool isShowUserInfo, bool isShowFilterInfo, bool isShowMap, bool isShowDeviceInfo, bool isShowLogInfo, ELiveType liveType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LIVESETING_SAVE";
            cmd.Parameters.Add("@col1", SqlDbType.Int).Value = index;
            cmd.Parameters.Add("@col2", SqlDbType.Int).Value = Convert.ToInt32(isShowUserInfo);
            cmd.Parameters.Add("@col3", SqlDbType.Int).Value = Convert.ToInt32(isShowFilterInfo);
            cmd.Parameters.Add("@col4", SqlDbType.Int).Value = Convert.ToInt32(isShowMap);
            cmd.Parameters.Add("@col5", SqlDbType.Int).Value = Convert.ToInt32(isShowDeviceInfo);
            cmd.Parameters.Add("@col6", SqlDbType.Int).Value = Convert.ToInt32(isShowLogInfo);
            cmd.Parameters.Add("@col7", SqlDbType.Int).Value = liveType;
            cmd.Parameters.Add("@col8", SqlDbType.Int).Value = 0;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;

            return ExecuteNonQuery(cmd);
        }
        #endregion

        #region 사용자그룹정보
        public DataTable SelectUserGroupByID(int UserGroup)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroup;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserGroupByName(string UserGroupName)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = UserGroupName;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public List<DIGET_USERGROUP> SelectUserGroupList()
        {
            List<DIGET_USERGROUP> list = new List<DIGET_USERGROUP>();
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DIGET_USERGROUP lt = new DIGET_USERGROUP();

                    lt.userGroupID = string.IsNullOrEmpty(dr["userGroupID"].ToString()) ? 0 : (int)dr["userGroupID"];
                    lt.userGroupName = dr["userGroupName"].ToString();
                    lt.parentGroupID = string.IsNullOrEmpty(dr["parentGroupID"].ToString()) ? 0 : (int)dr["parentGroupID"];
                    lt.userGroupType = string.IsNullOrEmpty(dr["userGroupType"].ToString()) ? 0 : (int)dr["userGroupType"];
                    lt.depth = string.IsNullOrEmpty(dr["lvl"].ToString()) ? 0 : (int)dr["lvl"];

                    list.Add(lt);
                }
            }
            return list;
        }
        public int InsertUserGroup(string UserGroupName, int parentGroupID, int UserGroupType, string note)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_INSERT";
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = UserGroupName;
            cmd.Parameters.Add("@parentGroupID", SqlDbType.Int).Value = parentGroupID;
            cmd.Parameters.Add("@userGroupType", SqlDbType.Int).Value = UserGroupType;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);


            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            OnDBNotify(args);
            return result;
        }
        public int UpdateUserGroup(int UserGroupID, string UserGroupName, int parentGroupID, int UserGroupType, string note)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_UPDATE";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = UserGroupName;
            cmd.Parameters.Add("@parentGroupID", SqlDbType.Int).Value = parentGroupID;
            cmd.Parameters.Add("@userGroupType", SqlDbType.Int).Value = UserGroupType;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            OnDBNotify(args);
            return result;
        }
        public int DeleteUserGroup(int UserGroupID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_DELETE";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            result = ExecuteNonQuery(cmd);


            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            OnDBNotify(args);
            return result;
        }
        #endregion

        #region TB_USERGROUPLINK 사용자그룹연결
        public DataTable SelectUserGroupInChildByID(int UserGroupID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserGroupAllChildByID(int UserGroupID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_LINK_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserGroupNotInChildByID(int UserGroupID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUP_NOTLINK_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public bool SelectUserGroupInChildByLevel(int UserGroupID, string userID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_PARENT_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');

            bool ret = (bool)ExecuteScalar(cmd);

            return ret;
        }
        public DataTable SelectUserGroupLinkbyUserID(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_ID_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserGroupLinkbyUserGroupName(string userGroupName)//,로 구분됨
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_NAME_SELECT";
            cmd.Parameters.Add("@userGroupName", SqlDbType.NVarChar).Value = userGroupName;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int InsertUserGroupInUser(int UserGroupID, string userID, string note)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_INSERT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = UserGroupID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            //이벤트 발생 시 사용자 저장 -> 사용자그룹 저장에서 foreach 오류
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            //OnDBNotify(args);

            return result;
        }
        public int DeleteUserGroupInUser(int userGroupID, string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_DELETE";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = userGroupID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);

            InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            OnDBNotify(args);

            return result;
        }
        public int DeleteUserGroupbyUserID(string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPLINK_ID_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);
            //usergrouplink 저장 시 삭제후 저장하므로 OnDBNotify 이벤트 처리하면 안됨
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            //OnDBNotify(args);

            return result;
        }
        #endregion
        #region 사용자그룹_장치그룹 연결
        public DataTable SelectUserGroupDeviceGroupLinkbyUserID(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPDEVICEGROUPLINK_USERID_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0'); ;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserGroupDeviceGroupLinkbyUserGroupID(int userGroupID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPDEVICEGROUPLINK_USERGROUPID_SELECT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = userGroupID;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int InsertUserGroupDeviceGroup(int userGroupID, int deviceGroupID, string note)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPDEVICEGROUPLINK_INSERT";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = userGroupID;
            cmd.Parameters.Add("@deviceGroupID", SqlDbType.Int).Value = deviceGroupID;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            //이벤트 발생 시 사용자 저장 -> 사용자그룹 저장에서 foreach 오류
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            //OnDBNotify(args);

            return result;
        }

        public int DeleteUserGroupDeviceGroupbyUserGroupID(int userGroupID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERGROUPDEVICEGROUPLINK_USERGROUPID_DELETE";
            cmd.Parameters.Add("@userGroupID", SqlDbType.Int).Value = userGroupID;
            result = ExecuteNonQuery(cmd);
            //usergrouplink 저장 시 삭제후 저장하므로 OnDBNotify 이벤트 처리하면 안됨
            //InfoEventArgs args = new InfoEventArgs(cmd.CommandText, DBEvent.USERGROUP);
            //OnDBNotify(args);

            return result;
        }
        #endregion
        #region TB_USERDEVICELINK  사용자장치연결
        public DataTable SelectUserTabDeviceList(string userID = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TABGRID_SELECT";  //전체 장치가 다 나오고 userID랑 연결되어 있으면 chk=true
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserTabDeviceCMSList(string userID = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TABGRID_CMS_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);//chk가 false로 옴

            return dt;
        }

        public DataTable SelectUserTimeTableDeviceList()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TIMETABLE_DEVICE_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserInDeviceByUserID(string userID, int deviceID = -1)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectDevicesSendUserIDs(string userIDList)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_TABGRID_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userIDList;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserAllData(string userID, EUserType userType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_ALLDATA_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = userType;

            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserInDeviceByDeviceID(int deviceID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_DEVICE_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);

            //datatable을 st_user로 바로 변환되도록...

            /*
            DB_USER user = new DB_USER();
            if (dt.Rows.Count > 0)
            {
                user.userID = dt.Rows[0]["userID"].ToString();
                user.userName = dt.Rows[0]["userName"].ToString();
                user.departmentID = String.IsNullOrEmpty(dt.Rows[0]["departmentID"].ToString()) ? -1 : (int)dt.Rows[0]["departmentID"];
                user.userNumber = String.IsNullOrEmpty(dt.Rows[0]["userNumber"].ToString()) ? "" : dt.Rows[0]["userNumber"].ToString();
                user.departmentName = String.IsNullOrEmpty(dt.Rows[0]["departmentName"].ToString()) ? "" : dt.Rows[0]["departmentName"].ToString();
                user.positionID = String.IsNullOrEmpty(dt.Rows[0]["positionID"].ToString()) ? -1 : (int)dt.Rows[0]["positionID"];

                user.authMethod = String.IsNullOrEmpty(dt.Rows[0]["authMethod"].ToString()) ? -1 : (int)dt.Rows[0]["authMethod"];
                if (!String.IsNullOrEmpty(dt.Rows[0]["userInDay"].ToString()))
                {
                    user.userInDay = DateTime.Parse(dt.Rows[0]["userInDay"].ToString());
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["userOutDay"].ToString()))
                {
                    user.userOutDay = DateTime.Parse(dt.Rows[0]["userOutDay"].ToString());
                }
                user.userType = String.IsNullOrEmpty(dt.Rows[0]["userType"].ToString()) ? -1 : (int)dt.Rows[0]["userType"];
                user.userStatus = String.IsNullOrEmpty(dt.Rows[0]["userStatus"].ToString()) ? -1 : (int)dt.Rows[0]["userStatus"];   //0정상 1휴직 2퇴직
                user.authPW = dt.Rows[0]["authPW"].ToString();


                int count = 0;
                byte[] temp1 = dt.Rows[0]["userCardNo1"] == DBNull.Value ? null : (byte[])dt.Rows[0]["userCardNo1"];
                if (temp1 != null && temp1.Length > 0)
                {
                    user.userCardNo1 = Enumerable.Concat(temp1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - temp1.Length))
                                .ToArray();
                    count++;
                }
                //user.userCardNo1 = Enumerable
                //            .Repeat<Byte>(0, Define.RFID_SIZE - temp1.Length)
                //            .Concat(temp1)
                //            .ToArray();

                byte[] temp2 = dt.Rows[0]["userCardNo2"] == DBNull.Value ? null : (byte[])dt.Rows[0]["userCardNo2"];
                if (temp2 != null && temp2.Length > 0)
                {
                    user.userCardNo2 = Enumerable.Concat(temp2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - temp2.Length))
                            .ToArray();
                    count++;
                }
                //user.userCardNo2 = Enumerable
                //            .Repeat<Byte>(0, Define.RFID_SIZE - temp2.Length)
                //            .Concat(temp2)
                //            .ToArray();



                user.userCardCount = count;


                user.userFpdata1 = dt.Rows[0]["userFpdata1"] == DBNull.Value ? null : (byte[])dt.Rows[0]["userFpdata1"];
                user.userFpdata2 = dt.Rows[0]["userFpdata2"] == DBNull.Value ? null : (byte[])dt.Rows[0]["userFpdata2"];

                count = 0;
                if (user.userFpdata1 != null && user.userFpdata1.Length > 0)
                    count++;

                if (user.userFpdata2 != null && user.userFpdata2.Length > 0)
                    count++;

                user.userFPCount = count;
                user.userImage = null;

                user.loginAuthID = 1;  //프로그램 권한 코드가 정해지지않음, 예시로 1 넣음

                user.loginID = "";
                user.loginPW = "";
                user.userEmail = "";
                user.timeTableUse = Convert.ToInt32(dt.Rows[0]["timetableUse"].ToString());//0;
                user.guardType = Convert.ToInt32(dt.Rows[0]["guardType"].ToString());
                user.reguserid = Global.LoginID;

                cmd = new SqlCommand();
                cmd.CommandText = "SP_FACEIMAGE_SELECT";
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = dt.Rows[0]["userID"].ToString();
                cmd.Parameters.Add("@userType", SqlDbType.Int).Value = dt.Rows[0]["userType"].ToString();
                dt = ExecuteAdapterDt(cmd);
                //ImageConverter imgConv = new ImageConverter();
                foreach (DataRow dr in dt.Rows)
                {
                    if ((int)dr["imageType"] == 0) //thumbnail
                    {
                        user.userFaceThumbnail.Add((byte[])dr["faceDataImage"]);
                        //                        user.userFaceThumbnail.Add((byte[])imgConv.ConvertTo((Image)dr["faceDataImage"], typeof(byte[])));
                    }
                    else
                    {
                        user.userFacedata.Add((byte[])dr["faceDataImage"]);
                        //                        user.userFacedata.Add((byte[])imgConv.ConvertTo((Image)dr["faceDataImage"], typeof(byte[])));
                    }
                }
            }


            return user;
            */

            return dt;
        }
        public DataTable SelectUserFace(string userID, EUserType userType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FACEIMAGE_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = userType;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int InsertUserInDevice(int deviceID, string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_INSERT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserInDevice(int deviceID, string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_DELETE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = (userID==""?userID:userID.PadLeft(Define.USERID_SIZE, '0'));
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserInDeviceByDeviceID(int deviceID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_DELETE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserInDeviceByuserID(string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDEVICELINK_DELETE";
            //cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion

        #region TB_USERPHONELINK  사용자폰북장치연결
        public DataTable SelectUserPhoneInDeviceByUserID(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserPhoneInDeviceByDeviceID(int deviceID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int InsertUserPhoneInDevice(int deviceID, string userID, bool isInfo)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_INSERT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@isInfo", SqlDbType.Int).Value = Convert.ToInt32(isInfo);
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserPhoneInDevice(int deviceID, string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_DELETE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserPhoneInDeviceByDeviceID(int deviceID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_DELETE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = "";
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserPhoneInDeviceByuserID(string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERPHONELINK_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID.PadLeft(Define.USERID_SIZE, '0');
            result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion

        #region 아주대병원 아카데미팀
        public DataTable SelectUserTempAJ()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_AJ_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public int UpdateUserTempAJ(string userID, string gubun)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_AJ_UPDATE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;//사번
            cmd.Parameters.Add("@Gubun", SqlDbType.NVarChar).Value = gubun;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion
        #region TB_UserTemp 사용자동기화 임시테이블(바디채널)
        public DataTable SelectUserTemp()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public int DeleteUserTemp(string UserID,DateTime erpRegDate)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.BigInt).Value = Convert.ToInt64(UserID);
            cmd.Parameters.Add("@erpRegdate", SqlDbType.DateTime).Value = erpRegDate;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion
        public int InsertUserTempWKU(string studentno, string issueseq, string namestudentkor, string sex, string namedept
            , string namebuild, string roomno,string cardno,byte[] cardnobyte)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_WKU_INSERT";
            cmd.Parameters.Add("@studentno", SqlDbType.NVarChar).Value = studentno;//사번
            cmd.Parameters.Add("@issueseq", SqlDbType.NVarChar).Value = issueseq;
            cmd.Parameters.Add("@namestudentkor", SqlDbType.NVarChar).Value = namestudentkor;
            cmd.Parameters.Add("@sex", SqlDbType.NVarChar).Value = sex;
            cmd.Parameters.Add("@namedept", SqlDbType.NVarChar).Value = namedept;
            cmd.Parameters.Add("@namebuild", SqlDbType.NVarChar).Value = namebuild;
            cmd.Parameters.Add("@roomno", SqlDbType.NVarChar).Value = roomno;
            cmd.Parameters.Add("@cardno", SqlDbType.NVarChar).Value = cardno;
            cmd.Parameters.Add("@cardnobyte", SqlDbType.VarBinary).Value = cardnobyte;
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public int DeleteUserTempWKU()
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_WKU_DELETE";
            result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectUserTempWKU()
        {
            //tb_user와 비교 후 변경된것만 select
            //비교칼럼 : 이름, 카드번호, 성별로 사용자그룹 체크, 스케줄 (운영)이 아닌것
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_WKU_CHANGE_SELECT";
            cmd.CommandTimeout = 300;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        #region TB_DELUSER
        //한동대(산학협력단)에서 사용
        //url에서 받아온 학번을 TB_DELUSER에 넣는다. 500개씩 입력,로 구분
        public int InsertTbDelUser(string UserNumberlist)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_IDLIST_INSERT";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = UserNumberlist;
            result = ExecuteNonQuery(cmd);
            return result;
        }

        //오라클에서 새로 학생정보 받아올때 tb_deluser삭제한다
        public int DeleteTbDelUser()
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DELUSER_DELETE";
            result = ExecuteNonQuery(cmd);
            return result;
        }
        //tb_deluser에는 없고 tb_user에 있는 사용자리스트
        public DataTable SelectUserDelList()
        {
            //select userid
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDELLIST_SELECT";
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        public DataTable SelectUserDelList_Hanseo()
        {
            //select userid
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERDELLIST_HANSEO_SELECT"; //사번이 없으면 안가져옴
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }
        #endregion

        public DataTable SelectUserScheduleYearExcel(int usetype, string nowyear)
        {
            //select userid
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SCHEDULE_YEAR_EXCEL_SELECT ";
            cmd.Parameters.Add("@useType", SqlDbType.Int).Value = usetype;//사용타입(0 장치, 1 사용자, 2 방문자, 3 회원)
            cmd.Parameters.Add("@nowyear ", SqlDbType.VarChar).Value = nowyear;
            dt = ExecuteAdapterDt(cmd);

            return dt;
        }

        public DataTable SelectUserGroupLinkDeviceIDSelect(int deviceID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GROUPLINK_DEVICEID_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserGroupLinkElevDeviceIDListSelect(string deviceIDList)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_GROUPLINK_ELEV_DEVICEIDLIST_SELECT";
            cmd.Parameters.Add("@deviceIDList", SqlDbType.VarChar).Value = deviceIDList;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserTempHistory(string search)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_HISTORY_SELECT";
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectUserTempSunHospital(DateTime start, DateTime end, string search)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_SUNHOSP_SELECT";
            cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserbyCardData(byte[] rfidData)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CARDNO_SELECT";
            cmd.Parameters.Add("@cardno", SqlDbType.VarBinary).Value = rfidData;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public int SaveUserRequest(string userid, string schedulenote, string devicenote, string note = "")
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_REQUEST_SAVE";
            cmd.Parameters.Add("@userid", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0'); ;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@schedulenote", SqlDbType.NVarChar).Value = schedulenote;
            cmd.Parameters.Add("@devicenote", SqlDbType.NVarChar).Value = devicenote;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            return ExecuteNonQuery(cmd);
        }
        public int SaveUserRequestApproval(string userid, string note = "")
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_REQUEST_APPROVAL_SAVE";
            cmd.Parameters.Add("@userid", SqlDbType.NVarChar).Value = userid.PadLeft(Define.USERID_SIZE, '0'); ;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = note;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            return ExecuteNonQuery(cmd);
        }

        public DataTable SelectUserRequest(DateTime start, DateTime end, string search, int gubun)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_REQUEST_SELECT";
            cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;
            cmd.Parameters.Add("@gubun", SqlDbType.Int).Value = gubun;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserTimetableTypeByDevice(DateTime start, DateTime end)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TIMETABLETYPE_BYDEVICE_SELECT";
            cmd.Parameters.Add("@startday", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@endday", SqlDbType.DateTime).Value = end;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserHistory(DateTime start, DateTime end, string search = null)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_HISTORY_SELECT";
            cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;
            //cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #region 독서실용 저장 프로시저
        /// <summary>
        /// 독서실 결제/환불 저장 프로시저 
        /// </summary>
        /// <param name="userID">사용자 ID - 16자리</param>
        /// <param name="enrollmentType">등록 타입 (현장, 사전)</param>
        /// <param name="enrollmentDate">등록 시각</param>
        /// <param name="paymentType">프로세스 방식</param>
        /// <param name="startDate">사용 기간 (시작일)</param>
        /// <param name="endDate">사용 기간 (종료일)</param>
        /// <param name="seatID">좌석 번호</param>
        /// <param name="roomID">좌석 번호</param>
        /// <param name="roomType">좌석 번호</param>
        /// <param name="payment">결제 금액</param>
        /// <param name="inmoney">투입 금액</param>
        /// <param name="outmony">배출 금액</param>
        /// <param name="cardYN">결제 수단</param>
        /// <param name="receiptYN">영수증 출력 여부</param>
        /// <param name="refundpaymentID">환불된 결제 코드</param>
        /// <returns></returns>

        public int SavePaymentRR(
            string userID,
            int enrollmentType,
            DateTime enrollmentDate,
            int prcessType,
            DateTime startDate,
            DateTime endDate,
            int seatID,
            int roomID,
            int roomType,
            int payment,
            int inmoney,
            int outmony,
            int cardYN,
            int receiptYN,
            int refundYN = 0,
            int refundpaymentID = 0)
        {

            return SavePaymentRR(userID,
                                 enrollmentType,
                                 enrollmentDate,
                                 prcessType,
                                 startDate,
                                 endDate,
                                 seatID,
                                 roomID,
                                 roomType,
                                 payment,
                                 inmoney,
                                 outmony,
                                 cardYN,
                                 receiptYN,
                                 null,
                                 null,
                                 null,
                                 null,
                                 null,
                                 null,
                                 "",
                                 refundYN,
                                 refundpaymentID);
        }

        public int SavePaymentRR(
            string userID,
            int enrollmentType,
            DateTime enrollmentDate,
            int prcessType,
            DateTime startDate,
            DateTime endDate,
            int seatID,
            int roomID,
            int roomType,
            int payment,
            int inmoney,
            int outmony,
            int cardYN,
            int receiptYN,
            byte[] cardNumber,
            byte[] memberNumber,
            byte[] approvalNumber,
            byte[] approvalTime,
            byte[] issuerName,
            byte[] acquirerName,
            string approvalNumberWeb,
            int refundYN = 0,
            int refundpaymentID = 0)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_SAVE";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@enrollmentType", SqlDbType.Int).Value = enrollmentType;
            cmd.Parameters.Add("@enrollmentDate", SqlDbType.DateTime).Value = enrollmentDate;
            cmd.Parameters.Add("@paymentType", SqlDbType.Int).Value = prcessType;
            cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = startDate;
            cmd.Parameters.Add("@endDate", SqlDbType.DateTime).Value = endDate;
            cmd.Parameters.Add("@seatID", SqlDbType.Int).Value = seatID;
            cmd.Parameters.Add("@roomID", SqlDbType.Int).Value = roomID;
            cmd.Parameters.Add("@roomType", SqlDbType.Int).Value = roomType;
            cmd.Parameters.Add("@payment", SqlDbType.Int).Value = payment;
            cmd.Parameters.Add("@inmoney", SqlDbType.Int).Value = inmoney;
            cmd.Parameters.Add("@outmony", SqlDbType.Int).Value = outmony;
            cmd.Parameters.Add("@cardYN", SqlDbType.Int).Value = cardYN;
            cmd.Parameters.Add("@receiptYN", SqlDbType.Int).Value = receiptYN;

            if (cardNumber == null)
                cmd.Parameters.Add("@cardNumber", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@cardNumber", SqlDbType.Binary).Value = cardNumber;

            if (memberNumber == null)
                cmd.Parameters.Add("@memberNumber", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@memberNumber", SqlDbType.Binary).Value = memberNumber;

            if (approvalNumber == null)
                cmd.Parameters.Add("@approvalNumber", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@approvalNumber", SqlDbType.Binary).Value = approvalNumber;

            if (approvalTime == null)
                cmd.Parameters.Add("@approvalTime", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@approvalTime", SqlDbType.Binary).Value = approvalTime;

            if (issuerName == null)
                cmd.Parameters.Add("@issuerName", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@issuerName", SqlDbType.Binary).Value = issuerName;

            if (acquirerName == null)
                cmd.Parameters.Add("@acquirerName", SqlDbType.Binary).Value = new byte[24];
            else
                cmd.Parameters.Add("@acquirerName", SqlDbType.Binary).Value = acquirerName;

            cmd.Parameters.Add("@approvalNumberWeb", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(approvalNumberWeb) ? "" : approvalNumberWeb;
            cmd.Parameters.Add("@refundYN", SqlDbType.Int).Value = refundYN;
            cmd.Parameters.Add("@refundpaymentID", SqlDbType.Int).Value = refundpaymentID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }

        /// <summary>
        /// 사용자 결제/환불 정보 조회 저장 프로시저
        /// </summary>
        /// <param name="userID">사용자 ID - 16자리</param>
        /// <returns></returns>
        public DataTable SelectPaymentRR(string userID, int prcessType = -1)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;

            if (prcessType >= 0)
                cmd.Parameters.Add("@paymentType", SqlDbType.Int).Value = prcessType;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        /// <summary>
        /// 사용자 결제/환불 정보 조회 저장 프로시저
        /// </summary>
        /// <param name="isRefund">환불 여부</param>
        /// <returns></returns>
        public DataTable SelectPaymentRR(DateTime startDate, DateTime endDate, bool isRefund, int prcessType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_SELECT";
            cmd.Parameters.Add("@refundYN", SqlDbType.Int).Value = isRefund ? 1 : 0;

            if (prcessType >= 0)
                cmd.Parameters.Add("@paymentType", SqlDbType.Int).Value = prcessType;

            cmd.Parameters.Add("@searchStartDate", SqlDbType.NVarChar).Value = startDate.ToString("yyyy-MM-dd");
            cmd.Parameters.Add("@searchEndDate", SqlDbType.NVarChar).Value = endDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectPaymentUserRR(DateTime useDate)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENTUSER_RR_SELECT";

            cmd.Parameters.Add("@useDate", SqlDbType.NVarChar).Value = useDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectPaymentUserRRByUserID(DateTime useDate, string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENTUSER_RR_SELECT";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@useDate", SqlDbType.NVarChar).Value = useDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectPaymentUserRRByUserName(DateTime useDate, string userName)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENTUSER_RR_SELECT";

            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = userName;
            cmd.Parameters.Add("@useDate", SqlDbType.NVarChar).Value = useDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectPaymentUserRRByUserPNum(DateTime useDate, string userPNum)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENTUSER_RR_SELECT";

            cmd.Parameters.Add("@userPNum", SqlDbType.NVarChar).Value = userPNum;
            cmd.Parameters.Add("@useDate", SqlDbType.NVarChar).Value = useDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectPaymentRR(bool isRefund, int prcessType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_SELECT";
            cmd.Parameters.Add("@refundYN", SqlDbType.Int).Value = isRefund ? 1 : 0;

            if (prcessType >= 0)
                cmd.Parameters.Add("@paymentType", SqlDbType.Int).Value = prcessType;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public int SavePaymentRRRefundY(int paymentID)
        {
            int result = 0;

            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_REFUNDYN_RR_SAVE";
            cmd.Parameters.Add("@paymentID", SqlDbType.Int).Value = paymentID;
            cmd.Parameters.Add("@refundYN", SqlDbType.Int).Value = 1;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;

            result = ExecuteNonQuery(cmd);
            return result;
        }
        
        public DataTable SelectPaymentRR(DateTime startDate, DateTime endDate, int prcessType)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_SELECT";

            if (prcessType >= 0)
                cmd.Parameters.Add("@paymentType", SqlDbType.Int).Value = prcessType;

            cmd.Parameters.Add("@searchStartDate", SqlDbType.NVarChar).Value = startDate.ToString("yyyy-MM-dd");
            cmd.Parameters.Add("@searchEndDate", SqlDbType.NVarChar).Value = endDate.ToString("yyyy-MM-dd");

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectUserTempRR(string value, bool isUserID = true)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_RR_SELECT";
            if(isUserID)
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = value;
            else
                cmd.Parameters.Add("@userPNum", SqlDbType.NVarChar).Value = value;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        /// <summary>
        /// 날짜에 의한 사용할 수 없는 좌석 정보 조회 저장 프로시저
        /// </summary>
        /// <param name="startDate">시작일</param>
        /// <param name="endDate">종료일</param>
        /// <returns></returns>
        public DataTable SelectUnabledSeatInfoByDate(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_RR_UNABLE_SEATINFO_SELECT";
            cmd.Parameters.Add("@startDate", SqlDbType.NVarChar).Value = startDate.ToString("yyyy-MM-dd");
            cmd.Parameters.Add("@endDate", SqlDbType.NVarChar).Value = endDate.ToString("yyyy-MM-dd");
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        /// <summary>
        /// 사용자 최근 결제 정보 조회 저장 프로시저
        /// </summary>
        /// <param name="userID">사용자 ID - 16자리</param>
        /// <returns></returns>
        public DataTable SelectLastPaymentRR(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_USER_LAST_RR_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public DataTable SelectSeatPaymentRR(string userID)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENT_USER_SEAT_RR_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        /// <summary>
        /// 독서실 사용자 삭제 저장 프로시저
        /// </summary>
        /// <param name="userID">사용자 ID - 16자리</param>
        /// <returns></returns>
        public int DeleteUserRR(string userID)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_RR_DELETE";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            result = ExecuteNonQuery(cmd);
            return result;
        }

        /// <summary>
        /// 독서실 사용자 저장 저장 프로시저
        /// </summary>
        /// <param name="userID">사용자 ID - 16자리</param>
        /// <param name="userName">사용자 이름</param>
        /// <param name="userGender">사용자 성별</param>
        /// <param name="userStudent">사용자 직업</param>
        /// <param name="userPhoneNumner">사용자 잔화번호</param>
        /// <param name="userFpdata">사용자 지문 데이터</param>
        /// <returns></returns>
        public int SaveUserRR(
            string userID,
            string userName,
            int userGender,
            int userStudent,
            string userPhoneNumner,
            string parentPhoneNumner,
            byte[] userFpdata)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERTEMP_RR_SAVE";

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = userName;
            cmd.Parameters.Add("@userGender", SqlDbType.Int).Value = userGender;
            cmd.Parameters.Add("@userStudent", SqlDbType.Int).Value = userStudent;
            cmd.Parameters.Add("@userPNum", SqlDbType.NVarChar).Value = userPhoneNumner;
            cmd.Parameters.Add("@parentPNum", SqlDbType.NVarChar).Value = parentPhoneNumner;
            cmd.Parameters.Add("@userFpdata", SqlDbType.VarBinary).Value = userFpdata;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }

        public int UpdatePaymentUserRR(
            int paymentID,
            DateTime startDate,
            DateTime endDate,
            int seatID,
            int roomType,
            int roomID,
            string userID,
            string userName,
            int userGender,
            string userPhoneNumner,
            string parentPhoneNumner)
        {
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_PAYMENTUSER_RR_UPDATE";
            cmd.Parameters.Add("@paymentID", SqlDbType.Int).Value = paymentID;
            cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = startDate;
            cmd.Parameters.Add("@endDate", SqlDbType.DateTime).Value = endDate;
            cmd.Parameters.Add("@seatID", SqlDbType.Int).Value = seatID;
            cmd.Parameters.Add("@roomType", SqlDbType.Int).Value = roomType;
            cmd.Parameters.Add("@roomID", SqlDbType.Int).Value = roomID;

            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = userName;
            cmd.Parameters.Add("@userGender", SqlDbType.Int).Value = userGender;
            cmd.Parameters.Add("@userPNum", SqlDbType.NVarChar).Value = userPhoneNumner;
            cmd.Parameters.Add("@parentPNum", SqlDbType.NVarChar).Value = parentPhoneNumner;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            result = ExecuteNonQuery(cmd);

            return result;
        }
        
        #endregion

    }
}
