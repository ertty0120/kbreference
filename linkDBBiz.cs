/*=========================================================================================
'   Author :  mslim
'
'   Company:  SHSystem
'
'   Date   :  November 1, 2015
'   
'   Comment:  외부&파일 연동 DB관리 클래스
'=========================================================================================*/
#define debug
//#define BASCP
//#define 개발
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Collections;
using System.Text;
using Shsystem;
using Shsystem.DigetClass;
using System.Threading;
using System.Runtime.InteropServices;
using Oracle.ManagedDataAccess.Client;
using System.Net;
using System.Web.Script.Serialization;
using System.Xml;
using System.Web;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using IBM.Data.DB2.iSeries;
using Emgu.CV.Ocl;


namespace Common.Biz
{
    public class linkDBBiz : BizCommon
    {
        private userBiz userbiz = null;
        private memberBiz memberbiz = null;
        private DepartmentPositionBiz departpositionbiz = null;
        private deviceBiz devicebiz = null;
        private programBiz programbiz = null;
        private syncBiz syncbiz = null;
        private workBiz workbiz = null;

        public linkDBBiz(string server, string uid, string pwd, string catalog)
            : base(server, uid, pwd, catalog) {
                userbiz = new userBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                memberbiz = new memberBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                departpositionbiz = new DepartmentPositionBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                devicebiz = new deviceBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                programbiz = new programBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                syncbiz = new syncBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
                workbiz = new workBiz(this.Server, this.Uid, this.Pwd, this.Catalog);
            }

        
        /// <summary>
        /// 조회
        /// </summary>
        public DataTable SelectLinkDB()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKDB_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public string GetCustomizing()
        {
            string Customizing = "";
            try
            {
                DataTable dt = SelectLinkDB();
                if (dt.Rows.Count == 0)
                    return Customizing;
                DataRow[] drUser = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.USER_db + "'");
                bool bUserUsed = drUser.Length > 0 ? (drUser[0]["linkUse"] != DBNull.Value && (bool)drUser[0]["linkUse"] ? true : false) : false;//0 근태, 1 식수 , 2 사용자
                if (!bUserUsed)
                    return Customizing;
                Customizing = drUser[0]["Customizing"] != DBNull.Value ? drUser[0]["Customizing"].ToString() : "";//경북대병원
            }
            catch
            {
            }
            return Customizing;
        }
        public DataTable SelectLinkColumn()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKCOLUMN_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int SaveLinkDB(DataTable dt)
        {
            int result = 0;
            foreach(DataRow dr in dt.Rows)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SP_LINKDB_SAVE";//gubun체크해서 있으면 update, 없으면 insert

                cmd.Parameters.Add("@gubun", SqlDbType.NVarChar).Value = dr["gubun"].ToString();
                cmd.Parameters.Add("@linkuse", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["linkuse"].ToString()) ? 0 : ((bool)dr["linkuse"] ? 1 : 0);
                cmd.Parameters.Add("@DBGubun", SqlDbType.Int).Value = dr["DBGubun"]==DBNull.Value?0:Convert.ToInt32(dr["DBGubun"].ToString());
                cmd.Parameters.Add("@IP", SqlDbType.NVarChar).Value = dr["IP"].ToString();
                cmd.Parameters.Add("@Port", SqlDbType.NVarChar).Value = dr["Port"].ToString();
                cmd.Parameters.Add("@ID", SqlDbType.NVarChar).Value = dr["ID"].ToString();
                cmd.Parameters.Add("@PW", SqlDbType.NVarChar).Value = dr["PW"].ToString();
                cmd.Parameters.Add("@DBName", SqlDbType.NVarChar).Value = dr["DBName"].ToString();
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = dr["TableName"].ToString();
                cmd.Parameters.Add("@Customizing", SqlDbType.NVarChar).Value = dr["Customizing"].ToString();
                cmd.Parameters.Add("@DateFormat", SqlDbType.NVarChar).Value = dr["DateFormat"].ToString();
                cmd.Parameters.Add("@TimeFormat", SqlDbType.NVarChar).Value = dr["TimeFormat"].ToString();
                cmd.Parameters.Add("@DateTimeFormat", SqlDbType.NVarChar).Value = dr["DateTimeFormat"].ToString();
                cmd.Parameters.Add("@Mode1Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode1Use"].ToString()) ? 0 : ((bool)dr["Mode1Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode2Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode2Use"].ToString()) ? 0 : ((bool)dr["Mode2Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode3Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode3Use"].ToString()) ? 0 : ((bool)dr["Mode3Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode4Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode4Use"].ToString()) ? 0 : ((bool)dr["Mode4Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode5Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode5Use"].ToString()) ? 0 : ((bool)dr["Mode5Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode6Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode6Use"].ToString()) ? 0 : ((bool)dr["Mode6Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode7Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode7Use"].ToString()) ? 0 : ((bool)dr["Mode7Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode8Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode8Use"].ToString()) ? 0 : ((bool)dr["Mode8Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode9Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode9Use"].ToString()) ? 0 : ((bool)dr["Mode9Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode10Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode10Use"].ToString()) ? 0 : ((bool)dr["Mode10Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode11Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode11Use"].ToString()) ? 0 : ((bool)dr["Mode11Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode12Use", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["Mode12Use"].ToString()) ? 0 : ((bool)dr["Mode12Use"] ? 1 : 0);
                cmd.Parameters.Add("@Mode1Data", SqlDbType.NVarChar).Value = dr["Mode1Data"].ToString();
                cmd.Parameters.Add("@Mode2Data", SqlDbType.NVarChar).Value = dr["Mode2Data"].ToString();
                cmd.Parameters.Add("@Mode3Data", SqlDbType.NVarChar).Value = dr["Mode3Data"].ToString();
                cmd.Parameters.Add("@Mode4Data", SqlDbType.NVarChar).Value = dr["Mode4Data"].ToString();
                cmd.Parameters.Add("@Mode5Data", SqlDbType.NVarChar).Value = dr["Mode5Data"].ToString();
                cmd.Parameters.Add("@Mode6Data", SqlDbType.NVarChar).Value = dr["Mode6Data"].ToString();
                cmd.Parameters.Add("@Mode7Data", SqlDbType.NVarChar).Value = dr["Mode7Data"].ToString();
                cmd.Parameters.Add("@Mode8Data", SqlDbType.NVarChar).Value = dr["Mode8Data"].ToString();
                cmd.Parameters.Add("@Mode9Data", SqlDbType.NVarChar).Value = dr["Mode9Data"].ToString();
                cmd.Parameters.Add("@Mode10Data", SqlDbType.NVarChar).Value = dr["Mode10Data"].ToString();
                cmd.Parameters.Add("@Mode11Data", SqlDbType.NVarChar).Value = dr["Mode11Data"].ToString();
                cmd.Parameters.Add("@Mode12Data", SqlDbType.NVarChar).Value = dr["Mode12Data"].ToString();
                cmd.Parameters.Add("@delimiter", SqlDbType.NVarChar).Value = dr["delimiter"].ToString();
                cmd.Parameters.Add("@filecreategubun", SqlDbType.NVarChar).Value = dr["filecreategubun"].ToString();
                cmd.Parameters.Add("@filetype", SqlDbType.NVarChar).Value = dr["filetype"].ToString();
                cmd.Parameters.Add("@syncTime", SqlDbType.Int).Value = string.IsNullOrEmpty(dr["syncTime"].ToString()) ? 0 : Convert.ToInt32(dr["syncTime"].ToString());
                cmd.Parameters.Add("@InsertCode", SqlDbType.NVarChar).Value = dr["InsertCode"].ToString();
                cmd.Parameters.Add("@DeleteCode", SqlDbType.NVarChar).Value = dr["DeleteCode"].ToString();
                cmd.Parameters.Add("@ErpETCType", SqlDbType.Int).Value = string.IsNullOrEmpty(dr["ErpETCType"].ToString()) ? 0 : Convert.ToInt32(dr["ErpETCType"].ToString());
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result += ExecuteNonQuery(cmd);
            }
            return result;
        }

        
        public int SaveLinkColumn(DataTable dt, string link_gubun)
        {
            //tb_Linkcolumn에서 DB연동일때는 gubun = 0,1인거 지우고 다시 insert, 
            //txt연동일때는 gubun=2인거 지우고 다시 insert
            int result = 0;
            SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "SP_LINKCOLUMN_DELETE";//gubun체크해서 delete
            cmd.CommandText = "delete from tb_linkColumn where gubun " 
                + (link_gubun == "DB" ? "<>'" + (int)LINKCOLUMN_GUBUN.Work_txt + "'" : "='" + (int)LINKCOLUMN_GUBUN.Work_txt + "'");
            result = ExecuteNonQueryText(cmd);


            foreach (DataRow dr in dt.Rows)
            {
                cmd = new SqlCommand();
                cmd.CommandText = "SP_LINKCOLUMN_SAVE";//무조건 insert함

                cmd.Parameters.Add("@gubun", SqlDbType.NVarChar).Value = dr["gubun"].ToString();
                cmd.Parameters.Add("@ColumnName", SqlDbType.NVarChar).Value = dr["ColumnName"].ToString();
                cmd.Parameters.Add("@DataType", SqlDbType.NVarChar).Value = dr["DataType"].ToString();
                cmd.Parameters.Add("@Length", SqlDbType.Int).Value = string.IsNullOrEmpty(dr["Length"].ToString()) ?0:Convert.ToInt32(dr["Length"].ToString());
                cmd.Parameters.Add("@LinkData", SqlDbType.NVarChar).Value = dr["LinkData"].ToString();
                cmd.Parameters.Add("@FixData", SqlDbType.NVarChar).Value = dr["FixData"].ToString();
                cmd.Parameters.Add("@isKey", SqlDbType.Bit).Value = string.IsNullOrEmpty(dr["isKey"].ToString()) ? 0 : ((bool)dr["isKey"] ? 1 : 0);
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result += ExecuteNonQuery(cmd);
            }
            return result;
        }

        public bool CheckLinkErpUsed(string gubun)
        {
            DataTable dt = SelectLinkDB();
            if (dt.Rows.Count == 0)
                return false;
            if (gubun == "DB")
            {
                DataRow[] drWork = dt.Select("gubun='"+(int)LINKCOLUMN_GUBUN.WORK_db+"'");
                bool bWorkUsed = drWork.Length > 0 ? ((bool)drWork[0]["linkUse"] ?true:false ) : false;//0번째 근태, 1번째 식수
                DataRow[] drFood = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.FOOD_db + "'");
                bool bMealUsed = drFood.Length > 0 ? ((bool)drFood[0]["linkUse"] ?true: false) : false;//0번째 근태, 1번째 식수
                if (!bWorkUsed && !bMealUsed)
                    return false;
            }
            else
            {
                DataRow[] drWork = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.Work_txt + "'");
                bool bWorkUsed = drWork.Length > 0 ? ((bool)drWork[0]["linkUse"] ?true: false ) : false;//0번째 근태, 1번째 식수
                if (!bWorkUsed)
                    return false;
            }
            return true;
        }
        private DataTable GetDetailCodeValues(string mcode, string gcode1 = "", string gcode2 = "", string gcode3 = "")
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DETAIL_COMBO_SELECT";
            cmd.Parameters.Add("@mcode", SqlDbType.NVarChar).Value = mcode;
            cmd.Parameters.Add("@gcode1", SqlDbType.NVarChar).Value = gcode1;
            cmd.Parameters.Add("@gcode2", SqlDbType.NVarChar).Value = gcode2;
            cmd.Parameters.Add("@gcode3", SqlDbType.NVarChar).Value = gcode3;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
       
        #region ERP DB 연결
        public void CreateOracleTable(string ip, string port, string dbname, string id, string pw, string tableName, List<ERPColumn> aColumns)
        {
            if (aColumns.Count == 0)
                return;
            string ConnectionString = CommonUtill.GetERPConnectionStringfromFile(1,ip, port, dbname, id, pw);
            OracleConnection connOracle = new OracleConnection(ConnectionString);
            OracleCommand cmdOracle = new OracleCommand();
            string query = "create table "+tableName + "(";
            string columnNames = string.Empty;
            string columnValues = string.Empty;
            for (int i = 0; i < aColumns.Count; i++)
            {
                columnNames += (columnNames == "" ? " " : ",") + aColumns[i].Name + " " + aColumns[i].Type
                    + (aColumns[i].Type.ToLower().Contains("char") ? "(" + aColumns[i].Length.ToString() + ")" : "");
            }
            query += columnNames + ")";
            
            try
            {
                connOracle.Open();

                cmdOracle = new OracleCommand();
                cmdOracle.Connection = connOracle;
                cmdOracle.CommandType = CommandType.Text;
                cmdOracle.CommandText = query;
                cmdOracle.ExecuteNonQuery();
                CommonUtill.LogFile("UserSync", "CreateOracleTable 성공 : " + query);
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", "CreateOracleTable 오류 : " + query + " " +ex.Message);
                return ;
            }
            finally
            {
                if (cmdOracle != null)
                    cmdOracle.Dispose();

                if (connOracle != null)
                    connOracle.Close();
            }
        }

        
        public bool ERPDBConnectionTest(int dbGubun, string ConnectionString,string companyName="")
        {
            //dbgubun=0:mssql 1:oracle
            bool ret = false;
            if (companyName == "대동공업")
            {
                iDB2Connection connOra = null;
                iDB2Command cmdOra = null;
                iDB2DataAdapter adOra = null;


                string query = "";
                try
                {
                    connOra = new iDB2Connection();
                    connOra.ConnectionString = ConnectionString;
                    try
                    {
                        connOra.Open();
                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("LinkDB", "DB2 Open오류: " + ConnectionString + " " + ex.Message);
                    }
                    ret = true;
                }
                catch (Exception ex)
                {
                    CommonUtill.LogFile("LinkDB", "오류2 : " + query + " / " + ex.Message + "/" + ConnectionString);
                }
                finally
                {
                    //CommonUtill.LogFile("SaveERP", "외부DB 사용자 동기화 " + dtLinkDBUser.Rows.Count.ToString() + " 건");
                    if (cmdOra != null)
                        cmdOra.Dispose();

                    if (adOra != null)
                        adOra.Dispose();

                    if (connOra != null)
                        connOra.Close();
                }
                return ret;
            }
            if (dbGubun==0)
            {
                SqlConnection connection = null;
                SqlCommand cmd = null;

                try
                {
                    connection = new SqlConnection(ConnectionString);
                    cmd = new SqlCommand();
                    cmd.Connection = connection;
                    connection.Open();
                    ret = true;
                }
                catch (Exception ex)
                {
                    CommonUtill.LogFile("UserSync", "ERPDBConnectionTest 실패 : "+ConnectionString +" / " + ex.Message );
                    ret = false;
                }
                finally
                {
                    if (cmd != null)
                        cmd.Dispose();
                    if (connection != null)
                        connection.Close();
                }
            }
            else
            {
                OracleConnection connection = null;
                OracleCommand cmd = null;

                try
                {
                    connection = new OracleConnection(ConnectionString);
                    cmd = new OracleCommand();

                    cmd.Connection = connection;
                    connection.Open();
                    ret = true;
                }
                catch (Exception ex)
                {
                    CommonUtill.LogFile("UserSync", "ERPDBConnectionTest(Oracle) 실패 : " + ConnectionString + " / " + ex.Message);
                    ret = false;
                }
                finally
                {
                    if (cmd != null)
                        cmd.Dispose();
                    if(connection!=null)
                        connection.Close();
                }
            }

            return ret;
        }
        public DataTable GetErpDBUser(ERPDBInfo erpDBInfo,List<ERPColumn> aColumns,ERPUserColumnCheck erpUserColumnCheck )
        {
            int dbgubun = erpDBInfo.DBGubun; //0:mssql 1:oracle

            SqlConnection conn = null;
            SqlCommand cmd = null;
            SqlDataAdapter ad = null;
            OracleConnection connOra = null;
            OracleCommand cmdOra = null;
            OracleDataAdapter adOra = null;
            
            DataTable dtLinkDBUser = new DataTable();

            //select
            string query = "select * ";
            string columnNames = string.Empty;
            string columnValues = string.Empty;
            string orderquery = "";
            string wherequery1 = "";
            for (int i = 0; i < aColumns.Count; i++)
            {
                //if (columnNames == string.Empty)
                //    columnNames = aColumns[i].Name;
                //else
                //    columnNames += ", " + aColumns[i].Name;
                if(aColumns[i].Key)
                    orderquery += (orderquery == "" ? "" : ",") + aColumns[i].Name;
                if(aColumns[i].Data == "조건")
                    wherequery1 += (wherequery1 == "" ? "" : " and ") + aColumns[i].Name+"='"+aColumns[i].FixedData+"'";                               
            }
            //query += columnNames;
            
            query += " from " + erpDBInfo.TableName;

            string queryWhere = "";
            #region where절
            if (erpUserColumnCheck.bSyncCheck) //변경체크값이 있으면 데이터가 있는것만 가져온다
            {
                queryWhere += erpUserColumnCheck.chkcolumnName + " is not null ";
                if(dbgubun==0)
                    queryWhere += "and " + erpUserColumnCheck.chkcolumnName + " <> ''";
            }
            if (erpUserColumnCheck.loadID) //ID가 있는것만
            {
                queryWhere += (queryWhere == "" ? "" : " and ") + erpUserColumnCheck.idcolumnName + " is not null ";
                if (dbgubun == 0)
                    queryWhere += " and " + erpUserColumnCheck.idcolumnName + " <> ''";
            }
            if (erpUserColumnCheck.bSabun) //사번이 있는것만
            {
                queryWhere += (queryWhere == "" ? "" : " and ") + erpUserColumnCheck.sabuncolumnName + " is not null ";
                if(dbgubun==0)
                    queryWhere += "and " + erpUserColumnCheck.sabuncolumnName + " <> ''";
            }
            if (erpUserColumnCheck.bResult) //결과값을 저장하면 결과값이 없는것과 실패인 것만 가져온다
            {
                queryWhere += (queryWhere == "" ? "" : " and (") + erpUserColumnCheck.resultcolumnName + " is  null or ("
                    + erpUserColumnCheck.resultcolumnName + " is not null and (" + erpUserColumnCheck.resultcolumnName + "<>'"+erpUserColumnCheck.resultData+"'";
                if (dbgubun == 0)
                    queryWhere += " or " + erpUserColumnCheck.resultcolumnName + " = ''";
                queryWhere += ")))";
            }
            if (queryWhere != "")
                wherequery1 += (wherequery1==""?"":" and ")+queryWhere;
            if(wherequery1!="")
                query += " where " + wherequery1;
            if (erpUserColumnCheck.Customizing == "유비벨록스")
            {
                query += " where TO_CHAR(EXPIRATION_TOKEN_DT,'YYYY-MM-DD')>=TO_CHAR(sysdate,'YYYY-MM-DD')";
            }
            if (erpUserColumnCheck.Customizing == "경북대병원")
            {
                //where 추가  031:본원
                query += " and INSTCD='031' ";
            }
            #endregion
            if (orderquery != "")
                query += " order by " + orderquery;
            //erp db에서 가져오기
//#if !debug
            if (erpUserColumnCheck.Customizing == "부산백병원")
                query = "p_InoutQuery '3','','','','','',0";
//#endif

            if (erpUserColumnCheck.Customizing == "경북대병원")
            {
                query = "select *  ";
                query += " from " + erpDBInfo.TableName;
                query +=" where IUDFLAG is not null  and USERID is not null  "
                    +" and (SYNCFLAG is  null or (SYNCFLAG is not null and (SYNCFLAG<>'Y'))) "
                    +"and INSTCD='031'  order by USERID,GUBUN,SEQNO,INSTCD";
            }
			CommonUtill.LogFile("UserSync",  query);

            string connstr = CommonUtill.GetConnectionStringbyERPDBInfo(erpDBInfo); 
            try
            {
                if (dbgubun == 0)
                {
                    conn = new SqlConnection();
                    conn.ConnectionString = connstr;
                    conn.Open();

                    cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;

                    
                    ad = new SqlDataAdapter();
                    cmd.CommandText = query;
                    ad.SelectCommand = cmd;

                    try
                    {
                        ad.Fill(dtLinkDBUser);
                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("UserSync", "GetErpDBUser 오류 : " + query + " " + ex.Message);
                        return dtLinkDBUser;
                    }                    
                }
                else
                {
                    connOra = new OracleConnection();
                    connOra.ConnectionString = connstr;
                    try
                    {
                        connOra.Open();
                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("UserSync", "GetErpDBUser 오류 Open: " + connstr +  " " + ex.Message);
                        return dtLinkDBUser;
                    }

                    cmdOra = new OracleCommand();
                    cmdOra.Connection = connOra;
                    cmdOra.CommandType = CommandType.Text;


                    adOra = new OracleDataAdapter();
                    cmdOra.CommandText = query;
                    adOra.SelectCommand = cmdOra;

                    try
                    {
                        adOra.Fill(dtLinkDBUser);
                    }
                    catch (Exception ex)
                    {
                        CommonUtill.LogFile("UserSync", "GetErpDBUser 오류 : " + connstr + " / " + query + " " + ex.Message);
                        return dtLinkDBUser;
                    }
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", "GetErpDBUser 오류 : " +connstr +" / "+ query +" / " + ex.Message);
                return dtLinkDBUser;
            }
            finally
            {
                CommonUtill.LogFile("UserSync", "외부DB 사용자 동기화 " + dtLinkDBUser.Rows.Count.ToString() + " 건");
                if (erpUserColumnCheck.Customizing == "경북대병원")
                {
                    foreach (DataRow row in dtLinkDBUser.Rows)
                    {
                        try
                        {
                            //InsertUserTempSunHospital(row["gubun"].ToString() + row["userID"].ToString()
                            //    , row["userNm"].ToString()
                            //    , row["Gubun"].ToString()
                            //    , row["InstCD"].ToString()
                            //    , row["DEPTNM"].ToString()
                            //    , ""
                            //    , row["AuthCD"].ToString()
                            //    , row["startDD"] == DBNull.Value ? "20000101" : row["startDD"].ToString()
                            //    , row["endDD"]
                            //    , row["cardID1"].ToString()
                            //    , row["cardID2"] == DBNull.Value ? "" : row["cardID2"].ToString()
                            //    , DateTime.Now
                            //    );
                        }
                        catch(Exception ex) 
                        {
                            CommonUtill.LogFile("UserSync", "usertemp insert 오류 "+ex.Message);
                        }
                    }
                }
                if (cmd != null)
                    cmd.Dispose();

                if (ad != null)
                    ad.Dispose();

                if (conn != null)
                    conn.Close();

                if (cmdOra != null)
                    cmdOra.Dispose();

                if (adOra != null)
                    adOra.Dispose();

                if (connOra != null)
                    connOra.Close();
            }
            return dtLinkDBUser;
        }

        public void ResultErpDBUser(ERPDBInfo erpDBInfo, string userID, string userNumber, long sunbun, ERPUserColumnCheck erpUsercolumnChk
            , string SendResult,string keyWhereQuery)
        {
            //dbgubun 0:mssql 1:oracle
            //결과값을 외부DB에 저장, 성공 시 S, 실패시 F
            if (!erpUsercolumnChk.bResult)
            {
                return;
            }
            int dbgubun = erpDBInfo.DBGubun; //0:mssql 1:oracle
            string erpUserTableName = erpDBInfo.TableName;
            SqlConnection conn = null;
            SqlCommand cmd = null;
            string query = "";
            query = " update " + erpUserTableName + " set " + erpUsercolumnChk.resultcolumnName + " = '" + SendResult + "'";
            if (erpUsercolumnChk.bDateTime)
            {
                query += "," + erpUsercolumnChk.datetimecolumnName + " = ";
                if (dbgubun == 0)
                    query += "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                else
                    query += (dbgubun==0?"":(erpUsercolumnChk.datetimecolumnType.ToUpper()=="TIMESTAMP"?"TO_TIMESTAMP(":"TO_DATE("))
                        +"'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'"+(dbgubun==0?"":", 'YYYY-MM-DD HH24:MI:SS')");
            }
            string Where = keyWhereQuery;
            if (Where == "")
            {
                if (erpUsercolumnChk.loadID) //ID를 동기화하면
                {
                    Where = erpUsercolumnChk.idcolumnName + " = '" + userID + "'";
                }
                else
                {
                    if (erpUsercolumnChk.bSabun) //사번이 있는것만
                    {
                        Where = erpUsercolumnChk.sabuncolumnName + " = '" + userNumber + "'";
                    }
                }
                if (erpUsercolumnChk.bIndex)
                    Where += " and " + erpUsercolumnChk.Indexcolumn + "=" + sunbun.ToString();
            }
            try
            {                
                if (Where != "")
                {
                    query += " where " + Where;
                    if (erpUsercolumnChk.Customizing == "부산백병원")
                    {
                        int idx = Where.IndexOf("=") + 1;
                        int seqno = Convert.ToInt32(Where.Substring(idx, Where.Length - idx));
                        query = "p_InoutAdd 'C'," + seqno.ToString() + ",'','','','','','','','" + SendResult + "'";
                    }
                    if (dbgubun == 0)
                    {
                        conn = new SqlConnection();
                        conn.ConnectionString = CommonUtill.GetConnectionStringbyERPDBInfo(erpDBInfo);
                        conn.Open();

                        cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;

                        cmd.CommandText = query;
                        try
                        {
                            if (cmd.ExecuteNonQuery() > 0)
                                CommonUtill.LogFile("UserSync", "외부DB 사용자 Result 성공 : " + query);
                            else
                                CommonUtill.LogFile("UserSync", "외부DB 사용자 Result : 데이터 없음 " + query);
                        }
                        catch (Exception ex)
                        {
                            CommonUtill.LogFile("UserSync", "외부DB 사용자 Result 실패 : " + query);
                        }
                    }
                    else
                    {
                        OracleConnection connOracle = new OracleConnection(CommonUtill.GetConnectionStringbyERPDBInfo(erpDBInfo));
                        try
                        {
                            connOracle.Open();
                        }
                        catch (Exception ex)
                        {
                            CommonUtill.LogFile("UserSync", "오라클 연결 실패");
                            return;
                        }
                        using(OracleTransaction transaction = connOracle.BeginTransaction())
                        {
                            using (OracleCommand cmdOracle = new OracleCommand(query,connOracle))
                            {
                                cmdOracle.CommandTimeout = 30;
                                try
                                {
                                    if(cmdOracle.ExecuteNonQuery()>0)
                                        CommonUtill.LogFile("UserSync", "외부DB 사용자 Result 성공 : " + query);
                                    else
                                        CommonUtill.LogFile("UserSync", "외부DB 사용자 Result : 데이터 없음 " + query);

                                    transaction.Commit();
                                }
                                catch(Exception ex)
                                {
                                    CommonUtill.LogFile("UserSync", "ResultErpDBUser 오류 - Rollback : " + query + " " + ex.Message);
                                    transaction.Rollback();
                                }
                            }
                        }
                        connOracle.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", "ResultErpDBUser 오류 : " + query + " " +ex.Message);
                return ;
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();
                
                if (conn != null)
                    conn.Close();                
            }
        }
        public DataTable GetUserDevice(string userID, string usergroup)
        {
            //사용자 엑셀 불러오기에서 사용
            int result = userbiz.DeleteUserGroupbyUserID(userID);
            DataTable dt = new DataTable();

            List<int> lstUserGroup = new List<int>();
            dt = userbiz.SelectUserGroupLinkbyUserGroupName(usergroup);
            if (dt.Rows.Count == 0)
                CommonUtill.LogFile("UserExcelSave", userID + " / 사용자그룹 실패 : " + usergroup + " 이 없음");

            foreach (DataRow rowgroup in dt.Rows)
            {
                lstUserGroup.Add((int)rowgroup["userGroupID"]);
            }
            dt.Dispose();

            foreach (int group in lstUserGroup)
            {
                //사용자그룹 저장
                userbiz.InsertUserGroupInUser(group, userID, "");
            }

            #region//사용자그룹과 연결되어 있는 장치그룹을 가져옴
            List<int> lstDeviceGroup = new List<int>();

            foreach (int userGroupID in lstUserGroup)
            {
                DataTable dtTemp = userbiz.SelectUserGroupDeviceGroupLinkbyUserGroupID(userGroupID);
                foreach (DataRow row in dtTemp.Rows)
                {
                    int deviceGroupID = Convert.ToInt32(row["deviceGroupID"].ToString());
                    //사용자그룹이 두개 이상인 경우 장치그룹은 중복될수도 있다.
                    if (!lstDeviceGroup.Contains(deviceGroupID))
                        lstDeviceGroup.Add(deviceGroupID);
                }
            }
            #endregion

            #region//장치그룹과 연결된 장치를 등록장치목록에서 체크한다.
            string groupidlist = "";
            foreach (int groupid in lstDeviceGroup)
            {
                if (groupidlist != "")
                    groupidlist += ",";
                groupidlist += groupid.ToString();
            }
            if (groupidlist == "")
                CommonUtill.LogFile("UserSync", userID + " / 사용자그룹 " + usergroup + " 에 연결된 장치그룹이 없음");
            else
                CommonUtill.LogFile("UserSync", userID + " / 사용자그룹 " + usergroup + " / " + groupidlist);

            dt = memberbiz.SelectMemberDeviceLink(groupidlist, "", 0); //장치그룹에 연결된 장치에 체크함
            #endregion

            return dt;

        }

        public DataTable GetUserDevice(string userID, string usergroup, string strSyncCheck, ERPUserColumnCheck erpUsercolumnChk,bool AllDevice=false)
        {
            //외부사용자연동에서 사용
            if (erpUsercolumnChk.Customizing != "원광대학교")
            {
                //연결된 사용자그룹을 삭제하고 시작한다

                userbiz.DeleteUserGroupbyUserID(userID);
            }
            DataTable dt = new DataTable();
            
            if (erpUsercolumnChk.loadUserGroup)
            {
                #region 그룹이 있을때
                List<int> lstUserGroup = new List<int>();
                dt = userbiz.SelectUserGroupLinkbyUserGroupName(usergroup);
                if (dt.Rows.Count == 0)
                {
                    CommonUtill.LogFile("UserSync", userID + " / 사용자그룹 실패 : " + usergroup + " 이 없음");
                    //if (erpUsercolumnChk.Customizing == "바디채널"
                    //    || erpUsercolumnChk.Customizing == "한마음창원병원") //사용자그룹 생성
                    if(erpUsercolumnChk.CreateUserGroup)
                    {
                        userbiz.InsertUserGroup(usergroup, 1, 1, "");
                        dt = userbiz.SelectUserGroupLinkbyUserGroupName(usergroup);
                    }
                }

                foreach (DataRow rowgroup in dt.Rows)
                {
                    lstUserGroup.Add((int)rowgroup["userGroupID"]);
                }
                dt.Dispose();

                if (erpUsercolumnChk.Customizing != "원광대학교")
                {
                    if (erpUsercolumnChk.Customizing == "경북대병원" || erpUsercolumnChk.Customizing == "한동대(산학협력단)"
                        || erpUsercolumnChk.Customizing == "바디채널")// 원광대학교는 usergroup insert 하면 안됨. sp에서 다 했음. ||  erpUsercolumnChk.Customizing =="원광대학교")
                    {
                        if (strSyncCheck == "U" || strSyncCheck == "I")
                        {
                            foreach (int group in lstUserGroup)
                            {
                                //사용자그룹 저장
                                userbiz.InsertUserGroupInUser(group, userID, "");
                            }
                        }

                    }
                    else
                    {
                        if (!erpUsercolumnChk.bSyncCheck || strSyncCheck == erpUsercolumnChk.InsertCode)
                        {
                            foreach (int group in lstUserGroup)
                            {
                                //사용자그룹 저장
                                userbiz.InsertUserGroupInUser(group, userID, "");
                            }
                        }
                    }
                }
                if (erpUsercolumnChk.Customizing == "바디채널")
                {
                    //180212 사용자그룹에 연결된 장치그룹을 가져옴(아래 기능 사용)

                    #region 180212 사용안함
                    //지점마다 서버가 따로 있음. 지점명과 tb_userTemp.branch와 같으면 그 지점의 장치에 등록해준다.
                    //string branch = "";
                    //DataTable dtSet = programbiz.SelectClientSetting(0);
                    //if (dtSet.Rows.Count > 0)
                    //    branch = (dtSet.Rows[0]["branch"] == DBNull.Value ? "" : dtSet.Rows[0]["branch"].ToString());
                    //if (branch != "" && branch == usergroup)
                    //{
                    //    //모든 장치에 사용자 전송
                    //    dt = devicebiz.SelectDeviceList();
                    //}
                    //else
                    //{
                    //    //사용자그룹을 사용하지 않으면 모두 false로 가져옴
                    //    dt = memberbiz.SelectMemberDeviceLink("", "", 0); //장치그룹에 연결된 장치에 체크함
                    //}
                    //return dt;
                    #endregion
                }
                #region//사용자그룹과 연결되어 있는 장치그룹을 가져옴
                List<int> lstDeviceGroup = new List<int>();

                foreach (int userGroupID in lstUserGroup)
                {
                    DataTable dtTemp = userbiz.SelectUserGroupDeviceGroupLinkbyUserGroupID(userGroupID);
                    foreach (DataRow row in dtTemp.Rows)
                    {
                        int deviceGroupID = Convert.ToInt32(row["deviceGroupID"].ToString());
                        //사용자그룹이 두개 이상인 경우 장치그룹은 중복될수도 있다.
                        if (!lstDeviceGroup.Contains(deviceGroupID))
                            lstDeviceGroup.Add(deviceGroupID);
                    }
                }
                #endregion

                #region//장치그룹과 연결된 장치를 등록장치목록에서 체크한다.
                string groupidlist = "";
                foreach (int groupid in lstDeviceGroup)
                {
                    if (groupidlist != "")
                        groupidlist += ",";
                    groupidlist += groupid.ToString();
                }
                if (groupidlist == "")
                    CommonUtill.LogFile("UserSync", userID + " / 사용자그룹 " + usergroup + " 에 연결된 장치그룹이 없음");
                if (AllDevice)
                {
                    //모든 장치에 사용자 전송
                    dt = memberbiz.SelectMemberDeviceLink("", "", 2); //전체장치에 체크해서 옴
                }
                else
                {
                    dt = memberbiz.SelectMemberDeviceLink(groupidlist, "", 0); //장치그룹에 연결된 장치에 체크함
                }
                #endregion
                #endregion
            }
            else
            {
                if (erpUsercolumnChk.Customizing == "유비벨록스")
                {
                    //모든 장치에 사용자 전송
                    dt = devicebiz.SelectDeviceList();
                }
                else
                {
                    if (AllDevice)
                    {
                        //모든 장치에 사용자 전송
                        dt = memberbiz.SelectMemberDeviceLink("", "", 2); //전체장치에 체크해서 옴
                    }
                    else
                    {
                        //사용자그룹을 사용하지 않으면 모두 false로 가져옴
                        dt = memberbiz.SelectMemberDeviceLink("", "", 0); //장치그룹에 연결된 장치에 체크함
                    }
                }
            }
            return dt;

        }
        public ERPDBInfo GetErpDBInfo(DataRow dataRow,string configkey="")
        {
            int dbgubun = dataRow["DBGubun"] != DBNull.Value ? Convert.ToInt32(dataRow["DBGubun"].ToString()) : 0; //0:mssql 1:oracle
            string database = dataRow["DBName"].ToString();
            string tableName = dataRow["TableName"].ToString();
            string ip = dataRow["IP"].ToString();
            string port = dataRow["Port"].ToString();
            string id = dataRow["ID"].ToString();
            string pw = dataRow["PW"].ToString();
            
            ERPDBInfo erpDBInfo = new ERPDBInfo();
            erpDBInfo.DBGubun = dbgubun;
            erpDBInfo.IP = ip;
            erpDBInfo.Port = port;
            erpDBInfo.ID = id;
            erpDBInfo.PW = pw;
            erpDBInfo.DBName = database;
            erpDBInfo.TableName = tableName;
            if (configkey!="")
            {
                erpDBInfo.ConfigKey = configkey;
            }
            return erpDBInfo;
        }

        public ERPData MakeErpData(List<ERPColumn> aColumns, DataRow row, ERPUserColumnCheck erpUsercolumnChk,string Customizing)
        {
            ERPData erpdata = new ERPData();
            erpdata.digetUser = new DIGET_USERINFO_EX();
            erpdata.keyWhereQuery = "";
            erpdata.SyncCheckData = "";
            erpdata.UserGroup = "";
            try
            {
                #region foreach ERPColumn : Value 만들기

                foreach (ERPColumn col in aColumns)
                {
                    // USER_COLUMNS = new string[] { "입력안함", "ID", "이름", "사번", "카드1", "카드2", 
                    // "출입시작일", "출입종료일", "사용자그룹" ,"변경체크값" };

                    switch (col.Data)
                    {
                        case "ID":
                            {
                                #region ID
                                try
                                {
                                    erpdata.digetUser.userID = row[col.Name].ToString().Trim().PadLeft(Define.USERID_SIZE, '0');
                                    long nID = Convert.ToInt64(erpdata.digetUser.userID);
                                    if (nID == 0)
                                    {
                                        CommonUtill.LogFile("UserSync", "실패 : 아이디 0");
                                        continue;
                                    }
                                }
                                catch
                                {
                                    CommonUtill.LogFile("UserSync", "실패 : 아이디 오류 " + erpdata.digetUser.userID);
                                    continue;
                                }
                                if (col.Key)
                                    erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "='" + row[col.Name].ToString() + "'";
                                break;
                                #endregion
                            }
                        case "이름":
                            {
                                erpdata.digetUser.userName = row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString();
                                break;
                            }
                        case "사번":
                            {
                                #region 사번
                                erpdata.digetUser.userNumber += (row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString());
                                //if (col.Key) //key에 체크 안해도 사번은 중복되지 않도록 같으면 update한다
                                if (!erpUsercolumnChk.loadID)
                                {
                                    if (erpdata.digetUser.userNumber == "")
                                    {
                                        CommonUtill.LogFile("UserSync", "실패 : 사번 오류 " + erpdata.digetUser.userNumber);
                                        continue;
                                    }
                                }
                                if (col.Key)
                                    erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "='" + row[col.Name].ToString() + "'";
                                
                                break;
                                #endregion
                            }
                        case "카드1":
                            {
                                if (row[col.Name] != DBNull.Value)
                                {
                                    if (erpUsercolumnChk.Customizing != "부산백병원")
                                    {
                                        erpdata.digetUser.userCardNo1 = Utill.ConvertCardtoByte(row[col.Name].ToString().Trim(), Customizing, true);
                                    }
                                    else
                                    {
                                        string usergb = erpdata.digetUser.userNumber.Substring(erpdata.digetUser.userNumber.Length - 1, 1); //1직원 2환자 3방문객
                                        //방문자 또는 직원
                                        //if(usergb=="1") //직원은 uid
                                        //    erpdata.digetUser.userCardNo1 = Utill.ConvertCardtoByte(row[col.Name].ToString(), "" );
                                        if (usergb == "3") //방문객은 cardno에 바코드값이 들어있음(환자번호+3+일련번호5자리)
                                        {
                                            string barcodeno = row[col.Name].ToString();
                                            barcodeno = Utill.ConvertStrToHexString(barcodeno);
                                            erpdata.digetUser.userCardNo1 = Utill.ConvertCardtoByte(barcodeno, erpUsercolumnChk.Customizing, true);
                                        }

                                    }
                                }
                                break;
                            }
                        case "카드2":
                            {
                                if (row[col.Name] != DBNull.Value)
                                    erpdata.digetUser.userCardNo2 = Utill.ConvertCardtoByte(row[col.Name].ToString(), Customizing, true);
                                break;
                            }
                        case "출입시작일":
                            {
                                if (row[col.Name] != DBNull.Value)
                                {
                                    string startdate = row[col.Name].ToString();
                                    if ( !startdate.Contains("-") && startdate.Length==8)
                                        startdate = startdate.Substring(0, 4) + "-" + startdate.Substring(4, 2) + "-" + startdate.Substring(6, 2) + " 00:00:00";
                                    else if( startdate.Contains("-") && startdate.Length==10)
                                        startdate += " 00:00:00";
                                    erpdata.digetUser.validTimeStart = Convert.ToDateTime(startdate);
                                    erpdata.digetUser.setTimeSchedule = ESetTimetable.Time;
                                }
                                break;
                            }
                        case "출입종료일":
                            {
                                DateTime maxdate_shf = Convert.ToDateTime("2040-12-31 23:59:59");
                                erpdata.digetUser.setTimeSchedule = ESetTimetable.Time;
                                try
                                {
                                    if (row[col.Name] == DBNull.Value || row[col.Name].ToString() == "")
                                    {
                                        erpdata.digetUser.validTimeEnd = maxdate_shf;//SHF MAX값
                                    }
                                    else
                                    {
                                        string enddate = row[col.Name].ToString();
                                        if (enddate.Length == 8)
                                            enddate = enddate.Substring(0, 4) + "-" + enddate.Substring(4, 2) + "-" + enddate.Substring(6, 2) + " 23:59:59";
                                        erpdata.digetUser.validTimeEnd = Convert.ToDateTime(enddate);
                                        if (erpdata.digetUser.validTimeEnd > maxdate_shf)
                                            erpdata.digetUser.validTimeEnd = maxdate_shf;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    erpdata.digetUser.validTimeEnd = maxdate_shf;//SHF MAX값
                                    CommonUtill.LogFile("UserSync", "MakeErpData 실패 : 출입종료일 : " + row[col.Name].ToString()+"/" + ex.Message);

                                }
                                break;
                            }
                        case "사용자그룹":
                            {
                                erpdata.UserGroup = row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString();//남자,여자 와 같이 ,로 구분

                                break;
                            }
                        case "부서명":
                            {
                                string departmentName = (row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString());
                                if (departmentName != "")
                                {
                                    DataTable dtTemp = departpositionbiz.SelectDepartmentByName(departmentName);
                                    if (dtTemp != null && dtTemp.Rows.Count > 0)
                                        erpdata.digetUser.departmentID = Convert.ToInt32(dtTemp.Rows[0]["departmentID"].ToString());
                                }
                                
                                break;
                            }
                        case "직급명":
                            {
                                string positionName = (row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString());
                                if (positionName != "")
                                {
                                    DataTable dtTemp = departpositionbiz.SelectPositionByName(positionName);
                                    if (dtTemp != null && dtTemp.Rows.Count > 0)
                                        erpdata.digetUser.positionID = Convert.ToInt32(dtTemp.Rows[0]["positionID"].ToString());
                                }

                                break;
                            }
                        case "순번":
                            {
                                if (col.Key)
                                    erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "=" + row[col.Name].ToString() + "";

                                break;
                            }
                        case "입력안함":
                            {
                                string schar = (col.Type.ToLower()!="int"?"'":"");
                                if (col.Key)
                                    erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "="+ schar+ row[col.Name].ToString() + schar+"";

                                break;
                            }
                        case "변경체크값":
                            {
                                erpdata.SyncCheckData = (row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString());
                                break;
                            }
                        case "메모":
                            {
                                erpdata.digetUser.memo = (row[col.Name] == DBNull.Value ? "" : row[col.Name].ToString());
                                if (col.Key)
                                    erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "='" + row[col.Name].ToString() + "'";

                                break;
                            }
                        default:
                            if (col.Key)
                                erpdata.keyWhereQuery += (erpdata.keyWhereQuery == "" ? "" : " and ") + col.Name + "='" + row[col.Name].ToString() + "'";
                            break;
                    }

                }//foreach (ERPColumn col in aColumns)
                #endregion
                if (erpUsercolumnChk.Customizing == "경북대병원")
                {
                    //userNumber에는 영문자가 들어있어서 userID를 같이 만들순 없다
                    #region//userNumber = 동기화테이블.Gubun + 동기화테이블.userID
                    //자리수는 맞추지 않음
                    erpdata.digetUser.userNumber = row["gubun"].ToString() + row["userid"].ToString().Trim();
                    try
                    {
                        erpdata.digetUser.SaveAccess = (row["LOGFLAG"] == DBNull.Value ? "Y" : row["LOGFLAG"].ToString());//Y 로그남김 N 삭제
                    }
                    catch
                    {

                    }
                    erpdata.UserGroup = row["AUTHCD"] == DBNull.Value ? "" : row["AUTHCD"].ToString();
                    #endregion
                }
                else if (erpUsercolumnChk.Customizing == "부산백병원")
                {
                    #region//부산백병원 사번 = inout_no(7자리) + 환자구분(1자리)
                    string usergb = erpdata.digetUser.userNumber.Substring(erpdata.digetUser.userNumber.Length - 1, 1); //1직원 2환자 3방문객 4용역
                    //ID와 사번을 똑같이 만들어준다.
                    erpdata.digetUser.userID = erpdata.digetUser.userNumber;
                    if ( usergb == "2")// 환자 : 카드번호를 만들어줘야함
                    {
                        string barcodeno = erpdata.digetUser.userNumber.Substring(0, erpdata.digetUser.userNumber.Length - 1);
                        barcodeno = Utill.ConvertStrToHexString(barcodeno);
                        erpdata.digetUser.userCardNo1 = Utill.ConvertCardtoByte(barcodeno, erpUsercolumnChk.Customizing,true);
                    }
                    string departmentName = "";
                    if (usergb == "1")
                        departmentName = "직원";
                    else if (usergb == "2")
                        departmentName = "환자";
                    else if (usergb == "3")
                        departmentName = "보호자";
                    else if (usergb == "4")
                        departmentName = "용역";
                    if (departmentName != "")
                    {
                        //부서코드가 등록되어 있어야한다
                        DataTable dtTemp = departpositionbiz.SelectDepartmentByName(departmentName);
                        if (dtTemp != null && dtTemp.Rows.Count > 0)
                            erpdata.digetUser.departmentID = Convert.ToInt32(dtTemp.Rows[0]["departmentID"].ToString());
                    }
                    #endregion
                }
                else if (erpUsercolumnChk.Customizing == "유비벨록스")
                {
                    erpdata.digetUser.validTimeStart = DateTime.Now;
                }
                int cardcount = 0;//패킷에 UserCardCount 0이면 IF2000에서 사용자 저장 안됨
                if(erpdata.digetUser.userCardNo1.Length>0 &&  !Utill.IsEmptyArray(erpdata.digetUser.userCardNo1))
                    cardcount += 1;
                if(erpdata.digetUser.userCardNo2.Length>0 &&  !Utill.IsEmptyArray(erpdata.digetUser.userCardNo2))
                    cardcount += 1;
                erpdata.digetUser.userCardCount = cardcount;
                CommonUtill.LogFile("UserSync", erpdata.digetUser.userID + "/" + erpdata.digetUser.userNumber
                    + "/" + erpdata.digetUser.userName
                    + "/" + Utill.ConvertCardtoString(erpdata.digetUser.userCardNo1,Customizing)
                    + "/출입종료일" + erpdata.digetUser.validTimeEnd.ToString("yyyy-MM-dd")
                    + "/" + erpdata.UserGroup);

            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("UserSync", "MakeErpData 실패 : " + ex.Message);
                
            }
            return erpdata;
        }
        //에코프로GEM 
        public bool RemoteSave_ECOPROGEM(DIGET_ACCESS clsAccess)
        {

            //인증기록 DB저장시 RemoteSave 와 LinkFileSave 호출하면 알아서 저장함
            //DIGET_ACCESS_EX 는 DIGET_ACCESS 에서 userNumber, DeviceName 추가로 사용
            
            bool bReturn = false;
            string userNumber = "";
            SqlConnection conn = null;
            SqlCommand cmd = null;
            SqlDataAdapter ad = null;
            string gubun = ((int)LINKCOLUMN_GUBUN.WORK_db).ToString();
            try
            {
                if (clsAccess.result != 0)
                {
                    return true;
                }
                if ((clsAccess.userID == "") || clsAccess.authMode < 0)
                {
                    return true;
                }
                if(!(clsAccess.authMode == EAuthMode.ON || clsAccess.authMode == EAuthMode.OFF))
                    return true;
                EAuthMode mode = clsAccess.authMode;//인증모드
                DataTable dt = SelectLinkDB();
                if (dt.Rows.Count == 0)
                    return true;
                DataRow[] drWork = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.WORK_db + "'");
                bool bWorkUsed = drWork.Length > 0 ? ((bool)drWork[0]["linkUse"] ? true : false) : false;//0번째 근태, 1번째 식수
                if (!bWorkUsed)
                    return true;
                string Customizing = drWork[0]["Customizing"] != DBNull.Value ? drWork[0]["Customizing"].ToString() : "";//이퍼블릭
                ERPAuthMode authMode = new ERPAuthMode();//인증모드 저장할지 안할지 세팅정보
                
                ERPDBInfo erpWorkDBInfo = GetErpDBInfo(drWork[0]);
                string query = "";
                userNumber = userbiz.GetUserNumberbyUserID_ECOPROGEM(clsAccess.userID);
                if(userNumber=="")
                    return true;
                
                #region erp db 저장
                conn = new SqlConnection();
                conn.ConnectionString = CommonUtill.GetConnectionStringbyERPDBInfo(erpWorkDBInfo);
                conn.Open();

                cmd = new SqlCommand();
                cmd.Connection = conn;
                //H_ATTEND_IF_KO903
                string where = "emp_no='" + userNumber + "' and convert(varchar(10),attend_dt,121)='" + clsAccess.accessDate.ToString("yyyy-MM-dd") + "'"
                    + " and ";
                string hour = clsAccess.accessDate.ToString("HHmm");
                if (clsAccess.authMode == EAuthMode.ON) //출근
                    where += "strt_hh = " + Convert.ToInt32(hour.Substring(0, 2)) + " and strt_mm = " + Convert.ToInt32(hour.Substring(2, 2));
                else if (clsAccess.authMode == EAuthMode.OFF) //퇴근
                    where += "end_hh = " + Convert.ToInt32(hour.Substring(0, 2)) + " and end_mm = " + Convert.ToInt32(hour.Substring(2, 2));

                query = "select * from " + drWork[0]["TableName"].ToString();
                if (where != string.Empty)
                {
                    query += " WHERE " + where;

                    cmd.CommandType = CommandType.Text;

                    ad = new SqlDataAdapter();
                    cmd.CommandText = query;//중복체크 쿼리
                    ad.SelectCommand = cmd;

                    DataSet dataSet = new DataSet();

                    ad.Fill(dataSet, "gt_raw_temp");

                    if (dataSet.Tables["gt_raw_temp"].Rows.Count > 0)//중복이 있으면 저장안함
                        return bReturn;
                }

                // INSERT
                query = "INSERT INTO " +  drWork[0]["TableName"].ToString() +"("
                        + " ATTEND_DT,EMP_NO,NAME,STRT_DATE,STRT_HH,STRT_MM,END_DATE,END_HH,END_MM,INSRT_DT"
                        + ") values ("
                        + "@ATTEND_DT"
                        + ",@EMP_NO"
                        + ",@NAME"
                        + ",@STRT_DATE"
                        + ",@STRT_HH"
                        + ",@STRT_MM"
                        + ",@END_DATE"
                        + ",@END_HH"
                        + ",@END_MM"
                        + ",getdate()"
                        + ")";
                       
                cmd.CommandText = query;
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@EMP_NO", SqlDbType.NVarChar).Value = userNumber;
                cmd.Parameters.Add("@NAME", SqlDbType.NVarChar).Value = clsAccess.userName;
                cmd.Parameters.Add("@ATTEND_DT", SqlDbType.DateTime).Value = clsAccess.accessDate;
                if (clsAccess.authMode == EAuthMode.ON)
                {
                    cmd.Parameters.Add("@STRT_DATE", SqlDbType.DateTime).Value =  clsAccess.accessDate ;
                    cmd.Parameters.Add("@STRT_HH", SqlDbType.Int).Value = Convert.ToInt32(hour.Substring(0, 2));
                    cmd.Parameters.Add("@STRT_MM", SqlDbType.Int).Value = Convert.ToInt32(hour.Substring(2, 2));
                    cmd.Parameters.Add("@END_DATE", SqlDbType.DateTime).Value = DBNull.Value;
                    cmd.Parameters.Add("@END_HH", SqlDbType.Int).Value = DBNull.Value;
                    cmd.Parameters.Add("@END_MM", SqlDbType.Int).Value = DBNull.Value;
                }
                else
                {
                    cmd.Parameters.Add("@STRT_DATE", SqlDbType.DateTime).Value = DBNull.Value;
                    cmd.Parameters.Add("@STRT_HH", SqlDbType.Int).Value = DBNull.Value;
                    cmd.Parameters.Add("@STRT_MM", SqlDbType.Int).Value = DBNull.Value;
                    cmd.Parameters.Add("@END_DATE", SqlDbType.DateTime).Value = clsAccess.accessDate;
                    cmd.Parameters.Add("@END_HH", SqlDbType.Int).Value = Convert.ToInt32(hour.Substring(0, 2));
                    cmd.Parameters.Add("@END_MM", SqlDbType.Int).Value = Convert.ToInt32(hour.Substring(2, 2));
                }
                int count = 0;
                count = cmd.ExecuteNonQuery();
                CommonUtill.LogFile("SaveERP", "성공 : " + clsAccess.userID + " "+userNumber + " " + clsAccess.userName+" "
                    + clsAccess.accessDate.ToString("yyyy-MM-dd HH:mm:ss") + " " + clsAccess.authMode.ToString());
                return true;
                #endregion
            }
            catch(Exception ex)
            {
                CommonUtill.LogFile("SaveERP", "실패 : " + clsAccess.userID + " " + userNumber + " " + clsAccess.userName + " "
                    + clsAccess.accessDate.ToString("yyyy-MM-dd HH:mm:ss") + " " + clsAccess.authMode.ToString()+" "+ex.Message);
                return false;
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();

                if (ad != null)
                    ad.Dispose();

                if (conn != null)
                    conn.Close();
            }
            
        }
        
        public bool RemoteSave(DIGET_ACCESS clsAccess)
        {
            
            //인증기록 DB저장시 RemoteSave 와 LinkFileSave 호출하면 알아서 저장함
            //DIGET_ACCESS_EX 는 DIGET_ACCESS 에서 userNumber, DeviceName 추가로 사용
            DIGET_ACCESS_EX clsdbAccess = new DIGET_ACCESS_EX();
            clsdbAccess.accessDate = clsAccess.accessDate;
            clsdbAccess.authMode = clsAccess.authMode;
            clsdbAccess.deviceID = clsAccess.deviceID;
            clsdbAccess.result = clsAccess.result;
            clsdbAccess.userID = clsAccess.userID;
            clsdbAccess.userName = clsAccess.userName;

            string query = string.Empty;
            bool bReturn = false;
            SqlConnection conn = null;
            SqlCommand cmd = null;
            SqlDataAdapter ad = null;
            OracleConnection connOracle = null;
            OracleCommand cmdOracle = null;
            OracleDataAdapter adOracle = null;
            string gubun = ((int)LINKCOLUMN_GUBUN.WORK_db).ToString();
            try
            {
                if (clsdbAccess.result != 0)
                {
                    return true;
                }
                if ((clsdbAccess.userID == "") || clsdbAccess.authMode < 0)
                {
                    return true;
                }

                EAuthMode mode = clsdbAccess.authMode;//인증모드
                DataTable dt = SelectLinkDB();
                if(dt==null ||dt.Rows.Count==0)
                    return true;
                DataRow[] drWork = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.WORK_db + "'");
                bool bWorkUsed = drWork.Length>0?((bool)drWork[0]["linkUse"]?true:false):false;//0번째 근태, 1번째 식수
                DataRow[] drFood = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.FOOD_db + "'");
                bool bMealUsed = drFood.Length > 0 ? ((bool)drFood[0]["linkUse"] ? true:false ) : false;//0번째 근태, 1번째 식수
                if (!bWorkUsed && !bMealUsed)
                    return true;
                string Customizing = drWork[0]["Customizing"] != DBNull.Value ? drWork[0]["Customizing"].ToString() : "";//이퍼블릭
                string DBGubun = drWork[0]["DBGubun"] != DBNull.Value ? drWork[0]["DBGubun"].ToString() : "";
                ERPAuthMode authMode = new ERPAuthMode();//인증모드 저장할지 안할지 세팅정보
                ERPMealCode mealCode = new ERPMealCode();
                ERPFormat workDateformat = new ERPFormat();
                ERPFormat foodDateformat = new ERPFormat();

                ERPDBInfo erpWorkDBInfo = GetErpDBInfo(drWork[0]);
                ERPDBInfo erpFoodDBInfo = GetErpDBInfo(drFood[0]);

                #region //TB_LinkDB에서 db연동 정보 가져오기
                if (bWorkUsed)
                {
                    authMode.bChulgeun = (bool)drWork[0]["Mode1Use"];
                    authMode.cChulgeun = drWork[0]["Mode1Data"].ToString();
                    authMode.bWechul = (bool)drWork[0]["Mode2Use"];
                    authMode.cWechul = drWork[0]["Mode2Data"].ToString();
                    authMode.bBokgui = (bool)drWork[0]["Mode3Use"];
                    authMode.cBokgui = drWork[0]["Mode3Data"].ToString();
                    authMode.bTwegeun = (bool)drWork[0]["Mode4Use"];
                    authMode.cTwegeun = drWork[0]["Mode4Data"].ToString();
                    authMode.bYunjang = (bool)drWork[0]["Mode5Use"];
                    authMode.cYunjang = drWork[0]["Mode5Data"].ToString();
                    authMode.bTeukgeun = (bool)drWork[0]["Mode6Use"];
                    authMode.cTeukgeun = drWork[0]["Mode6Data"].ToString();
                    authMode.bSunchal = (bool)drWork[0]["Mode7Use"];
                    authMode.cSunchal = drWork[0]["Mode7Data"].ToString();
                    authMode.bChulip = (bool)drWork[0]["Mode8Use"];
                    authMode.cChulip = drWork[0]["Mode8Data"].ToString();
                    
                    workDateformat.DateTimeFormat = drWork[0]["DateTimeFormat"].ToString();
                    workDateformat.DateFormat = drWork[0]["DateFormat"].ToString();
                    workDateformat.TimeFormat = drWork[0]["TimeFormat"].ToString();
                }
                if (bMealUsed)//식수
                {
                    mealCode.bMenu1 = (bool)drFood[0]["Mode1Use"];
                    mealCode.cMenu1 = drFood[0]["Mode1Data"].ToString();
                    mealCode.bMenu2 = (bool)drFood[0]["Mode2Use"];
                    mealCode.cMenu2 = drFood[0]["Mode2Data"].ToString();
                    mealCode.bMenu3 = (bool)drFood[0]["Mode3Use"];
                    mealCode.cMenu3 = drFood[0]["Mode3Data"].ToString();
                    mealCode.bMenu4 = (bool)drFood[0]["Mode4Use"];
                    mealCode.cMenu4 = drFood[0]["Mode4Data"].ToString();
                    mealCode.bMenu5 = (bool)drFood[0]["Mode5Use"];
                    mealCode.cMenu5 = drFood[0]["Mode5Data"].ToString();
                    mealCode.bMenu6 = (bool)drFood[0]["Mode6Use"];
                    mealCode.cMenu6 = drFood[0]["Mode6Data"].ToString();
                    mealCode.bMenu7 = (bool)drFood[0]["Mode7Use"];
                    mealCode.cMenu7 = drFood[0]["Mode7Data"].ToString();
                    mealCode.bMenu8 = (bool)drFood[0]["Mode8Use"];
                    mealCode.cMenu8 = drFood[0]["Mode8Data"].ToString();
                    mealCode.bMenu9 = (bool)drFood[0]["Mode9Use"];
                    mealCode.cMenu9 = drFood[0]["Mode9Data"].ToString();
                    mealCode.bMenu10 = (bool)drFood[0]["Mode10Use"];
                    mealCode.cMenu10 = drFood[0]["Mode10Data"].ToString();
                    mealCode.bMenu11 = (bool)drFood[0]["Mode11Use"];
                    mealCode.cMenu11 = drFood[0]["Mode11Data"].ToString();
                    mealCode.bMenu12 = (bool)drFood[0]["Mode12Use"];
                    mealCode.cMenu12 = drFood[0]["Mode12Data"].ToString();
                    foodDateformat.DateTimeFormat = drFood[0]["DateTimeFormat"].ToString();
                    foodDateformat.DateFormat = drFood[0]["DateFormat"].ToString();
                    foodDateformat.TimeFormat = drFood[0]["TimeFormat"].ToString();
                }
                #endregion
                bool isMeal = false;//현재 저장할 인증기록이 식수인지 근태인지

                if ((int)mode >= (int)EAuthMode.MENU1)
                {
                    isMeal = true;
                    gubun = "1";
                }

                #region 인증기록 걸러내기
                if (!CheckModeUse(authMode, mealCode, bWorkUsed, bMealUsed, mode))
                    return true;
                #endregion

                #region 중복체크 쿼리 생성
                DateTime attendDateTime = clsdbAccess.accessDate;
                string attendDate = attendDateTime.ToString(workDateformat.DateFormat);
                string attendTime = attendDateTime.ToString(foodDateformat.TimeFormat);

                
                #region List<Column> columns 만들기
                List<ERPColumn> columns = new List<ERPColumn>();
                columns = MakeLinkColumns(gubun);
                
                if (columns.Count == 0)
                    return true;
                #endregion
                string where = string.Empty;
                query += "SELECT * FROM " + (isMeal ? drFood[0]["TableName"].ToString() : drWork[0]["TableName"].ToString());
                DataTable dtUser = userbiz.SelectUserList(clsdbAccess.userID);
                string userNumber = "";
                string userTelNumber = "";
                if (dtUser.Rows.Count > 0)
                {
                    userNumber = String.IsNullOrEmpty(dtUser.Rows[0]["userNumber"].ToString()) ? "" : dtUser.Rows[0]["userNumber"].ToString();
                    userTelNumber = String.IsNullOrEmpty(dtUser.Rows[0]["userTelNumber"].ToString()) ? "" : dtUser.Rows[0]["userTelNumber"].ToString();
                }
                if (Customizing == "ECOPROGEM" && userTelNumber=="")
                {
                    return true;
                }
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns[i].Data == "사원번호")
                        clsdbAccess.userNumber = userNumber;
                    else if (columns[i].Data == "전화번호")
                        clsdbAccess.userTelNumber = userTelNumber;
                    else if (columns[i].Data == "단말기명")
                        clsdbAccess.deviceName = GetDeviceName(clsdbAccess.deviceID);
                    if (columns[i].Key)
                    {
                        if (where == string.Empty)
                            where += columns[i].Name + " = ";
                        else
                            where += " AND " + columns[i].Name + " = ";

                        where += GetValue(gubun,clsdbAccess, columns, i, authMode, mealCode, isMeal ? foodDateformat : workDateformat);
                    }
                }
                #endregion
                #region erp db 저장
                if (DBGubun == "0")//mssql
                {
                    conn = new SqlConnection();
                    conn.ConnectionString = CommonUtill.GetConnectionStringbyERPDBInfo(isMeal ? erpFoodDBInfo : erpWorkDBInfo);
                    conn.Open();

                    cmd = new SqlCommand();
                    cmd.Connection = conn;

                    if (where != string.Empty)
                    {
                        query += " WHERE " + where;

                        cmd.CommandType = CommandType.Text;

                        ad = new SqlDataAdapter();
                        cmd.CommandText = query;//중복체크 쿼리
                        ad.SelectCommand = cmd;

                        DataSet dataSet = new DataSet();

                        ad.Fill(dataSet, "gt_raw_temp");

                        if (dataSet.Tables["gt_raw_temp"].Rows.Count > 0)//중복이 있으면 저장안함
                            return true;
                    }
                }
                else if (DBGubun == "1")//oraclel
                {
                    connOracle = new OracleConnection();
                    connOracle.ConnectionString = CommonUtill.GetConnectionStringbyERPDBInfo(isMeal ? erpFoodDBInfo : erpWorkDBInfo);
                    connOracle.Open();

                    cmdOracle = new OracleCommand();
                    cmdOracle.Connection = connOracle;

                    if (where != string.Empty)
                    {
                        query += " WHERE " + where;

                        cmdOracle.CommandType = CommandType.Text;

                        adOracle = new OracleDataAdapter();
                        cmdOracle.CommandText = query;//중복체크 쿼리
                        adOracle.SelectCommand = cmdOracle;

                        DataSet dataSet = new DataSet();

                        adOracle.Fill(dataSet, "gt_raw_temp");

                        if (dataSet.Tables["gt_raw_temp"].Rows.Count > 0)//중복이 있으면 저장안함
                            return true;
                    }
                }
                // INSERT
                query = "INSERT INTO " + (isMeal ? drFood[0]["TableName"].ToString() : drWork[0]["TableName"].ToString()) + "(";
                string columnNames = string.Empty;
                string columnValues = string.Empty;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columnNames == string.Empty)
                        columnNames = columns[i].Name;
                    else
                        columnNames += ", " + columns[i].Name;
                }
                query += columnNames;
                query += ") VALUES (";
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columnValues != string.Empty)
                        columnValues += ", ";

                    columnValues += GetValue(gubun, clsdbAccess, columns, i, authMode, mealCode, isMeal ? foodDateformat : workDateformat);
                }
                query += columnValues;
                query += ")";

                    //if (Customizing == "이퍼블릭")
                    //{
                    //    query = "insert into " + drWork[0]["TableName"].ToString() + "("
                    //        + "mseq,atymd,athm,regid,regymd,modid,modymd) values ("
                    //        + "max(mseq)+1"
                    //        + ",'" + clsdbAccess.accessDate.ToString(workDateformat.DateFormat) + "'"
                    //        + ",'" + clsdbAccess.accessDate.ToString(workDateformat.TimeFormat) + "'"
                    //        + ",'" + clsdbAccess.userNumber + "'"
                    //        + ",'" + clsdbAccess.accessDate.ToString(workDateformat.DateFormat) + "'"
                    //        + ",'" + clsdbAccess.userNumber + "'"
                    //        + ",'" + clsdbAccess.accessDate.ToString(workDateformat.DateFormat) + "')";
                    //}
                int result = 0; 
                if (DBGubun == "0")
                {
                    cmd.CommandText = query;
                    result = cmd.ExecuteNonQuery();
                }
                else if (DBGubun == "1")
                {
                    cmdOracle.CommandText = query;
                    result = cmdOracle.ExecuteNonQuery();
                }
                CommonUtill.LogFile("linkDB", query + " count = " + result.ToString());
                
                #endregion
            }
            catch(Exception ex)
            {
                CommonUtill.LogFile("linkDB", "error "+ query + " "+ex.Message);
                throw ex;
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();

                if (ad != null)
                    ad.Dispose();

                if (conn != null)
                    conn.Close();

                if (cmdOracle != null)
                    cmdOracle.Dispose();

                if (adOracle != null)
                    adOracle.Dispose();

                if (connOracle != null)
                    connOracle.Close();
            }
            return true;
        }
        private string GetDeviceName(int deviceID)
        {
            string deviceName = "";
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            dt = ExecuteAdapterDt(cmd);
            if (dt.Rows.Count > 0)
                deviceName = dt.Rows[0]["deviceName"].ToString();
            return deviceName;
        }
        private string GetUserNumber(string userID)
        {
            string userNumber = "";
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_SELECT";
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@userName", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = "";
            cmd.Parameters.Add("@departmentID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@positionID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginAuthID", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@authMethod", SqlDbType.Int).Value = -1;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = "";
            dt = ExecuteAdapterDt(cmd);
            if (dt.Rows.Count > 0)
                userNumber = String.IsNullOrEmpty(dt.Rows[0]["userNumber"].ToString()) ? "" : dt.Rows[0]["userNumber"].ToString();
            return userNumber;
        }
        
        public string GetValue(string linkType, DIGET_ACCESS_EX aInpuData, List<ERPColumn> aColumns, int aIndex, ERPAuthMode aMode, ERPMealCode aCode, ERPFormat aFormat)
        {
            //linkType==0 db 근태, 1 db 식수 ,2 파일
            string value = string.Empty;

            if (aColumns[aIndex].Data == "입력안함")
            {
                return "NULL";
            }
            else
            {
                switch (aColumns[aIndex].Data)
                {
                    case "고정값":
                        {
                            value = aColumns[aIndex].FixedData;
                            break;
                        }
                    case "이름":
                        {
                            value = aInpuData.userName;
                            break;
                        }
                    case "사원번호":
                        {
                            value = aInpuData.userNumber;
                            break;
                        }
                    case "전화번호":
                        {
                            value = aInpuData.userTelNumber;
                            break;
                        }
                    case "인증번호":
                        {
                            value = aInpuData.userID.ToString();
                            break;
                        }
                    case "인증모드":
                        {
                            #region
                            switch (aInpuData.authMode)
                            {
                                case EAuthMode.ACCESS:
                                    value = aMode.cChulip;
                                    break;
                                case EAuthMode.ON:
                                    value = aMode.cChulgeun;
                                    break;
                                case EAuthMode.OUT:
                                    value = aMode.cWechul;
                                    break;
                                case EAuthMode.IN:
                                    value = aMode.cBokgui;
                                    break;
                                case EAuthMode.OFF:
                                    value = aMode.cTwegeun;
                                    break;
                                case EAuthMode.OVER:
                                    value = aMode.cYunjang;
                                    break;
                                case EAuthMode.SPECIAL:
                                    value = aMode.cTeukgeun;
                                    break;
                                case EAuthMode.PATROL:
                                    value = aMode.cSunchal;
                                    break;
                            }
                            break;
                            #endregion
                        }
                    case "메뉴코드":
                        {
                            #region
                            switch (aInpuData.authMode)
                            {
                                case EAuthMode.MENU1:
                                    value = aCode.cMenu1;
                                    break;
                                case EAuthMode.MENU2:
                                    value = aCode.cMenu2;
                                    break;
                                case EAuthMode.MENU3:
                                    value = aCode.cMenu3;
                                    break;
                                case EAuthMode.MENU4:
                                    value = aCode.cMenu4;
                                    break;
                                case EAuthMode.MENU5:
                                    value = aCode.cMenu5;
                                    break;
                                case EAuthMode.MENU6:
                                    value = aCode.cMenu6;
                                    break;
                                case EAuthMode.MENU7:
                                    value = aCode.cMenu7;
                                    break;
                                case EAuthMode.MENU8:
                                    value = aCode.cMenu8;
                                    break;
                                case EAuthMode.MENU9:
                                    value = aCode.cMenu9;
                                    break;
                                case EAuthMode.MENU10:
                                    value = aCode.cMenu10;
                                    break;
                                case EAuthMode.MENU11:
                                    value = aCode.cMenu11;
                                    break;
                                case EAuthMode.MENU12:
                                    value = aCode.cMenu12;
                                    break;
                            }
                            break;
                            #endregion
                        }
                    case "인증일시":
                        {
                            DateTime attendDateTime = aInpuData.accessDate;
                            value = attendDateTime.ToString(aFormat.DateTimeFormat);
                            break;
                        }
                    case "인증일자":
                        {
                            DateTime attendDateTime = aInpuData.accessDate;
                            value = attendDateTime.ToString(aFormat.DateFormat);
                            break;
                        }
                    case "인증시간":
                        {
                            DateTime attendDateTime = aInpuData.accessDate;
                            value = attendDateTime.ToString(aFormat.TimeFormat);
                            break;
                        }
                    case "단말기명":
                        {
                            value = aInpuData.deviceName;
                            break;
                        }
                    case "현재시간":
                        {
                            value = DateTime.Now.ToString(aColumns[aIndex].FixedData);
                            break;
                        }
                    case "단말기아이디":
                        {
                            value = aInpuData.deviceID.ToString();
                            break;
                        }
                    case "요일":
                        {
                            Hashtable week = new Hashtable();
                            week.Add("일", 1);
                            week.Add("월", 2);
                            week.Add("화", 3);
                            week.Add("수", 4);
                            week.Add("목", 5);
                            week.Add("금", 6);
                            week.Add("토", 7);
                            DateTime attendDateTime = aInpuData.accessDate;
                            value = week[attendDateTime.ToString("ddd")].ToString();
                            break;
                        }
                }
                if (linkType != ((int)LINKCOLUMN_GUBUN.Work_txt).ToString())//파일연동이 아니면
                {
                    if (aColumns[aIndex].Type.ToLower() != "int" && aColumns[aIndex].Type.ToLower() != "bit")
                        value = "'" + value + "'";

                    else if (aColumns[aIndex].Type.ToLower() == "int")
                        value = " " + Convert.ToInt32(value).ToString() + " ";
                }
                else
                {
                    if (aColumns[aIndex].FixedData != "" && aColumns[aIndex].Length>0)
                    {
                        if (aColumns[aIndex].Key) //뒤로채우기
                            value = value.PadRight(aColumns[aIndex].Length, Convert.ToChar(Convert.ToInt32(aColumns[aIndex].FixedData.Substring(0, 1))));
                        else
                            value = value.PadLeft(aColumns[aIndex].Length, Convert.ToChar(Convert.ToInt32(aColumns[aIndex].FixedData.Substring(0, 1))));
                    }
                }
            }

            return value;
        }
        public bool CheckModeUse(ERPAuthMode authMode, ERPMealCode mealCode, bool bWorkUsed, bool bMealUsed, EAuthMode mode)
        {
            bool bReturn = false;

            #region 인증기록 걸러내기
            if (!((int)mode >= (int)EAuthMode.MENU1 && (int)mode <= (int)EAuthMode.MENU12)
                && !((int)mode >= (int)EAuthMode.ACCESS && (int)mode <= (int)EAuthMode.PATROL))
                return bReturn;
            
            if (!bMealUsed)//식수사용안하면 식수일때 넘어가기
            {
                if ((int)mode >= (int)EAuthMode.MENU1 && (int)mode <= (int)EAuthMode.MENU12)
                    return bReturn;
            }
            if (!bWorkUsed)
            {
                if ((int)mode >= (int)EAuthMode.ACCESS && (int)mode <= (int)EAuthMode.PARTGUARD)
                    return bReturn;
            }
            if ( mode == EAuthMode.INFO || mode == EAuthMode.INLINE || mode == EAuthMode.ENVIRONMENT //||mode == EAuthMode.ACCESS 
                || mode == EAuthMode.GUARD || mode == EAuthMode.REALEASE || mode == EAuthMode.HOMEGUARD || mode == EAuthMode.PARTGUARD)
                return false;

            if (mode == EAuthMode.ON && !authMode.bChulgeun) return bReturn;
            else if (mode == EAuthMode.OFF && !authMode.bTwegeun) return bReturn;
            else if (mode == EAuthMode.OUT && !authMode.bWechul) return bReturn;
            else if (mode == EAuthMode.IN && !authMode.bBokgui) return bReturn;
            else if (mode == EAuthMode.OVER && !authMode.bYunjang) return bReturn;
            else if (mode == EAuthMode.SPECIAL && !authMode.bTeukgeun) return bReturn;
            else if (mode == EAuthMode.PATROL && !authMode.bSunchal) return bReturn;
            else if (mode == EAuthMode.ACCESS && !authMode.bChulip) return bReturn;
            else if (mode == EAuthMode.MENU1 && !mealCode.bMenu1) return bReturn;
            else if (mode == EAuthMode.MENU2 && !mealCode.bMenu2) return bReturn;
            else if (mode == EAuthMode.MENU3 && !mealCode.bMenu3) return bReturn;
            else if (mode == EAuthMode.MENU4 && !mealCode.bMenu4) return bReturn;
            else if (mode == EAuthMode.MENU5 && !mealCode.bMenu5) return bReturn;
            else if (mode == EAuthMode.MENU6 && !mealCode.bMenu6) return bReturn;
            else if (mode == EAuthMode.MENU7 && !mealCode.bMenu7) return bReturn;
            else if (mode == EAuthMode.MENU8 && !mealCode.bMenu8) return bReturn;
            else if (mode == EAuthMode.MENU9 && !mealCode.bMenu9) return bReturn;
            else if (mode == EAuthMode.MENU10 && !mealCode.bMenu10) return bReturn;
            else if (mode == EAuthMode.MENU11 && !mealCode.bMenu11) return bReturn;
            else if (mode == EAuthMode.MENU12 && !mealCode.bMenu12) return bReturn;

            return true;
            #endregion
        }
        public List<ERPColumn> MakeLinkColumns(string gubun)
        {

            #region List<Column> columns 만들기
            List<ERPColumn> columns = new List<ERPColumn>();
            DataTable dtLinkColumn = SelectLinkColumn();
            string query = "gubun = '"+gubun+"'";
            string checkcol = "ColumnName";
            if (gubun == ((int)LINKCOLUMN_GUBUN.Work_txt).ToString())
                checkcol = "LinkData";
            DataRow[] drColumn = dtLinkColumn.Select(query);
            foreach (DataRow dr in drColumn)
            {
                if (String.IsNullOrEmpty(dr[checkcol].ToString()))
                    continue;
                ERPColumn col = new ERPColumn();
                col.Name = dr["ColumnName"].ToString();
                col.Type = dr["DataType"].ToString();
                int tmp = 0;
                if (int.TryParse(dr["Length"].ToString(), out tmp))
                    col.Length = tmp;
                else
                    col.Length = 0;
                col.Data = dr["LinkData"].ToString();
                col.FixedData = dr["FixData"].ToString();
                col.Key = (bool)dr["isKey"];
                columns.Add(col);
            }
            return columns;
            #endregion
        }
        public ERPUserColumnCheck CheckUserColumn(List<ERPColumn> aColumns,string insertcode, string deletecode, string customizing)
        {
            ERPUserColumnCheck erpcolumnChk = new ERPUserColumnCheck();
            erpcolumnChk.loadID = false;
            erpcolumnChk.bSabun = false;
            erpcolumnChk.bSyncCheck = false;
            erpcolumnChk.bResult = false;
            erpcolumnChk.loadUserGroup = false;
            erpcolumnChk.bDateTime = false;
            erpcolumnChk.bIndex = false;
            erpcolumnChk.chkcolumnName = "";
            erpcolumnChk.idcolumnName = "";
            erpcolumnChk.sabuncolumnName = "";
            erpcolumnChk.resultcolumnName = "";
            erpcolumnChk.datetimecolumnName = "";
            erpcolumnChk.datetimecolumnType = "";
            erpcolumnChk.Indexcolumn = "";
            erpcolumnChk.resultData = "S";
            erpcolumnChk.DeleteCode = deletecode;
            erpcolumnChk.InsertCode = insertcode;
            erpcolumnChk.Customizing = customizing;
            #region ERPColumn 체크
            foreach (ERPColumn col in aColumns)
            {
                switch (col.Data)
                {
                    case "ID":
                        {
                            erpcolumnChk.loadID = true;
                            erpcolumnChk.idcolumnName = col.Name;
                            break;
                        }
                    case "변경체크값":
                        {
                            erpcolumnChk.bSyncCheck = true;
                            erpcolumnChk.chkcolumnName = col.Name;
                            break;
                        }
                    case "사용자그룹":
                        {
                            erpcolumnChk.loadUserGroup = true;
                            break;
                        }
                    case "사번":
                        {
                            erpcolumnChk.bSabun = true;
                            erpcolumnChk.sabuncolumnName = col.Name;
                            break;
                        }
                    case "순번":
                        {
                            erpcolumnChk.bIndex = true;
                            erpcolumnChk.Indexcolumn = col.Name;
                            break;
                        }
                    case "결과값":
                        {
                            erpcolumnChk.bResult = true;
                            erpcolumnChk.resultcolumnName = col.Name;
                            erpcolumnChk.resultData = col.FixedData;
                            break;
                        }
                    case "실행시간":
                        {
                            erpcolumnChk.bDateTime = true;
                            erpcolumnChk.datetimecolumnName = col.Name;
                            erpcolumnChk.datetimecolumnType = col.Type;
                            break;
                        }
                    

                }
            }

            #endregion
            return erpcolumnChk;
        }
        #endregion

        #region text파일 생성
        public bool LinkFileSave(List<DIGET_ACCESS_EX> lstDBAccess)
        {
            bool bReturn = false;
            string linkType = ((int)LINKCOLUMN_GUBUN.Work_txt).ToString();//2. 파일연동 1:DB연동
            try
            {
                
                DataTable dt = SelectLinkDB();
                if (dt.Rows.Count == 0)
                    return false;

                DataRow[] drWork = dt.Select("gubun='" + (int)LINKCOLUMN_GUBUN.Work_txt + "'");
                bool bWorkUsed = drWork.Length > 0 ? ((bool)drWork[0]["linkUse"] ?true: false ) : false;//0번째 근태, 1: 식수 2:text근태
                if (!bWorkUsed)
                    return false;
                string fileCreateGubun = drWork[0]["FileCreateGubun"].ToString();//0:날짜별 1:하나로
                string fileType = drWork[0]["FileType"].ToString(); //0:text 1:excel
                string DateFormat = drWork[0]["DateFormat"].ToString();
                string TimeFormat = drWork[0]["TimeFormat"].ToString();
                ERPAuthMode authMode = new ERPAuthMode();//인증모드 저장할지 안할지 세팅정보
                ERPMealCode mealCode = new ERPMealCode();
                ERPFormat workDateformat = new ERPFormat();
                ERPFormat foodDateformat = new ERPFormat();
                string strDelimiter = drWork[0]["delimiter"].ToString();
                #region //TB_LinkDB에서 db연동 정보 가져오기
                if (bWorkUsed)
                {
                    authMode.bChulgeun = (bool)drWork[0]["Mode1Use"];
                    authMode.cChulgeun = drWork[0]["Mode1Data"].ToString();
                    authMode.bWechul = (bool)drWork[0]["Mode2Use"];
                    authMode.cWechul = drWork[0]["Mode2Data"].ToString();
                    authMode.bBokgui = (bool)drWork[0]["Mode3Use"];
                    authMode.cBokgui = drWork[0]["Mode3Data"].ToString();
                    authMode.bTwegeun = (bool)drWork[0]["Mode4Use"];
                    authMode.cTwegeun = drWork[0]["Mode4Data"].ToString();
                    authMode.bYunjang = (bool)drWork[0]["Mode5Use"];
                    authMode.cYunjang = drWork[0]["Mode5Data"].ToString();
                    authMode.bTeukgeun = (bool)drWork[0]["Mode6Use"];
                    authMode.cTeukgeun = drWork[0]["Mode6Data"].ToString();
                    authMode.bSunchal = (bool)drWork[0]["Mode7Use"];
                    authMode.cSunchal = drWork[0]["Mode7Data"].ToString();
                    authMode.bChulip = (bool)drWork[0]["Mode8Use"];
                    authMode.cChulip = drWork[0]["Mode8Data"].ToString();
                    
                    workDateformat.DateTimeFormat = drWork[0]["DateTimeFormat"].ToString();
                    workDateformat.DateFormat = drWork[0]["DateFormat"].ToString();
                    workDateformat.TimeFormat = drWork[0]["TimeFormat"].ToString();
                }
                
                #endregion

                #region List<Column> columns 만들기
                List<ERPColumn> columns = new List<ERPColumn>();
                columns = MakeLinkColumns(linkType);

                if (columns.Count == 0)
                    return false;
                #endregion

                string exportDataPathDir = ".\\ExportData\\";

                
                #region//없으면 날짜별 생성, 1이면 파일 하나에 전체 기록 저장
                try
                {
                    if (fileCreateGubun.ToString() == "0")
                    {
                        //날짜별 생성이면 폴더 지웠다가 새로 생성
                        if (Directory.Exists(exportDataPathDir) == true)
                        {
                            Directory.Delete(exportDataPathDir, true);
                            Thread.Sleep(50);
                        }

                        Directory.CreateDirectory(exportDataPathDir);
                    }
                    else
                    {
                        if (!Directory.Exists(exportDataPathDir))
                            Directory.CreateDirectory(exportDataPathDir);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                #endregion
                FileStream f = null;

                byte[] info;

                if (fileType.ToString() == "0")//텍스트
                {
                    DateTime oldDate = Convert.ToDateTime("1999-12-31");
                    string totalColumnValues = "";
                    if (fileCreateGubun.ToString() == "1")//파일 하나에 전체 기록 저장
                    {
                        string fileName = exportDataPathDir + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_근태내역.txt";
                        if (File.Exists(fileName) == true)
                        {
                            f = File.Open(fileName, FileMode.Append);
                        }
                        else
                        {
                            f = File.Create(fileName);
                        }
                    }
                    foreach (DIGET_ACCESS_EX exportData in lstDBAccess)
                    {
                        if (exportData.result != (byte)0)//0x00 인증성공
                        {
                            continue;
                        }
                        if ((exportData.userID == "") || exportData.authMode < 0)
                        {
                            continue;
                        }
                        #region 인증모드로 인증기록 걸러내기
                        //dt =  GetDetailCodeValues("P0008"); //인증모드
                        if (!CheckModeUse(authMode, mealCode, bWorkUsed, false, exportData.authMode))
                            continue;
                        #endregion

                        #region 파일open
                        if (fileCreateGubun.ToString() == "0")
                        {
                            if ((oldDate != exportData.accessDate) || (oldDate == Convert.ToDateTime("1999-12-31")))
                            {
                                if (f != null)
                                {
                                    f.Close();
                                }

                                if (File.Exists(exportDataPathDir + exportData.accessDate.ToString("yyyyMMdd") + ".txt") == true)
                                {
                                    f = File.Open(exportDataPathDir + exportData.accessDate.ToString("yyyyMMdd") + ".txt", FileMode.Append);
                                }
                                else
                                {
                                    f = File.Create(exportDataPathDir + exportData.accessDate.ToString("yyyyMMdd") + ".txt");
                                }

                                oldDate = exportData.accessDate;
                            }
                        }
                        #endregion
                        
                        try
                        {
                            #region 내용
                            totalColumnValues = "";
                            string columnValues = string.Empty;

                            for (int i = 0; i < columns.Count; i++)
                            {
                                if (columnValues != string.Empty)
                                    columnValues += strDelimiter;

                                columnValues += GetValue(linkType, exportData, columns, i, authMode, mealCode, workDateformat);
                            }
                            if (columnValues != "")
                            {
                                columnValues += "\r\n";
                            }
                            totalColumnValues += columnValues;
                            #endregion
                            
                            info = new UTF8Encoding(true).GetBytes(totalColumnValues);
                            f.Write(info, 0, info.Length);
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }//foreach
                    if (f != null)
                    {
                        f.Close();
                    }
                }
                else// if (fileType == "1") //excel
                {
                    SaveLinkFileExcel(lstDBAccess, columns, authMode, mealCode, workDateformat, fileCreateGubun);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bReturn;
        }
        #endregion
        private void SaveLinkFileExcel(List<DIGET_ACCESS_EX> lstExportdata, List<ERPColumn> lstColumns, ERPAuthMode authMode, ERPMealCode mealCode,
            ERPFormat workDateformat, string fileCreateGubun)
        {
            int _int_HeaderTextRowNum = 0;              // 헤더가 표시되는 Row번호
            int _int_Persent = 0;

            IWorkbook _ExcelWorkBook = new XSSFWorkbook();
            ISheet _ExcelWorkSheet = null;

            try
            {

                // Row가 0이라면 할 필요가 없으므로 변환할 자료가 없다라고 메시지 띄운 후 정지한다.
                if (lstExportdata.Count == 0)
                {
                    return;
                }
                string exportDataPathDir = ".\\ExportData\\";
                string _str_FileName = exportDataPathDir + DateTime.Now.ToString("yyyyMMdd.hhmmss") + "_" + "근태내역.xls";

                
                // ============================================================================================
                // 2. 내용을 채운다. 
                // ============================================================================================
                int nrow_content = 1;
                string oldDate = lstExportdata[0].accessDate.ToString("yyyyMMdd");
                _ExcelWorkSheet = _ExcelWorkBook.CreateSheet("sheet1");
                foreach (DIGET_ACCESS_EX exportData in lstExportdata)
                {
                    if (exportData.result != (byte)0)//0x00 인증성공
                    {
                        continue;
                    }
                    if ((exportData.userID == "") || exportData.authMode < 0)
                    {
                        continue;
                    }
                    #region 인증모드로 인증기록 걸러내기
                    //dt =  GetDetailCodeValues("P0008"); //인증모드
                    if (!CheckModeUse(authMode, mealCode, true, false, exportData.authMode))
                        continue;
                    #endregion
                    #region// 1. 헤더 제목을 쓴다.저장한다.새로_ExcelWorkSheet만든다.
                    if ((fileCreateGubun.ToString() == "0" && oldDate != exportData.accessDate.ToString("yyyyMMdd"))
                        // || (filegubun.ToString() == "1" && nrow_content==1)
                        )
                    {
                        nrow_content = 1;
                        _str_FileName = exportDataPathDir + oldDate + ".xls";
                        // 타이틀 만들기
                        // 1 rows, 1 columns
                        var titlerow = _ExcelWorkSheet.CreateRow(_int_HeaderTextRowNum);

                        for (int idx = 0; idx < lstColumns.Count; idx++)
                        {
                            string content = LinkDBGetHeader(lstColumns[idx].Data);

                            titlerow.CreateCell(idx);
                            _ExcelWorkSheet.GetRow(_int_HeaderTextRowNum).GetCell(idx).SetCellValue(content);
                        }
                        using (var fs = new FileStream(_str_FileName, FileMode.Create, FileAccess.Write))
                        {
                            _ExcelWorkBook.Write(fs);
                        }

                        oldDate = exportData.accessDate.ToString("yyyyMMdd");
                        _ExcelWorkBook = new XSSFWorkbook();
                        _ExcelWorkSheet = _ExcelWorkBook.CreateSheet("sheet1");
                    }
                    #endregion
                    int ncol_content = 0;
                    var content_row = _ExcelWorkSheet.CreateRow(nrow_content);

                    for (int idx = 0; idx < lstColumns.Count; idx++)
                    {
                        content_row.CreateCell(ncol_content);
                        
                        string content = GetValue("2", exportData, lstColumns, idx, authMode, mealCode, workDateformat);
                        _ExcelWorkSheet.GetRow(nrow_content).GetCell(ncol_content).SetCellValue(content);
                        ncol_content++;
                    }

                    nrow_content++;
                    oldDate = exportData.accessDate.ToString("yyyyMMdd");

                }
                if (fileCreateGubun.ToString() == "0")
                {
                    _str_FileName = exportDataPathDir + oldDate + ".xls";
                }
                // 타이틀 만들기
                // 1 rows, 1 columns
                var titlerow2 = _ExcelWorkSheet.CreateRow(_int_HeaderTextRowNum);

                for (int idx = 0; idx < lstColumns.Count; idx++)
                {
                    string content = LinkDBGetHeader(lstColumns[idx].Data);

                    titlerow2.CreateCell(idx);
                    _ExcelWorkSheet.GetRow(_int_HeaderTextRowNum).GetCell(idx).SetCellValue(content);
                }
                using (var fs = new FileStream(_str_FileName, FileMode.Create, FileAccess.Write))
                {
                    _ExcelWorkBook.Write(fs);
                }
                GC.Collect();                   // 쓰레기 수집 처리
                GC.WaitForPendingFinalizers();  // 쓰레기 처리하는동안 쓰레드 일시 정지
            }
            catch (COMException ex)
            {
                throw ex;
            }
            finally
            {

            }
        }
        private string LinkDBGetHeader(string columnName)
        {
            string str = string.Empty;

            try
            {
                if (columnName == "인증모드")
                {
                    str += "인증모드";
                }
                else if (columnName == "지문리더기ID")
                {

                    str += "지문리더기ID";
                }
                else if (columnName == "인증일자")
                {
                    str += "인증일자";
                }
                else if (columnName == "인증시간")
                {
                    str += "인증시간";
                }
                else if (columnName == "사원번호")
                {
                    str += "사원번호";
                }
                else if (columnName == "인증번호")
                {
                    str += "인증번호";
                }
                else if (columnName == "이름")
                {
                    str += "이름";
                }
                else if (columnName == "요일")
                {
                    str += "요일";
                }
                else if (columnName == "고정값")
                {
                    str += "고정값";
                }
                else
                    str += columnName;
            }
            catch (Exception ex)
            {
                //LogWrite.Write(@".\prglog\" + DateTime.Now.ToString("yyyyMMdd") + "_export.txt", "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                //        + "] txt 헤더 가져오기 실패 : " + ex.Message + " " + ex.StackTrace);
                throw ex;
            }

            return str;
        }
        public DataTable SelectErpSyncTime()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_ERPSYNCTIME_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int SaveErpSyncTime()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_ERPSYNCTIME_SAVE";
            return ExecuteNonQuery(cmd);
        }
        public int DeleteErpSyncTime()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_ERPSYNCTIME_DELETE";
            return ExecuteNonQuery(cmd);
        }
        #region 비즈메카
        public void dataSendBizmekaERP(DataTable dtecount,string reguserid )
        {
            try
            {
                int idtype = 0;
                string eaddr = string.Empty;
                string ecountkey = string.Empty;
                string tenantId = string.Empty;
                string bzRegNo = string.Empty;
               
                DataTable dt = GetLinkDBBizmeka();
                if (dt.Rows.Count > 0)
                {
                    idtype = Convert.ToInt32(dt.Rows[0]["ecounttype"].ToString());
                    eaddr = dt.Rows[0]["ecountaddress"].ToString();
                    ecountkey = dt.Rows[0]["ecountKey"].ToString();
                    tenantId = dt.Rows[0]["companyId"].ToString();
                    bzRegNo = dt.Rows[0]["companyTaxID"].ToString();
                }
                else
                {
                    DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                    log.menu = "비즈메카";
                    log.mode = "비즈메카 ERP 설정";
                    log.userID = reguserid;
                    log.note = "DB에 설정값 없음";
                    programbiz.InsertClientLog(log);

                    return;
                }
                 string body = "";
                body = "{\"body\":{\"tenantId\":\"" + tenantId + "\"," +
                       "\"bzRegNo\":\"" + bzRegNo + "\"," +
                       "\"workList\":[";
                
                string workList = "";
                string emplNo = "";
                if (idtype==0)
                    emplNo = "ecuserCardNo";
                else if (idtype == 1)
                    emplNo = "ecuserID";
                else if (idtype == 2)
                    emplNo = "ecuserNumber";
                int cnt = 0;
                foreach (DataRow row in dtecount.Rows)
                {
                    if (!((bool)row["chk"]))
                        continue;
                    workList += (cnt > 0 ? "," : "") + "{\"emplNo\":\"" + row[emplNo].ToString() + "\"," +
                                "\"workDate\":\"" + Convert.ToDateTime(row["ecworkday"].ToString()).ToString("yyyyMMdd") + "\"," +//"20171227\","+//
                                "\"workTimeFrom\":\"" 
                                + (row["eccheckin"]==DBNull.Value?"":Convert.ToDateTime(row["eccheckin"].ToString()).ToString("HHmm")) + "\"," +
                                "\"workTimeTo\":\""
                                + (row["eccheckout"] == DBNull.Value ? "" : Convert.ToDateTime(row["eccheckout"].ToString()).ToString("HHmm")) + "\"" +
                                "}";
                    cnt++;
                }

                if (workList != "")
                {
                    workList += "]";
                    body += workList + "}}";
                    var webAddr = eaddr;
                    string returncode = "";
                    string returnDesc = "";
                    
#if !DEBUG
                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
                    httpWebRequest.ContentType = "application/json";
                    httpWebRequest.Method = "POST";
                    httpWebRequest.Headers.Add("bizmekaEZAccessKey", ecountkey);
                    httpWebRequest.ServicePoint.Expect100Continue = false;
                    httpWebRequest.Timeout = 20000;
                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        streamWriter.Write(body);
                        streamWriter.Flush();
                    }
                    var result = "";

                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();

                    }
                    result = result.Substring(result.IndexOf("returnCode"));
                    List<Common.CommonUtill.Json> jsonresult = CommonUtill.JsonParsing(result);
                    Common.CommonUtill.E_BizmekaResponse_Type type = Common.CommonUtill.E_BizmekaResponse_Type.NOT_RESPONSE;

                    #region 응답
                    try
                    {
                        //JSONParser myParser = new JSONParser(result);
                        //returncode = myParser.GetStringValue("errorCode");
                        //returnDesc = myParser.GetStringValue("errorDesc");
                        foreach (Common.CommonUtill.Json temp in jsonresult)
                        {
                            if (temp.Name.ToLower() == "returncode")
                                returncode = temp.Data;
                            else if (temp.Name.ToLower() == "returndesc")
                                returnDesc = temp.Data;
                        }
                    }
                    catch
                    {

                    }

                    if (returncode == "0")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.OK;
                    }
                    else if (returncode == "1")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Required_Parameters;
                    }
                    else if (returncode == "2")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Invalid_Tenant_ID;
                    }
                    else if (returncode == "3")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Invalid_BusinessNumber;
                    }
                    else if (returncode == "4")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Invalid_Parameters;
                    }
                    else if (returncode == "5")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Invalid_dateValue;
                    }
                    else if (returncode == "6")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Failure;
                    }
                    else if (returncode == "99")
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Invalid_AccessKey;
                    }
                    else
                    {
                        type = Common.CommonUtill.E_BizmekaResponse_Type.Failure;
                    }
                    #endregion
                    DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                    log.menu = "비즈메카";
                    log.mode = "비즈메카 ERP 전송 결과";
                    log.userID = reguserid;
                    log.note = returncode + " " + ((Common.CommonUtill.E_BizmekaResponse_Type)type).ToString();
                    programbiz.InsertClientLog(log);
#endif
#if DEBUG
                    returncode = "0";
#endif
                    SetBizmekaErp(dtecount, (returncode == "0" ? 1 : 0));
                }

            }
            catch (WebException wex)
            {
                
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "비즈메카";
                log.mode = "비즈메카 ERP 전송 WebException";
                log.userID = reguserid;
                log.note = wex.Message;
                programbiz.InsertClientLog(log);
                throw wex;
            }
            catch (Exception ex)
            {
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "비즈메카";
                log.mode = "비즈메카 ERP 전송 Exception";
                log.userID = reguserid;
                log.note = ex.Message;
                programbiz.InsertClientLog(log);
                throw ex;
            }
            finally
            {
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "비즈메카";
                log.mode = "비즈메카 ERP 전송";
                log.userID = reguserid;
                log.note = "비즈메카 ERP 전송 끝";
                programbiz.InsertClientLog(log);
            }
        }
        #endregion
        #region 이카운트

        public void dataSendEcountERP(DateTime start, DateTime end, string userid = "", int chktype = 0)
        {
            try
            {
                int idtype = 0;
                string eaddr = string.Empty;
                string ecountkey = string.Empty;

                DataTable dt = GetLinkDBEcount();
                if (dt.Rows.Count > 0)
                {
                    idtype = Convert.ToInt32(dt.Rows[0]["ecounttype"].ToString());
                    eaddr = dt.Rows[0]["ecountaddress"].ToString();
                    ecountkey = dt.Rows[0]["ecountKey"].ToString();
                }
                else
                {
                    DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                    log.menu = "이카운트";
                    log.mode = "이카운트 ERP 설정";
                    log.userID = "Server";
                    log.note = "ecount key : " + ecountkey;
                    programbiz.InsertClientLog(log);

                    return;
                }

                chktype = 1;

                DataTable dtecount = SelecteCountSendData(start.ToString("yyyy-MM-dd"), end.ToString("yyyy-MM-dd"), userid, chktype);
                dtecount.AcceptChanges();

                DataTable dtsend = dtecount.Clone();

                for (DateTime Z = start; Z <= end; Z = Z.AddDays(1))
                {
                    dtsend.Rows.Clear();

                    foreach (DataRow row in dtecount.Rows)
                    {
                        if (Z.ToString("yyyy-MM-dd") == row["ecworkday"].ToString() && Convert.ToBoolean(row["chk"]))
                        {
                            DataRow nrow = dtsend.NewRow();
                            for (int s = 0; s < dtecount.Columns.Count; s++)
                                nrow[s] = row[s];

                            dtsend.Rows.Add(nrow);
                        }
                    }

                    if (dtsend.Rows.Count > 0)
                    {
                        int ecountsendok = 0;

                        string workday = string.Empty;
                        string aidlist = string.Empty;
                        string checkin = string.Empty;
                        string checkout = string.Empty;

                        workday = Z.ToString("yyyyMMdd");

                        string[] idlist = new string[dtsend.Rows.Count];
                        string[] inlist = new string[dtsend.Rows.Count];
                        string[] outlist = new string[dtsend.Rows.Count];

                        for (int i = 0; i < dtsend.Rows.Count; i++)
                        {
                            switch (idtype)
                            {
                                case 0:
                                    idlist[i] = dtsend.Rows[i]["ecuserCardNo"].ToString().Replace("\0", "");
                                    break;
                                case 1:
                                    idlist[i] = dtsend.Rows[i]["ecuserID"].ToString();
                                    break;
                                case 2:
                                    idlist[i] = dtsend.Rows[i]["ecuserNumber"].ToString();
                                    break;
                                default:
                                    idlist[i] = "";
                                    break;
                            }

                            inlist[i] = dtsend.Rows[i]["eccheckin"].ToString();
                            outlist[i] = dtsend.Rows[i]["eccheckout"].ToString();
                        }

                        aidlist = string.Join("∬", idlist);
                        checkin = string.Join("∬", inlist);
                        checkout = string.Join("∬", outlist);

                        var webAddr = eaddr;
                        var httpWebRequest = (HttpWebRequest)WebRequest.Create(webAddr);
                        httpWebRequest.ContentType = "application/json";
                        httpWebRequest.Method = "POST";
                        httpWebRequest.Timeout = 20000;
                        using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                        {
                            var json = new JavaScriptSerializer().Serialize(new
                            {
                                ATTRS_KEY = ecountkey,
                                WORK_DAY = workday,
                                ATTRS_ID_LIST = aidlist,            //"00001∬00002",
                                CHECK_IN_DT_LIST = checkin,         //"2017/05/02 08:35:10∬2017/05/02 08:55:11",
                                CHECK_OUT_DT_LIST = checkout,       //"2017/05/02 18:35:10∬2017/05/02 19:21:31"
                            });
                            streamWriter.Write(json);
                            streamWriter.Flush();
                        }
                        var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                        using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                        {
                            var result = streamReader.ReadToEnd();
                            var deserializer = new JavaScriptSerializer();
                            ECount rateResponse = deserializer.Deserialize<ECount>(result);

                            if (rateResponse.Data.ErrorCode.Equals("S0000"))
                                ecountsendok = 1;

                            DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                            log.menu = "이카운트";
                            log.mode = "이카운트 ERP 전송 결과";
                            log.userID = "Server";
                            log.note = idlist.Length.ToString() + " 명" + rateResponse.Data.ErrorCode;
                            programbiz.InsertClientLog(log);
                        }
                        SetEcountErp(dtsend, ecountsendok);
                    }
                }
            }
            catch (WebException wex)
            {
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "이카운트";
                log.mode = "이카운트 ERP 전송 WebException";
                log.userID = "Server";
                log.note = wex.Message;
                programbiz.InsertClientLog(log);
            }
            catch (Exception ex)
            {
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "이카운트";
                log.mode = "이카운트 ERP 전송 Exception";
                log.userID = "Server";
                log.note = ex.Message;
                programbiz.InsertClientLog(log);
            }
            finally
            {
                DIGET_CLIENTLOG log = new DIGET_CLIENTLOG();
                log.menu = "이카운트";
                log.mode = "이카운트 ERP 전송";
                log.userID = "Server";
                log.note = "이카운트 ERP 전송 끝";
                programbiz.InsertClientLog(log);
            }
        }

        public DataTable SelecteCountSendData(string startday, string endday, string userid = "", int type = 0)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_ECOUNT_SEND_SELECT";
            cmd.Parameters.Add("@startday", SqlDbType.NVarChar).Value = startday;
            cmd.Parameters.Add("@endday", SqlDbType.NVarChar).Value = endday;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(userid) ? "" : userid.PadLeft(16, '0');
            cmd.Parameters.Add("@chktype", SqlDbType.Int).Value = type;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }

        public int SetEcountErp(DataTable dtsend, int sendYN)
        {
            int result = 0;
            foreach (DataRow row in dtsend.Rows)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SP_ECOUNT_SEND_UPDATE";
                cmd.Parameters.Add("@sendYN", SqlDbType.Int).Value = sendYN;
                cmd.Parameters.Add("@workday", SqlDbType.NVarChar).Value = row["ecworkday"].ToString();
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = row["ecuserID"].ToString().PadLeft(16, '0');
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result += ExecuteNonQuery(cmd);
            }
            return result;
        }
        public int SetBizmekaErp(DataTable dtsend, int sendYN)
        {
            int result = 0;
            foreach (DataRow row in dtsend.Rows)
            {
                if (!((bool)row["chk"]))
                    continue;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SP_ECOUNT_SEND_UPDATE";
                cmd.Parameters.Add("@sendYN", SqlDbType.Int).Value = sendYN;
                cmd.Parameters.Add("@workday", SqlDbType.NVarChar).Value = row["ecworkday"].ToString();
                cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = row["ecuserID"].ToString().PadLeft(16, '0');
                cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
                result += ExecuteNonQuery(cmd);
            }
            return result;
        }

        public int SetEcountErpDel(string workday, string userID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_ECOUNT_SEND_DELETE";
            cmd.Parameters.Add("@ecworkday", SqlDbType.NVarChar).Value = workday;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            return ExecuteNonQuery(cmd);
        }

        public int SetLinkDB(string ecountkey, int idtype, string ecountaddress)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKDB_ECOUNT_UPDATE";
            cmd.Parameters.Add("@ecountKey", SqlDbType.NVarChar).Value = ecountkey;
            cmd.Parameters.Add("@ecounttype", SqlDbType.Int).Value = idtype;
            cmd.Parameters.Add("@ecountaddress", SqlDbType.NVarChar).Value = ecountaddress;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            return ExecuteNonQuery(cmd);
        }
        public int SetLinkDBBizmeka(string ecountkey, int idtype, string ecountaddress,string companyID, string companyTaxID)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKDB_BIZMEKA_UPDATE";
            cmd.Parameters.Add("@ecountKey", SqlDbType.NVarChar).Value = ecountkey;
            cmd.Parameters.Add("@ecounttype", SqlDbType.Int).Value = idtype;
            cmd.Parameters.Add("@ecountaddress", SqlDbType.NVarChar).Value = ecountaddress;
            cmd.Parameters.Add("@companyID", SqlDbType.NVarChar).Value = companyID;
            cmd.Parameters.Add("@companyTaxID", SqlDbType.NVarChar).Value = companyTaxID;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            return ExecuteNonQuery(cmd);
        }
        public DataTable GetLinkDBEcount()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKDB_ECOUNT_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable GetLinkDBBizmeka()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_LINKDB_BIZMEKA_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #endregion  이카운트

        private DataTable SelectFoodResultSendOK(int placeCode, string sendDay, string userNumber)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FOODRESULT_SENDOK_API_KERI_SELECT";
            cmd.Parameters.Add("@placeCode", SqlDbType.Int).Value = placeCode;
            cmd.Parameters.Add("@sendDay", SqlDbType.NVarChar).Value = sendDay;
            cmd.Parameters.Add("@userNumber ", SqlDbType.NVarChar).Value = userNumber;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataSet SelectFoodResultMonthSendOK(string sendDay, string userNumber)
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FOODRESULT_SENDOK_MONTH_API_KERI_SELECT";
            //cmd.Parameters.Add("@placeCode", SqlDbType.Int).Value = placeCode;
            cmd.Parameters.Add("@sendDay", SqlDbType.NVarChar).Value = sendDay;
            cmd.Parameters.Add("@userNumber ", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@loginID", SqlDbType.NVarChar).Value = Global.LoginID;

            ds = ExecuteAdapterDs(cmd);
            return ds;
        }
        private int UpdateFoodResultSendOK(long foodresultID, bool sendOK)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_FOODRESULT_SENDOK_API_KERI_UPDATE";
            cmd.Parameters.Add("@foodresultID", SqlDbType.BigInt).Value = foodresultID;
            cmd.Parameters.Add("@sendOK", SqlDbType.Bit).Value = sendOK;

            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #region 전기연구원 교육출결
        
        public class EducAttnVO
        {
            public string educDt { get; set; }                   //교육일시(필수) yyyyMMdd
            public string educNm { get; set; }                   //교육명(필수)
            public string educSrtDt { get; set; }                   //교육시작일시(필수) yyyyMMddHHmmss
            public string educEndDt { get; set; }                   //교육종료일시(필수) yyyyMMddHHmmss
            public List<EducAttnItemVO> items { get; set; }  //개인별 참석현황
        }

        public class EducAttnItemVO
        {
            public string atdrnEmpno { get; set; }                   //원번 (필수)
            public string cmgDt { get; set; }                   // 체크일시 (필수)yyyyMMddHHmmss
            public string cardNo { get; set; }                   //출입증카드번호(필수)
            public string trmnlNo { get; set; }                   //단말기번호(필수)
            public string areaCd { get; set; }                 //지역코드(필수)  01:식대(창원) 02:식대(안산)
        }
        public DataSet SelectEducSend(string sendDay, int educationNo) //서버에서 자동으로 보낼때 사용
        {
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            if (!String.IsNullOrEmpty(sendDay))
            {
                cmd.CommandText = "SP_EDUCATION_API_KERI_SELECT";
                cmd.Parameters.Add("@sendDay", SqlDbType.DateTime).Value = Convert.ToDateTime(sendDay);
            }
            else
            {
                //클라이언트에서 수동으로 보낼때 사용
                cmd.CommandText = "SP_EDUCATION_NO_API_KERI_SELECT";
                cmd.Parameters.Add("@educationNo", SqlDbType.Int).Value = educationNo;
            }
            ds = ExecuteAdapterDs(cmd);
            return ds;
        }
        private int UpdateEducSendOK(int educationNo, bool sendOK)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_EDUCATION_SENDOK_API_KERI_UPDATE";
            cmd.Parameters.Add("@educationNo", SqlDbType.Int).Value = educationNo;
            cmd.Parameters.Add("@sendOK", SqlDbType.Bit).Value = sendOK;

            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion


        #region 한국형사정책연구원 출근퇴근
        public string AttendanceSend_KIC(DataRow row)
        {
            string json = "";
            
            //row를 api로 보내고 tb_worktemp_kic에 저장한다
            try
            {
                string method = "POST";
                if (row["attendance_id"] != DBNull.Value)
                {
                    method = "PUT";
                }
                if (method == "PUT")
                {
                    Attendance_Put attendance = new Attendance_Put();
                    attendance.attendance_id = Convert.ToInt32(row["attendance_id"].ToString());
                    attendance.clock_in_time = row["workintime"].ToString();
                    attendance.clock_out_time = row["workouttime"].ToString();
                    json = new JavaScriptSerializer().Serialize(attendance);
                }
                else
                {
                    Attendance_Post clockin = new Attendance_Post();
                    clockin.employee_number = row["userNumber"].ToString();
                    clockin.clock_in_time = row["workintime"].ToString();
                    clockin.clock_out_time = row["workouttime"].ToString();

                    json = new JavaScriptSerializer().Serialize(clockin);
                }
                

            }
            catch (Exception ex)
            {
                CommonUtill.LogFile("Attendance_KIC", "json생성 오류 " + ex.Message);
                //MessageBox.Show(" eduattend_KERI : " + ex.Message);
            }

            return json;
        }
        
        public DataTable SelectWorkTemp_KIC(string workDay, string userNumber)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_WORKTEMP_KIC_SELECT";
            cmd.Parameters.Add("@userNumber ", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@workDay", SqlDbType.NVarChar).Value = workDay;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int SaveWorkTempKIC(string workDay, string userNumber, string workinTime, string workoutTime, int attendance_id)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_WORKTEMP_KIC_SAVE";
            cmd.Parameters.Add("@userNumber ", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@workDay", SqlDbType.NVarChar).Value = workDay;
            cmd.Parameters.Add("@workinTime", SqlDbType.NVarChar).Value = workinTime;
            cmd.Parameters.Add("@workoutTime", SqlDbType.NVarChar).Value = workoutTime;
            cmd.Parameters.Add("@attendance_id", SqlDbType.Int).Value = attendance_id;

            int result = ExecuteNonQuery(cmd);
            return result;
        }
        
        #endregion

        #region 국민은행 이벤트 코드 저장
        public int InsertDeviceEventKB(int deviceID, int eventCode, int eventCount, string deviceDate, string userCompanyID, string userID, int userType, int setPermit
            , int auth_type, int edit_Type, byte[] rfID, int action_type, int init_type, int work_type, int workAuth_type)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICEEVENT_KB_INSERT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@eventCode", SqlDbType.Int).Value = eventCode;
            cmd.Parameters.Add("@eventCount", SqlDbType.Int).Value = eventCount;
            cmd.Parameters.Add("@deviceDate", SqlDbType.NVarChar).Value = deviceDate;
            cmd.Parameters.Add("@userCompanyID", SqlDbType.NVarChar).Value = userCompanyID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID == "" ? "" : userID.PadLeft(Define.USERID_SIZE, '0');
            cmd.Parameters.Add("@userType", SqlDbType.Int).Value = userType;
            cmd.Parameters.Add("@setPermit", SqlDbType.Int).Value = setPermit;
            cmd.Parameters.Add("@auth_type", SqlDbType.Int).Value = auth_type;
            cmd.Parameters.Add("@edit_Type", SqlDbType.Int).Value = edit_Type;
            cmd.Parameters.Add("@rfID", SqlDbType.VarBinary).Value = rfID;
            cmd.Parameters.Add("@action_type", SqlDbType.Int).Value = action_type;
            cmd.Parameters.Add("@init_type", SqlDbType.Int).Value = init_type;
            cmd.Parameters.Add("@work_type", SqlDbType.Int).Value = work_type;
            cmd.Parameters.Add("@workAuth_type", SqlDbType.Int).Value = workAuth_type;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;

            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion

        private int ApiRetryCount = 1;
        #region 국민은행 api
        public void SendDeviceKB(int deviceID, string deviceName, string deviceIP, string deviceMac, string bkdataPrcssStusDstcd)
        {
            //경영에 req 전송 
            string intfacID = "MDS75751R0";
            KBDeviceInfo info = new KBDeviceInfo();
            info.intfacID = intfacID;
            info.gurEntpDstcd = "3";
            info.fngprRecogMchtlID = deviceID.ToString().PadLeft(8, '0');
            info.fngprRecogMchtlSituCtnt = deviceName;
            info.iP = deviceIP;
            info.madrCtnt = deviceMac;// DisplayMac(deviceMac);
            info.bkdataPrcssStusDstcd = bkdataPrcssStusDstcd;
            info.sysLastPrcssYMS = DateTime.Now.ToString("yyyyMMddHHmmssfff000");

            string logfileName = "deviceKB";
            string json = KBDeviceInfoJson(info);

            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    SaveDeviceKB(info, "Y");
                    break;
                }
            }
            if (sresult != "성공")
            {
                SaveDeviceKB(info, "N");
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            SaveDeviceKB(info, "Y");
                            break;
                        }
                    }
                }
            }
        }
        public void SendDeviceReqKB(int deviceID, string bkdataPrcssStusDstcd,string fngprRecogMchtlSituCtnt,string sysLastPrcssYMS, string rspnsRsultDstcd,string trsmtErrCtnt)
        {
            //지문인증기 등록수정삭제 응답 sendYN=N인거 찾아서 경영으로 전송
            //DataTable dtDeviceReq = SelectDeviceReqKBByDeviceID(deviceID, bkdataPrcssStusDstcd, "N");
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string logfileName = "deviceKB";
            string intfacID = "MDS75751U0";

            //foreach (DataRow row in dtDeviceReq.Rows)
            //{
                KBDeviceInfoRes infoRes = new KBDeviceInfoRes();
                infoRes.intfacID = intfacID;// row["intfacID"].ToString();
                infoRes.gurEntpDstcd = "3";// row["gurEntpDstcd"].ToString(); //경비업체구분코드
                infoRes.fngprRecogMchtlID = deviceID.ToString().PadLeft(8, '0');//row["fngprRecogMchtlID"].ToString();
                infoRes.fngprRecogMchtlSituCtnt = fngprRecogMchtlSituCtnt;//row["fngprRecogMchtlSituCtnt"].ToString();//지문인식기기 위치내용
                infoRes.sysLastPrcssYMS = sysLastPrcssYMS;// row["sysLastPrcssYMS"].ToString();//시스템최종처리일시
                infoRes.rspnsRsultDstcd = rspnsRsultDstcd;//row["rspnsRsultDstcd"].ToString();//응답결과구분코드
                infoRes.trsmtErrCtnt = trsmtErrCtnt;//row["trsmtErrCtnt"].ToString();//에러내용
                infoRes.bkdataPrcssStusDstcd = bkdataPrcssStusDstcd;
                string json = KBDeviceInfoResJson(infoRes);
                string sresult = "";
                for (int i = 0; i < ApiRetryCount; i++)
                {
                    sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                    if (sresult == "성공")
                    {
                        UpdateDeviceReqKBSendYN(deviceID.ToString().PadLeft(8, '0'),bkdataPrcssStusDstcd, "Y");
                        break;
                    }
                }

            //}
                if (sresult != "성공")
                {
                    if (sresult == "outdata 없음")
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                            if (sresult == "성공")
                            {
                                UpdateDeviceReqKBSendYN(deviceID.ToString().PadLeft(8, '0'), bkdataPrcssStusDstcd, "Y");
                                break;
                            }
                        }
                    }
                }
        }
        //웹서버에서 넘어올때
        public void SendDeviceReqKB_Web(int deviceID, string bkdataPrcssStusDstcd)
        {
            //지문인증기 등록수정삭제 응답 sendYN=N인거 찾아서 경영으로 전송
            DataTable dtDeviceReq = SelectDeviceReqKBByDeviceID(deviceID, bkdataPrcssStusDstcd, "N");
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string logfileName = "deviceKB";
            string intfacID = "MDS75751U0";

            if( dtDeviceReq.Rows.Count>0)
            {
                KBDeviceInfoRes infoRes = new KBDeviceInfoRes();
                infoRes.intfacID = intfacID;// row["intfacID"].ToString();
                infoRes.gurEntpDstcd = "3";// row["gurEntpDstcd"].ToString(); //경비업체구분코드
                infoRes.fngprRecogMchtlID = deviceID.ToString().PadLeft(8, '0');//row["fngprRecogMchtlID"].ToString();
                infoRes.fngprRecogMchtlSituCtnt = dtDeviceReq.Rows[0]["fngprRecogMchtlSituCtnt"].ToString();//지문인식기기 위치내용
                infoRes.sysLastPrcssYMS = dtDeviceReq.Rows[0]["sysLastPrcssYMS"].ToString();//시스템최종처리일시
                infoRes.rspnsRsultDstcd = dtDeviceReq.Rows[0]["rspnsRsultDstcd"].ToString();//응답결과구분코드
                infoRes.trsmtErrCtnt = dtDeviceReq.Rows[0]["trsmtErrCtnt"].ToString();//에러내용
                infoRes.bkdataPrcssStusDstcd = bkdataPrcssStusDstcd;
                string json = KBDeviceInfoResJson(infoRes);
                string sresult = "";
                for (int i = 0; i < ApiRetryCount; i++)
                {
                    sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                    if (sresult == "성공")
                    {
                        UpdateDeviceReqKBSendYN(deviceID.ToString().PadLeft(8, '0'), bkdataPrcssStusDstcd, "Y");
                        break;
                    }
                }
                if (sresult != "성공")
                {
                    if (sresult == "outdata 없음")
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                            if (sresult == "성공")
                            {
                                UpdateDeviceReqKBSendYN(deviceID.ToString().PadLeft(8, '0'), bkdataPrcssStusDstcd, "Y");
                                break;
                            }
                        }
                    }
                }
            }
        }
        public void SendDeviceHealthCheck(string deviceID, string fngprRecogMchtlStusDstcd, string abnmlStusMsg)
        {
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string logfileName = "HealthCheck";
            //string abnmlStusMsg = "비인가단말기";
            KBDeviceHealthCheck info = new KBDeviceHealthCheck();
            info.intfacID = "MDS75751R3";
            info.fngprRecogMchtlID= deviceID;
            info.fngprRecogMchtlStusDstcd = fngprRecogMchtlStusDstcd;
            info.abnmlStusMsg = abnmlStusMsg;
            info.fngprRecogMchtlStusYMS = DateTime.Now.ToString("yyyyMMddHHmmss");
            string json = KBDeviceHealthCheckJson(info);
           string sresult = "";
           for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(info.intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    InsertHealthCheckReqKB(info,"Y");
                    break;
                }
            }
            if (sresult != "성공")
            {
                InsertHealthCheckReqKB(info,"N");
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(info.intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            InsertHealthCheckReqKB(info, "Y");
                            break;
                        }
                    }
                }
            }
        }
        public void SendUserKB(string empid, int deviceID, string empHanglFname, string bkdataPrcssStusDstcd,string deviceSendYN)
        {
            string intfacID = "MDS75751R1";
            string strdeviceID = deviceID.ToString().PadLeft(8,'0');
            KBUserInfo info = new KBUserInfo();
            info.intfacID = intfacID;
            info.empid = empid;
            info.fngprRecogMchtlID = strdeviceID;
            info.empHanglFname = empHanglFname;
            if (bkdataPrcssStusDstcd == "2") //수정은 없다. 무조건 등록으로..191122 이창훈
                bkdataPrcssStusDstcd = "1";
            info.bkdataPrcssStusDstcd = bkdataPrcssStusDstcd;
            info.sysLastPrcssYMS = DateTime.Now.ToString("yyyyMMddHHmmssfff000");

            string json = KBUserInfoJson(info);
            string logfileName = "UserKB";
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    SaveUserKB(info, "Y", deviceSendYN);
                    break;
                }
            }
            if (sresult != "성공")
            {
                SaveUserKB(info, "N", deviceSendYN);
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(info.intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            SaveUserKB(info, "Y", deviceSendYN);
                            break;
                        }
                    }
                }
            }
        }
        public void SendUserReqKB(string deviceID, string userNumber, string rspnsRsultDstcd,string bkdataPrcssStusDstcd,string trsmtErrCtnt="")
        {
            KBUserInfoRes info = new KBUserInfoRes();
            info.intfacID = "MDS75751U1";
            info.empid = userNumber;
            info.fngprRecogMchtlID = deviceID;
            info.sysLastPrcssYMS = DateTime.Now.ToString("yyyyMMddHHmmssfff000");
            info.rspnsRsultDstcd = rspnsRsultDstcd;// "2";//처리완료
            info.trsmtErrCtnt = trsmtErrCtnt;
            info.bkdataPrcssStusDstcd = bkdataPrcssStusDstcd;

            string json = KBUserInfoResJson(info);
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string logfileName = "UserKB";
            
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(info.intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    InsertUserReqKB(info, "Y");
                    break;
                }
            }
            if (sresult != "성공")
            {
                InsertUserReqKB(info, "N");
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(info.intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            InsertUserReqKB(info, "Y");
                            break;
                        }
                    }
                }
            }
        }
        public void SendFPReg(string deviceID, DIGET_KBEVENTCODE_USER_DETAIL userTemp)
        {
            KBFPRegEventInfo fpreg = new KBFPRegEventInfo();
            fpreg.intfacID = "MDS75751R5";
            fpreg.fngprRecogMchtlID = deviceID;
            fpreg.empid = userTemp.userNumber;
            fpreg.sysLastPrcssYMS = userTemp.dateTime.ToString("yyyyMMddHHmmssfff000");

            string json = KBKBFPRegEventInfoJson(fpreg);
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string logfileName = "FPReg";
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(fpreg.intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    InsertUserFPReqKB(fpreg, "Y");
                    break;
                }
            }
            if (sresult != "성공")
            {
                InsertUserFPReqKB(fpreg, "N");
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(fpreg.intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            InsertUserFPReqKB(fpreg, "Y");
                            break;
                        }
                    }
                }
            }
        }
        public void SendSetClearUserKB(string brncd,List<KBSetClearUserDetail> setclearUsers,string btchYn,string deviceSendYN, string batchDate)
        {
            string intfacID = "MDS75751R2";
            KBSetClearUser info = new KBSetClearUser();
            info.intfacID = intfacID;
            info.brncd = brncd;
            info.sysLastPrcssYMS = DateTime.Now.ToString("yyyyMMddHHmmssfff000");
            info.array1 = setclearUsers;
            info.btchYn = btchYn;
            
            string json = KBSetClearUserJson(info);
            string logfileName = "SetClearUserKB";
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    break;
                }
            }
            if (sresult == "outdata 없음")
            {
                for (int i = 0; i < 2; i++)
                {
                    sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                    if (sresult == "성공")
                    {
                        break;
                    }
                }
            }
            foreach (KBSetClearUserDetail temp in setclearUsers)
            {
                if (sresult == "성공")
                {
                    InsertSetClearUserKB(info,temp, "Y",deviceSendYN,batchDate);
                }
                else
                {
                    InsertSetClearUserKB(info,temp, "N",deviceSendYN,batchDate);
                }
            }
        }
        public void SendSetClearUserReqKB(string brncd, string telgmDmndYMS, List<KBSetClearUserDetail> setclearUsers, string rspnsRsultDstcd, string trsmtErrCtnt = "")
        {
            string intfacID = "MDS75751U2";
            string ymd = DateTime.Now.ToString("yyyyMMddHHmmssfff000");
            KBSetClearUserRes info = new KBSetClearUserRes();
            info.intfacID = intfacID;
            info.brncd = brncd;
            info.telgmDmndYMS = (string.IsNullOrEmpty(telgmDmndYMS)?ymd.Substring(0,14):telgmDmndYMS);
            info.array1 = setclearUsers;
            info.sysLastPrcssYMS = ymd;
            info.rspnsRsultDstcd = rspnsRsultDstcd;//2처리완료 3실패
            info.trsmtErrCtnt = trsmtErrCtnt;
            string json = KBSetClearUserResJson(info);
            string logfileName = "SetClearUserKB";
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    break;
                }
            }
            if (sresult == "outdata 없음")
            {
                for (int i = 0; i < 2; i++)
                {
                    sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                    if (sresult == "성공")
                    {
                        break;
                    }
                }
            }
            info.telgmDmndYMS =  telgmDmndYMS;//sp에는 ''를 넣어야함 191212

            foreach (KBSetClearUserDetail temp in setclearUsers)
            {
                if (sresult == "성공")
                {
                    InsertSetClearUserReqKB(info,temp, "Y");
                }
                else
                {
                    InsertSetClearUserReqKB(info,temp, "N");
                }
            }
        }
        public void SendSetClearGroupKB(string brncd, string empid, string gurStngRevocDstcd, string gurStngRevocYMS)
        {
            //부점 경비 세팅해제 일시등록
            string intfacID = "MDS75751R4";
            KBSetClearGroup info = new KBSetClearGroup();
            info.intfacID = intfacID;
            info.brncd = brncd;
            info.empid = empid;
            info.gurStngRevocDstcd = gurStngRevocDstcd;
            info.gurStngRevocYMS = gurStngRevocYMS;
            info.gurEntpDstcd = "3";//
            string json = KBSetClearGroupJson(info);
            string logfileName = "SetClearGroupKB";
            string xmlFile = AppDomain.CurrentDomain.BaseDirectory + "\\req.xml";            
            string sresult = "";
            for (int i = 0; i < ApiRetryCount; i++)
            {
                sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                if (sresult == "성공")
                {
                    InsertSetClearGroupReqKB(info, "Y");
                    break;
                }
            }
            if (sresult != "성공")
            {
                InsertSetClearGroupReqKB(info, "N");
                if (sresult == "outdata 없음")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        sresult = KBAPI(intfacID, json, logfileName, xmlFile);
                        if (sresult == "성공")
                        {
                            InsertSetClearGroupReqKB(info, "Y");
                            break;
                        }
                    }
                }
            }
        }
        public string CreateXML(string json,string intfacID)
        {
            string StndGuIdNo = "KBO" + intfacID + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "003" + "001";
            XmlDocument xml = new XmlDocument();
            XmlElement root = xml.CreateElement("KB-Message");
            xml.AppendChild(root);

            XmlElement Header = xml.CreateElement("Header");
            Header.SetAttribute("StndCicsTrncd", "");
            Header.SetAttribute("StndIntnlStndTelgmLen","");
            Header.SetAttribute("StndTranBaseYmd", DateTime.Now.ToString("yyyyMMdd"));
            Header.SetAttribute("StndGuIdNo", StndGuIdNo);
            root.AppendChild(Header);

            XmlElement common = xml.CreateElement("Common");
            root.AppendChild(common);

            XmlElement TranInfo = xml.CreateElement("TranInfo");
            Header.SetAttribute("StndIntnlStndTelgmLen", "");
            TranInfo.SetAttribute("StndTranBaseYmd", DateTime.Now.ToString("yyyyMMdd"));
            common.AppendChild(TranInfo);

            XmlElement Individual = xml.CreateElement("Individual");
            root.AppendChild(Individual);

            XmlElement OutForms = xml.CreateElement("OutForms");
            Individual.AppendChild(OutForms);

            XmlElement OutData = xml.CreateElement("OutData");
            Individual.AppendChild(OutData);

            XmlElement OutData2 = xml.CreateElement("OutData");
            OutData2.InnerText = json;
            OutData.AppendChild(OutData2);

            //textBox1.Text = xml.OuterXml;

            XmlDeclaration xmldecl;
            xmldecl = xml.CreateXmlDeclaration("1.0", "euc-kr", null);

            root = xml.DocumentElement;
            xml.InsertBefore(xmldecl, root);
            string file = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\" + "deviceInfoXML" + "_" + DateTime.Now.ToString("yyyyMMdd") + ".xml";
            xml.Save(file);

            return xml.ToString();
        }
        public string GetXML(string json, string intfacID, string xmlFile, string logfileName, string StndGuIdNoTemp3, bool bascpUse)
        {
            string newValue = string.Empty;
            XmlDocument xmlDoc = new XmlDocument();
            CommonUtill.LogFile(logfileName, json);

            xmlDoc.Load(xmlFile);
            
            DateTime now = DateTime.Now;
            string StndGuIdNo = "KB0" + intfacID + DateTime.Now.ToString("yyyyMMddHHmmssfff") + StndGuIdNoTemp3 + "001";//191127테스트시 903이면 암호화 할것,"003"은 암호화 안함
            XmlNode node = xmlDoc.SelectSingleNode("KB-Message/Header");
            node.Attributes["StndTranBaseYmd"].Value = now.ToString("yyyyMMdd");
            node.Attributes["StndGuIdNo"].Value = StndGuIdNo;
            node = xmlDoc.SelectSingleNode("KB-Message/Common/TranInfo");
            node.Attributes["StndTelgmRecvTranCd"].Value = intfacID;
            node.Attributes["StndScrenNo"].Value = intfacID.Substring(0, 8) + "000";
            //node.Attributes["StndTranSerno"].Value = "1628151" + "00030";     //국민은행 담당자가 바끼면 바낄 수 있어서 XML에서 불러온 값으로 씀
            node = xmlDoc.SelectSingleNode("KB-Message/Common/ChnlInfo");
            //node.Attributes["StndTranBrncd"].Value = "1308";                  //국민은행 담당자가 바끼면 바낄 수 있어서 XML에서 불러온 값으로 씀
            //node.Attributes["StndUserEmpid"].Value = "1628151";               //국민은행 담당자가 바끼면 바낄 수 있어서 XML에서 불러온 값으로 씀
            node = xmlDoc.SelectSingleNode("KB-Message/Common/InMsgInfo");
            node.Attributes["StndInptMsgWritYms"].Value = now.ToString("yyyyMMddHHmmssfff000");

            Encoding euckr = Encoding.GetEncoding(51949);
                

            if (bascpUse)
            {
                int bEncLen = 50000;// 20 * (xml.Length / 16 + 1) + 4;
                byte[] bEnc = new byte[bEncLen];

                //json 암호화
                StringBuilder strIniRead = new StringBuilder(Int16.MaxValue);
                CommonUtill.GetPrivateProfileString("KBURL", "BASCP_INI", ""
                            , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");

                if (String.IsNullOrEmpty(strIniRead.ToString()))
                {
                    CommonUtill.WritePrivateProfileString("KBURL", "BASCP_INI", "C:\\BASCP_32\\scpdb_agent.ini", AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");
                    strIniRead.Append("C:\\BASCP_32\\scpdb_agent.ini");
                }
                string iniFilePath = strIniRead.ToString();
                int ret = ScpApiSample2.SCP_EncB64(iniFilePath, "KEY1", json, Encoding.Default.GetByteCount(json), bEnc, ref bEncLen, bEncLen);
                if (ret != 0)
                {
                    CommonUtill.LogFile(logfileName, "요청 암호화 실패 " + ret);

                    return "";
                }
                string sEnc = Encoding.Default.GetString(bEnc, 0, bEncLen);
                node = xmlDoc.SelectSingleNode("KB-Message/Individual/InData");
#if!개발
                string encjson = HttpUtility.UrlEncode(sEnc, euckr);
                node.Attributes["data"].Value = encjson;// 191127에만 euckr
#else
                node.Attributes["data"].Value = sEnc;
#endif
            }

            else
            {
                node = xmlDoc.SelectSingleNode("KB-Message/Individual/InData");
                // node.Attributes["data"].Value = json;// sEnc;
                string encjson = HttpUtility.UrlEncode(HttpUtility.UrlEncode(json, euckr), euckr);
                node.Attributes["data"].Value = encjson;// 191127에만 euckr
                //CommonUtill.LogFile(logfileName, "json encoding : " + encjson);
            }

            //xmlDoc.Save(xmlFile);
            return xmlDoc.OuterXml;

        }
        #region json
        public string KBDeviceHealthCheckJson(KBDeviceHealthCheck info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBDeviceInfoJson(KBDeviceInfo info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBDeviceInfoResJson(KBDeviceInfoRes info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBUserInfoJson(KBUserInfo info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBUserInfoResJson(KBUserInfoRes info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBKBFPRegEventInfoJson(KBFPRegEventInfo info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBSetClearUserJson(KBSetClearUser info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBSetClearUserResJson(KBSetClearUserRes info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        public string KBSetClearGroupJson(KBSetClearGroup info)
        {
            var json = new JavaScriptSerializer().Serialize(info);
            return json.ToString();
        }
        #endregion
        public string KBAPI(string intfacID, string json, string logfileName, string xmlFile)
        {
            string swebaddr = "";
            string returnmsg = "성공";
            int ret = -1;
            string StndGuIdNoTemp3 = "003";
            bool bascpUse = false;

            StringBuilder strIniRead = new StringBuilder(Int16.MaxValue);
            CommonUtill.GetPrivateProfileString("KBURL", "BASCP_USE", ""
                        , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");

            if (String.IsNullOrEmpty(strIniRead.ToString()))
            {
                CommonUtill.WritePrivateProfileString("KBURL", "BASCP_USE", "Y", AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");
                strIniRead.Append("Y");
            }
            if(strIniRead.ToString()=="Y")
            {
                StndGuIdNoTemp3 = "003";// "903";
                bascpUse = true;
            }
            string iniFilePath = "C:\\BASCP_32\\scpdb_agent.ini";//AppDomain.CurrentDomain.BaseDirectory + "\\scpdb_agent.ini";
            strIniRead = new StringBuilder(Int16.MaxValue);
            CommonUtill.GetPrivateProfileString("KBURL", "BASCP_INI", ""
                        , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");

            if (String.IsNullOrEmpty(strIniRead.ToString()))
            {
                CommonUtill.WritePrivateProfileString("KBURL", "BASCP_INI", "C:\\BASCP_32\\scpdb_agent.ini", AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");
                strIniRead.Append("C:\\BASCP_32\\scpdb_agent.ini");
            }
            iniFilePath = strIniRead.ToString();
            try
            {
                XmlDocument xmlDoc = new XmlDocument();

                //xmlDoc.Load(@"D:\Etc\KTTelecop Integrated Management\foo1.xml");
                //string xml = xmlDoc.OuterXml;
                string xml = GetXML(json, intfacID, xmlFile, logfileName, StndGuIdNoTemp3, bascpUse);
                if (string.IsNullOrEmpty(xml))
                {
                    returnmsg = "xml 없음";
                    CommonUtill.LogFile(logfileName, returnmsg);
                    return returnmsg;
                }


                CommonUtill.GetPrivateProfileString("KBURL", "URL", ""
                        , strIniRead, strIniRead.Capacity, AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");

                if (String.IsNullOrEmpty(strIniRead.ToString()))
                {
                    CommonUtill.WritePrivateProfileString("KBURL", "URL", "http://172.17.173.21:1180/ksa.web/nGiant?q=", AppDomain.CurrentDomain.BaseDirectory + @"\Config\config.ini");
                    strIniRead.Append("http://172.17.173.21:1180/ksa.web/nGiant?q=");
                }
#if 개발
                {
                    swebaddr = strIniRead.ToString() + CommonUtill.euckr(xml);
                }
#else
                {
                    swebaddr = strIniRead.ToString() + xml;
                }
#endif

                //if (intfacID == "MDS75751R4")
                //{
                //    CommonUtill.LogFile(logfileName, xml);
                //}
                Encoding euckr = Encoding.GetEncoding(51949);

                Uri myUri = new Uri(swebaddr);
                //WebRequest myWebRequest = HttpWebRequest.Create(myUri);
                WebRequest myWebRequest = HttpWebRequest.Create(swebaddr);

                CommonUtill.LogFile(logfileName, "create");

                HttpWebRequest myHttpWebRequest = (HttpWebRequest)myWebRequest;
                //if (bascpUse)
                //{
                //    myHttpWebRequest.ContentType = "text/xml;encoding='euc-kr'";
                //}
                //else
                //{
                    myHttpWebRequest.ContentType = "text/xml;";// encoding='euc-kr'";
                //}
                //myHttpWebRequest.ContentType = "application/x-www-form-urlencoded; charset=euc-kr";
                myHttpWebRequest.Accept = "application/xml";
                myHttpWebRequest.Method = "POST";

                WebResponse myWebResponse = myWebRequest.GetResponse();
                var result = "";
#if 개발
                {
                    using (var streamReader = new StreamReader(myWebResponse.GetResponseStream(), euckr))
                    {
                        result = streamReader.ReadToEnd();
                    }
                }
#else
                {
                    using (var streamReader = new StreamReader(myWebResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();
                    }
                }
#endif
                myWebResponse.Close();

                //string outdata = "qR3hJjvOLnLszTf5L5wQil6DAjnwCniNU1jDiK6XH5jl+/1zGE5t99LGlDsxc6rGXqBbhI0gferm6mY8OjIBSQ==";
                xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(result);
                //xmlDoc.Load("D:\\deviceKB_20191030.xml");

                XmlNode node = xmlDoc.SelectSingleNode("KB-Message/Individual/OutData/OutData");
                string outdata = "";
                try
                {
                    if (node == null)
                    {
                        CommonUtill.LogFile(logfileName, "응답 " + result.ToString());
                        CommonUtill.LogFile(logfileName, "KB-Message/Individual/OutData/OutData 없음");
                        return "outdata 없음";
                    }
                    outdata = node.InnerText;
                    
                }
                catch(Exception ex)
                {

                }
                if (String.IsNullOrEmpty(outdata))
                {
                    CommonUtill.LogFile(logfileName, "outdata 없음");
                    return "outdata 없음";
                }
                int bDecLen = 10000;// 20 * (xml.Length / 16 + 1) + 4;
                byte[] bDec = new byte[bDecLen];
                string sDec="";
//#if BASCP
                if (bascpUse)
                {
                    ////json 암호화
                    ret = ScpApiSample2.SCP_DecB64(iniFilePath, "KEY1", outdata, Encoding.Default.GetByteCount(outdata), bDec, ref bDecLen, bDecLen);
                    if (ret != 0)
                    {
                        CommonUtill.LogFile(logfileName, "응답 복호화 실패 " + ret + "/" + outdata);
                        return "응답 복호화 실패";
                    }
                    sDec = Encoding.Default.GetString(bDec, 0, bDecLen);
                }
                //#else
                else
                {
                    //sDec = outdata;
                    
                    sDec = HttpUtility.UrlDecode( outdata,euckr) ;
                }
//#endif
                CommonUtill.LogFile(logfileName, "응답 json : " + sDec);

                var deserializer = new JavaScriptSerializer();
                KBRes info = deserializer.Deserialize<KBRes>(sDec);
                //CommonUtill.LogFile(logfileName, "응답 " + info.rspnsCd + "/" + info.rspnsCtnt);
                //programbiz.ServerLogInsert(0, "응답 ", info.rspnsCd + "/" + info.rspnsCtnt);
            }
            catch (WebException wex)
            {
                CommonUtill.LogFile(logfileName, "실패1 : " +  wex.Message);
            }
            catch (Exception ex)
            {
                CommonUtill.LogFile(logfileName, "실패2 : " +  ex.Message);
                returnmsg = "실패 : " + ex.Message;
                //return;
            }
            return returnmsg;
        }
        #endregion
        #region 국민은행sp
        #region 지문인증기 sp
        public DataTable SelectDeviceClientKB(string brncd)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_CLIENT_KB_SELECT";
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectDeviceIDMACIPCheckKB(string fngprRecogMchtlID, string iP, string madrCtnt)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_ID_MAC_IP_CHECK_KB_SELECT";
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = fngprRecogMchtlID;
            cmd.Parameters.Add("@ip", SqlDbType.NVarChar).Value = iP;
            cmd.Parameters.Add("@madrCtnt", SqlDbType.NVarChar).Value = madrCtnt;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int SaveDeviceKB(KBDeviceInfo info, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_KB_SAVE";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@gurEntpDstcd", SqlDbType.NChar).Value = info.gurEntpDstcd;
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = info.fngprRecogMchtlID;
            cmd.Parameters.Add("@fngprRecogMchtlSituCtnt", SqlDbType.NVarChar).Value = info.fngprRecogMchtlSituCtnt;
            cmd.Parameters.Add("@ip", SqlDbType.NVarChar).Value = info.iP;
            cmd.Parameters.Add("@madrCtnt", SqlDbType.NVarChar).Value = info.madrCtnt;
            cmd.Parameters.Add("@bkdataPrcssStusDstcd", SqlDbType.NChar).Value = info.bkdataPrcssStusDstcd;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@regUser", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateDeviceKBSendYN(long seq, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_KB_SENDYN_UPDATE";
            cmd.Parameters.Add("@seq", SqlDbType.BigInt).Value = seq;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateDeviceReqKBSendYN(string fngprRecogMchtlID, string bkdataPrcssStusDstcd,string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_REQ_KB_SENDYN_UPDATE";
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = fngprRecogMchtlID;
            cmd.Parameters.Add("@bkdataPrcssStusDstcd", SqlDbType.NChar).Value = bkdataPrcssStusDstcd;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion
        #region 사용자관리 sp
        public DataTable SelectUserTimerKB(int deviceID, string userNumber)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_TIMER_KB_SELECT";
            cmd.Parameters.Add("@deviceID ", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = userNumber;//""이면 장치의 모든 사용자에 대해서 select 해준다
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int UpdateDeviceStatusEventCodeKB(int deviceID, int isConnected, int eventCode )
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICESTATUS_EVENTCODE_KB_UPDATE";
            cmd.Parameters.Add("@deviceID ", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@isConnected", SqlDbType.Int).Value = isConnected;
            cmd.Parameters.Add("@eventCode", SqlDbType.Int).Value = eventCode;
            cmd.Parameters.Add("@regUserID", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectUserNumberUserIDKB(string userNumber, string userID)
        {
            /// userNumber로 userID 따기
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERNUMBER_USERID_KB_SELECT";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public string SelectUserID_UserNumber_Brncd_KB(string userNumber, string brncd)
        {
            string userID = "";
            /// userNumber로 userID 따기
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USERID_USERNUMBER_BRNCD_KB_SELECT";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;
            dt = ExecuteAdapterDt(cmd);
            if(dt!=null && dt.Rows.Count>0)
            {
                userID = dt.Rows[0]["userID"].ToString();
            }
            return userID;
        }
        public int UpdateUserDeviceSendYNKB(int deviceID, string userID, string bkdataPrcssStusDstcd, string deviceSendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_DEVICESENDYN_KB_UPDATE";
            cmd.Parameters.Add("@deviceID ", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@userID", SqlDbType.NVarChar).Value = userID;
            cmd.Parameters.Add("@bkdataPrcssStusDstcd", SqlDbType.NChar).Value = bkdataPrcssStusDstcd;
            cmd.Parameters.Add("@deviceSendYN", SqlDbType.NChar).Value = deviceSendYN;
            cmd.Parameters.Add("@regUserID", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int SaveUserKB(KBUserInfo info, string sendYN, string deviceSendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_KB_SAVE";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = info.empid;
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = info.fngprRecogMchtlID;
            cmd.Parameters.Add("@empHanglFname", SqlDbType.NVarChar).Value = info.empHanglFname;
            cmd.Parameters.Add("@bkdataPrcssStusDstcd", SqlDbType.NChar).Value = info.bkdataPrcssStusDstcd;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@deviceSendYN", SqlDbType.NChar).Value = deviceSendYN;
            cmd.Parameters.Add("@regUser", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectUserClientKB( string brncd)
        {
            /// 부점선택 시 직원 조회 화면 그리드에서 사용
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_CLINET_KB_SELECT";
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int InsertUserReqKB(KBUserInfoRes info,string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_REQ_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = info.empid;
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = info.fngprRecogMchtlID;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS;
            cmd.Parameters.Add("@rspnsRsultDstcd", SqlDbType.NChar).Value = info.rspnsRsultDstcd;
            cmd.Parameters.Add("@trsmtErrCtnt", SqlDbType.NVarChar).Value = info.trsmtErrCtnt;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectSetClearUserClientKB(string brncd,string setclear )
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_CLIENT_KB_SELECT";
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;
            cmd.Parameters.Add("@setclear", SqlDbType.NChar).Value = setclear;//0 해제 1경계
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #endregion
        #region 세팅해제가능직원
        public int InsertSetClearUserKB(KBSetClearUser info, KBSetClearUserDetail user,string sendYN,string deviceSendYN,string batchDate)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = info.brncd;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = user.empid;
            cmd.Parameters.Add("@deviceSetYN", SqlDbType.NChar).Value = user.gurStngRevocDstcd=="1"?"Y":"N";
            cmd.Parameters.Add("@deviceClearYN", SqlDbType.NChar).Value = user.gurStngRevocDstcd == "1" ? "N" : "Y";
            cmd.Parameters.Add("@btchYn", SqlDbType.NChar).Value = info.btchYn;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@deviceSendYN", SqlDbType.NChar).Value = deviceSendYN;
            cmd.Parameters.Add("@batchDate", SqlDbType.NVarChar).Value = batchDate;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateSetClearUserKB(int deviceID, string empid, string deviceSetYN, string deviceClearYN, string deviceSendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_KB_UPDATE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = empid;
            cmd.Parameters.Add("@deviceSetYN", SqlDbType.NChar).Value = deviceSetYN;
            cmd.Parameters.Add("@deviceClearYN", SqlDbType.NChar).Value = deviceClearYN;
            cmd.Parameters.Add("@deviceSendYN", SqlDbType.NChar).Value = deviceSendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int InsertSetClearUserReqKB(KBSetClearUserRes info, KBSetClearUserDetail user, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_REQ_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = info.brncd;
            cmd.Parameters.Add("@telgmDmndYMS", SqlDbType.NVarChar).Value = info.telgmDmndYMS;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = user.empid;
            cmd.Parameters.Add("@gurStngRevocDstcd", SqlDbType.NChar).Value = user.gurStngRevocDstcd;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS; 
            cmd.Parameters.Add("@rspnsRsultDstcd", SqlDbType.NChar).Value = info.rspnsRsultDstcd;
            cmd.Parameters.Add("@trsmtErrCtnt", SqlDbType.NVarChar).Value = info.trsmtErrCtnt;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public int UpdateSetClearUserReqKBSendYN(long seq, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_REQ_KB_SENDYN_UPDATE";
            cmd.Parameters.Add("@seq", SqlDbType.BigInt).Value = seq;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectSetClearUserTimerKB()
        {
            //temp(경영)에 있는 데이터 가져와서 내려줌
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_TIMER_KB_SELECT";

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectSetClearUserBrnKB(string brnCD)
        {
            //클라이언트에서 전송
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_BRN_KB_SELECT";
            cmd.Parameters.Add("@brnCD", SqlDbType.NVarChar).Value = brnCD;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectSetClearUserDeviceKB(int deviceID)
        {
            //서버에서 경/해제 올라올때 경해제 권한 사용자 select
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_DEVICE_KB_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectSetClearUserMaxBatchDateKB(int deviceID)
        {
            //서버에서 경/해제 올라올때 경해제 권한 사용자 select
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_USER_MAX_BATCHDATE_KB_SELECT ";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #endregion
        public DataTable SelectDeviceReqKBByDeviceID(int deviceID, string bkdataPrcssStusDstcd, string sendYN)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_REQ_KB_DEVICEID_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@bkdataPrcssStusDstcd", SqlDbType.NChar).Value = bkdataPrcssStusDstcd;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int InsertUserFPReqKB(KBFPRegEventInfo info, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_FP_REQ_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = info.fngprRecogMchtlID;
            cmd.Parameters.Add("@empID", SqlDbType.NVarChar).Value = info.empid;
            cmd.Parameters.Add("@sysLastPrcssYMS", SqlDbType.NVarChar).Value = info.sysLastPrcssYMS;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);

            return result;//seq;
        }
        public int DeleteTempGurStupRevocKB()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_TEMP_GUR_STUP_REVOC_KB_DELETE";
            int result = ExecuteNonQuery(cmd);

            return result;//seq;
        }
        #region healthCheck
        public DataTable SelectDeviceHealthCheck(int deviceID, string deviceMac, string deviceIP)
        {
            //ds_changeport_req가 올때 끊어야 되는지 헬스체크를 보내야 되는지 판단해서 보내줌
            //db에 deviceID가 없으면 HealthCheck 안보냄
            //checkcode 1:정상 2. 무시 3:비인가/ 상태구분코드,비정상상태메세지
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICE_HEALTHCHECK_KB_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@deviceMac", SqlDbType.NVarChar).Value = deviceMac;
            cmd.Parameters.Add("@deviceIP", SqlDbType.NVarChar).Value = deviceIP;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectHealthCheckChange()
        {
            //서버에서 타이머 돌면서 상태변경된것 조회
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_HEALTHCHECK_CHANGE_KB_SELECT";

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int InsertHealthCheckSettingKB(int pollingInterval, int intervalCount)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_HEALTHCHECK_SETTING_KB_INSERT";
            cmd.Parameters.Add("@pollingInterval", SqlDbType.Int).Value = pollingInterval;
            cmd.Parameters.Add("@intervalCount", SqlDbType.Int).Value = intervalCount;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);

            return result;
        }
        public DataTable SelectHealthCheckSettingKB()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_HEALTHCHECK_SETTING_KB_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public int InsertHealthCheckReqKB(KBDeviceHealthCheck info, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_HEALTHCHECK_REQ_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@fngprRecogMchtlID", SqlDbType.NVarChar).Value = info.fngprRecogMchtlID;
            cmd.Parameters.Add("@fngprRecogMchtlStusDstcd", SqlDbType.NVarChar).Value = info.fngprRecogMchtlStusDstcd;
            cmd.Parameters.Add("@abnmlStusMsg", SqlDbType.NVarChar).Value = info.abnmlStusMsg;
            cmd.Parameters.Add("@fngprRecogMchtlStusYMS", SqlDbType.NVarChar).Value = info.fngprRecogMchtlStusYMS;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            //cmd.Parameters.Add("@outseq", SqlDbType.BigInt).Direction = ParameterDirection.Output;
            int result = ExecuteNonQuery(cmd);
            //long seq = Convert.ToInt64(cmd.Parameters["@outseq"].Value);

            return result;//seq;
        }
        public int UpdateHealthCheckReqKBSendYN(long seq, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_HEALTHCHECK_REQ_KB_SENDYN_UPDATE";
            cmd.Parameters.Add("@seq", SqlDbType.BigInt).Value = seq;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion
        public int InsertSetClearGroupReqKB(KBSetClearGroup info, string sendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_GROUP_REQ_KB_INSERT";
            cmd.Parameters.Add("@intfacID", SqlDbType.NVarChar).Value = info.intfacID;
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = info.brncd;
            cmd.Parameters.Add("@empid", SqlDbType.NVarChar).Value = info.empid;
            cmd.Parameters.Add("@gurStngRevocDstcd", SqlDbType.NChar).Value = info.gurStngRevocDstcd;
            cmd.Parameters.Add("@gurStngRevocYMS", SqlDbType.NVarChar).Value = info.gurStngRevocYMS;
            cmd.Parameters.Add("@sendYN", SqlDbType.NChar).Value = sendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        public DataTable SelectUserBrnKB(string userNumber, string brncd)
        {
            /// 부점에 해당하는 deviceID, deviceModel, userID,cms_user_send 보내줌
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_USER_BRN_KB_SELECT";
            cmd.Parameters.Add("@userNumber", SqlDbType.NVarChar).Value = userNumber;
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #region 부점관리
        public DataTable SelectDeviceGroupSearchKB(string search)
        {
            //부점 검색 시 화면
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICEGROUP_SEARCH_KB_SELECT";
            cmd.Parameters.Add("@search", SqlDbType.NVarChar).Value = search;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectDeviceGroupBrnCDKB(string brncd)
        {
            //부점 검색 시 화면
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_DEVICEGROUP_BRNCD_KB_SELECT";
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectGroupClearTime()
        {
            //deviceSendYN이 N인것만 select
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GROUP_CLEARTIME_KB_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectBranchMasterInfo()
        {
            //장비 아이디로 정렬 후에 셀렉트
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_BRN_MASTER_EXCEPT_SELECT";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectBranchMasterInfoDIFF()
        {
            //장비 아이디로 정렬 후에 셀렉트
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_BRN_MASTER_EXCEPT_SELECT_DIFFERENCE";
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SetBranchMasterInfoComplete(int deviceid, int userid)
        {
            //장비 아이디로 정렬 후에 셀렉트
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_BRN_MASTER_EXCEPT_SET_COMPLETE";
            cmd.Parameters.Add("@deviceid", SqlDbType.Int).Value = deviceid;
            cmd.Parameters.Add("@EMPID", SqlDbType.Int).Value = userid;
            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectBrnClientKB(string brncd)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_BRN_CLIENT_KB_SELECT";
            cmd.Parameters.Add("@brncd", SqlDbType.NVarChar).Value = brncd;

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        public DataTable SelectSetClearGroupSendKB(int deviceID, string setclear)
        {
            //전체부점이 모두 세팅/해제 되어있으면 1, 안되어 있으면 row 없음
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_SET_CLEAR_GROUP_SEND_KB_SELECT";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@setclear", SqlDbType.NChar).Value = setclear;//0 해제 1경계

            dt = ExecuteAdapterDt(cmd);
            return dt;
        }
        #endregion
        public int UpdateGroupDeviceSendYNKB(int deviceID, string deviceSendYN)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SP_GROUP_DEVICESENDYN_KB_UPDATE";
            cmd.Parameters.Add("@deviceID", SqlDbType.Int).Value = deviceID;
            cmd.Parameters.Add("@deviceSendYN", SqlDbType.NChar).Value = deviceSendYN;
            cmd.Parameters.Add("@reguserid", SqlDbType.NVarChar).Value = Global.LoginID;
            int result = ExecuteNonQuery(cmd);
            return result;
        }
        #endregion

        #region 국민은행 엑셀 암/복호화
        /// <summary>
        /// DAC방식의 파일 암호화 함수 샘플
        /// </summary>
        /// <param name="keyFileName">키파일 이름(경로포함) </param>
        /// <param name="pId">권한을 구분 적용하는 그룹ID 개인ID도 가능</param>
        /// <param name="srcPath">원본파일 이름(경로포함) 암호화 문서</param>
        /// <param name="destPath">복호화한 파일 이름(경로포함) 복호화 문서</param>
        /// <returns></returns>
        public bool DSEecFileDAC(string keyFileName, string pId, string srcPath, string destPath)
        {

            int iResult = -1;


            bool bResult = false;
   
           
            try
            {

                DSAPILib.SCSL DSApi = new DSAPILib.SCSL();
                DSApi.SettingPathForProperty("c:\\Softcamp\\02_Module\\02_ServiceLinker\\DSServiceLinker.ini");

                DSApi.DSAddUserDAC("SECURITYDOMAIN", "111000000", 0, 0, 0);
                iResult = DSApi.DSEncFileDACV2("c:\\Softcamp\\04_KeyFile\\keyDAC_SVR0.sc", "SECURITYDOMAIN", srcPath, destPath, 1);//DAC암호화
                //결과값 0:성공 0이외의 수는 실패로 간주


                if (iResult == 0) { bResult = true; }
                else { bResult = false; }

            }
            catch (Exception ex)
            {
                //에러처리 각 사이트에 맞게 처리
                throw ex;
            }
            return bResult;
        }
        /// <summary>
        /// DAC방식의 파일 복호화 함수 샘플
        /// </summary>
        /// <param name="keyFileName">키파일 이름(경로포함) </param>
        /// <param name="pId">권한을 구분 적용하는 그룹ID 개인ID도 가능</param>
        /// <param name="srcPath">원본파일 이름(경로포함) 암호화 문서</param>
        /// <param name="destPath">복호화한 파일 이름(경로포함) 복호화 문서</param>
        /// <returns></returns>
        public bool DSDecFileDAC(string keyFileName, string pId, string srcPath, string destPath)
        {

            int iResult = -1;
            bool bResult = false;




            DSAPILib.SCSL DSApi = new DSAPILib.SCSL();
            try
            {
                DSApi.SettingPathForProperty("c:\\Softcamp\\02_Module\\02_ServiceLinker\\DSServiceLinker.ini");

                iResult = DSApi.DSDecFileDAC("c:\\Softcamp\\04_KeyFile\\keyDAC_SVR0.sc", "SECURITYDOMAIN", srcPath, destPath);


            }

            catch (Exception ex)
            {
                //에러처리 각 사이트에 맞게 처리
                throw ex;
            }

            return bResult;
        }

        #endregion
        #region display mac
        public static string DisplayMac(string dmac)
        {
            if (string.IsNullOrEmpty(dmac))
                return dmac;

            string mac = string.Empty;
            string[] bmac = new string[6];

            for (int i = 0; i < dmac.Length / 2; i++)
                bmac[i] = dmac.Substring(i * 2, 2);

            mac = string.Join(":", bmac);
            return mac;
        }
        #endregion
    }
    
    #region 국민은행 json
    public class KBSetClearGroup//부점경비세팅해제일시등록(통합->경영)
    {
        public string intfacID { get; set; }
        public string brncd { get; set; }
        public string empid { get; set; }
        public string gurStngRevocDstcd { get; set; }
        public string gurStngRevocYMS { get; set; }
        public string gurEntpDstcd { get; set; }

    }
    public class KBFPRegEventInfo//등록직원 지문등록 요청(통합->경영)
    {
        public string intfacID { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string empid { get; set; }
        public string sysLastPrcssYMS { get; set; }
    }
    public class KBDeviceInfo//지문인식기기등록삭제(통합->경영)
    {
        public string intfacID { get; set; }
        public string gurEntpDstcd { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string fngprRecogMchtlSituCtnt { get; set; }
        public string iP { get; set; }
        public string madrCtnt { get; set; }
        public string bkdataPrcssStusDstcd { get; set; }
        public string sysLastPrcssYMS { get; set; }        
    }
    //지문인식기기등록삭제응답(통합->경영)
    public class KBDeviceInfoRes
    {
        public string intfacID { get; set; }
        public string gurEntpDstcd { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string fngprRecogMchtlSituCtnt { get; set; }
        public string sysLastPrcssYMS { get; set; }
        public string rspnsRsultDstcd { get; set; }
        public string trsmtErrCtnt { get; set; }
        public string bkdataPrcssStusDstcd { get; set; }
    }
    //직원등록수정삭제요청(통합->경영)
    public class KBUserInfo
    {
        public string intfacID { get; set; }
        public string empid { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string empHanglFname { get; set; }
        public string bkdataPrcssStusDstcd { get; set; }
        public string sysLastPrcssYMS { get; set; }
    }
    //직원등록수정삭제응답(통합->경영)
    public class KBUserInfoRes
    {
        public string intfacID { get; set; }
        public string empid { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string sysLastPrcssYMS { get; set; }
        public string rspnsRsultDstcd { get; set; }
        public string trsmtErrCtnt { get; set; }
        public string bkdataPrcssStusDstcd { get; set; }
    }
    //경비세팅해제가능직원정보등록(통합->경영)
    public class KBSetClearUser
    {
        public string intfacID { get; set; }
        public string brncd { get; set; }
        public string sysLastPrcssYMS { get; set; }
        public List<KBSetClearUserDetail> array1;
        public string btchYn { get; set; }
    }
    //경비세팅해제가능직원정보등록응답(통합->경영)
    public class KBSetClearUserRes
    {
        public string intfacID { get; set; }
        public string brncd { get; set; }
        public string telgmDmndYMS { get; set; }
        public List<KBSetClearUserDetail> array1;
        public string sysLastPrcssYMS { get; set; }
        public string rspnsRsultDstcd { get; set; }
        public string trsmtErrCtnt { get; set; }
    }
    public class KBSetClearUserDetail
    {
        public string empid { get; set; }
        public string gurStngRevocDstcd { get; set; }
    }
    //지문인식기기HealthCheck (통합->경영)
    public class KBDeviceHealthCheck
    {
        public string intfacID { get; set; }
        public string fngprRecogMchtlID { get; set; }
        public string fngprRecogMchtlStusDstcd { get; set; }
        public string abnmlStusMsg { get; set; }
        public string fngprRecogMchtlStusYMS { get; set; }
    }
    public class KBRes
    {
        public string rspnsCd { get; set; }
        public string rspnsCtnt { get; set; }
    }
    #endregion
    public class ERPAuthMode
    {
        
        //출근
        public bool bChulgeun { get; set; }
        public string cChulgeun { get; set; }

        //외출
        public bool bWechul { get; set; }
        public string cWechul { get; set; }

        //복귀
        public bool bBokgui { get; set; }
        public string cBokgui { get; set; }

        //퇴근
        public bool bTwegeun { get; set; }
        public string cTwegeun { get; set; }

        //연장
        public bool bYunjang { get; set; }
        public string cYunjang { get; set; }

        //특근
        public bool bTeukgeun { get; set; }
        public string cTeukgeun { get; set; }

        //순찰
        public bool bSunchal { get; set; }
        public string cSunchal { get; set; }

        //출입
        public bool bChulip { get; set; }
        public string cChulip { get; set; }
    }
    public class ERPMealCode
    {
        //메뉴1
        public bool bMenu1 { get; set; }
        public string cMenu1 { get; set; }

        //메뉴2
        public bool bMenu2 { get; set; }
        public string cMenu2 { get; set; }

        //메뉴3
        public bool bMenu3 { get; set; }
        public string cMenu3 { get; set; }

        //메뉴4
        public bool bMenu4 { get; set; }
        public string cMenu4 { get; set; }

        //메뉴5
        public bool bMenu5 { get; set; }
        public string cMenu5 { get; set; }

        //메뉴6
        public bool bMenu6 { get; set; }
        public string cMenu6 { get; set; }
        //메뉴7
        public bool bMenu7 { get; set; }
        public string cMenu7 { get; set; }

        //메뉴8
        public bool bMenu8 { get; set; }
        public string cMenu8 { get; set; }

        //메뉴9
        public bool bMenu9 { get; set; }
        public string cMenu9 { get; set; }

        //메뉴10
        public bool bMenu10 { get; set; }
        public string cMenu10 { get; set; }

        //메뉴11
        public bool bMenu11 { get; set; }
        public string cMenu11 { get; set; }

        //메뉴12
        public bool bMenu12 { get; set; }
        public string cMenu12 { get; set; }
    }
    public class ERPFormat
    {
        public string DateTimeFormat { get; set; }
        public string DateFormat { get; set; }
        public string TimeFormat { get; set; }
    }
    public class ERPColumn
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int Length { get; set; }
        public string Data { get; set; }
        public int DataLength { get; set; }
        public string FixedData { get; set; }
        public bool Key { get; set; }

        public string ColumnName { get; set; } //Diget의 columnname      

    }
    public class ERPUserColumnCheck
    {
        public bool loadID = false;
        public bool bSabun = false;
        public bool bSyncCheck = false;
        public bool bResult = false;
        public bool loadUserGroup = false;
        public bool bDateTime = false;
        public bool bIndex = false;
        public string chkcolumnName = "";
        public string idcolumnName = "";
        public string sabuncolumnName = "";
        public string resultcolumnName = "";
        public string datetimecolumnName = "";
        public string datetimecolumnType = "";
        public string Indexcolumn = "";
        public string resultData = "";
        public string InsertCode = "";
        public string DeleteCode = "";
        public string Customizing = "";
        public bool CreateUserGroup = false;
    }
    public class ERPDBInfo
    {
        public int DBGubun = 0; //0:mssql 1:oracle
        public string IP = "";
        public string Port = "";
        public string ID = "";
        public string PW = "";
        public string DBName = "";
        public string TableName = "";
        public string ConfigKey = "";
    }

    #region 이카운트 응답
    public class ECount
    {
        public ECountData Data { get; set; }
        public string Status { get; set; }
        public string Error { get; set; }
        public string Timestamp { get; set; }
        public bool IsEnableNoL4 { get; set; }
    }
    public class ECountData
    {
        public string REG_DATE { get; set; }
        public string RETRY_TIME { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
    #endregion
}
