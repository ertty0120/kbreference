using Shsystem.DigetClass;
using Shsystem.Network;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;

namespace Shsystem
{
    public class DigetSDK
    {

        public static DIGET_LOGIN PacketToLogin(byte[] pData, int index)
        {
            DIGET_LOGIN login = new DIGET_LOGIN();

            login.LoginDatetime = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;

            login.UserID = Utill.ConvertByteArrayToASCII(pData.SubArray(index, Define.USERID_SIZE));
            index += Define.USERID_SIZE;

            login.IP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            login.Mac = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;


            return login;
        }

        public static int PacketToDisconnectInfo(byte[] pData, int index)
        {
            return Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
        }

        public static DIGET_LOGIN_FACESEE PacketToFaceseeLogin(byte[] pData, int index)
        {
            DIGET_LOGIN_FACESEE login = new DIGET_LOGIN_FACESEE();

            login.UserID = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERID_SIZE));
            index += Define.USERID_SIZE;

            login.UserPWD = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USER_PASSWORD_SIZE));
            index += Define.USER_PASSWORD_SIZE;

            return login;
        }

        public static DIGET_CLIENTSETTING PacketToClientOption(byte[] pData, int index)
        {
            DIGET_CLIENTSETTING option = new DIGET_CLIENTSETTING();

            option.dbEncryptUse = Convert.ToBoolean(pData[index++]);
            option.tcpEncryptUse = Convert.ToBoolean(pData[index++]);
            option.syncDirection = (DBSyncDirection)pData[index++];
            option.autoSyncType = (DBSyncTime)pData[index++];
            option.SyncHour = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            option.SyncMinute = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            return option;
        }
        public static DIGET_ACCESS PacketToVerify(byte[] pData, int index, int model)
        {
            try
            {
                DIGET_ACCESS live = new DIGET_ACCESS();

                live.accessDate = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
                index += Define.DATETIME_SIZE;

                live.userType = pData[index++];

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600 ||
                    (EModel)model == Shsystem.EModel.OTR620 ||
                    (EModel)model == Shsystem.EModel.IPG100)
                {
                    live.userID = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }
                else
                {
                    live.userID = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600 ||
                    (EModel)model == Shsystem.EModel.OTR620 ||
                    (EModel)model == Shsystem.EModel.IPG100)
                {
                    live.userName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERNAME_SIZE)).Trim();
                    index += Define.USERNAME_SIZE;
                }
                else
                {
                    live.userName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERNAME_SIZE)).Trim();
                    index += Define.USERNAME_SIZE;
                }

                live.authEstimate = (EAuthEstimate)pData[index++];

                live.result = pData[index++];

                byte[] temp = new byte[2];
                Buffer.BlockCopy(pData, index, temp, 0, 2);
                Array.Reverse(temp);

                live.authMethod = (EAuthMethod)Utill.Convert2ByteArrayToInt(temp);
                index += 2;

                live.authMode = (EAuthMode)pData[index++]; //0x60~0x6B 급식메뉴1
                live.AuthMode1 = (EMealType)pData[index++];//0x00 급식없음. 0x01 급식사용(시간설정없음),0x02 조식,0x03 중식,0x04 석식,0x05 야식,0x06 간식,0x07 시간초과인증

                live.foodPrice = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.SH_INT_SIZE));

                index += Define.SH_INT_SIZE;

                if (live.authMode == EAuthMode.MODE_FW_VERSION)
                {
                    live.rfidData = new byte[Define.RFID_SIZE];
                    live.userName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.RFID_SIZE)).Replace("\0", "");
                }
                else if (live.authMode == EAuthMode.MODE_TREPASS ||
                         live.authMode == EAuthMode.MODE_FIRE ||
                         live.authMode == EAuthMode.MODE_GAS ||
                         live.authMode == EAuthMode.MODE_RESTORE)
                {
                    live.rfidData = new byte[Define.RFID_SIZE];
                    Buffer.BlockCopy(pData, index, live.rfidData, 0, Define.RFID_SIZE);
                }
                else
                {
                    live.rfidData = new byte[Define.RFID_SIZE];
                    Buffer.BlockCopy(pData, index, live.rfidData, 0, Define.RFID_SIZE);
                }
                index += Define.RFID_SIZE;


                live.faceSize = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.SH_INT_SIZE));
                index += Define.SH_INT_SIZE;

                live.faceData = new byte[live.faceSize];
                Buffer.BlockCopy(pData, index, live.faceData, 0, live.faceSize);
                return live;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static byte[] VerifySC(int DeviceID, EModel EModel, bool Encrypt, int ClientID, DIGET_ACCESS verify)
        {
            List<byte> body = new List<byte>();
            try
            {
                body.AddRange(Utill.ConvertDateTo7ByteArray(verify.accessDate));
                body.Add(Convert.ToByte(verify.userType));
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(verify.userID));
                body.AddRange(Utill.ConvertStringToByteArray(verify.userName, Define.USERNAME_SIZE, 0x20));
                body.Add(Convert.ToByte(verify.authEstimate));
                body.Add(verify.result);
                byte[] authmethod = Utill.ConvertIntTo2ByteArray((int)verify.authMethod);
                Array.Reverse(authmethod);
                body.AddRange(authmethod);
                
                body.Add(Convert.ToByte(verify.authMode));
                body.Add(Convert.ToByte(verify.AuthMode1));
                body.AddRange(Utill.ConvertIntTo4ByteArray(verify.foodPrice));
                body.AddRange(verify.rfidData);
                body.AddRange(Utill.ConvertIntTo4ByteArray(verify.faceSize));
                if (verify.faceSize > 0) body.AddRange(verify.faceData);
            }
            catch (Exception)
            {
                string message = string.Format("VerifySC 오류: DeviceID {0}", DeviceID);

                LogFile("DigetSDK", message);
                Console.WriteLine(message);

                return null;

            }
            return PacketParse.Packing((byte)FPCommand.TCP_DS_VERIFY_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static List<DIGET_ACCESS> PacketToVerifys(byte[] pData, int index, int model)
        {
            List<DIGET_ACCESS> tempList = new List<DIGET_ACCESS>();

            do
            {
                DIGET_ACCESS live = new DIGET_ACCESS();
                live.deviceID = (pData[index + 8] & 0xff) << 0 | 
                                (pData[index + 9] & 0xff) << 8 | 
                                (pData[index + 10] & 0xff) << 16 | 
                                (pData[index + 11] & 0xff) << 24;

                index += Define.HEADER_SIZE;
                live.accessDate = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
                index += Define.DATETIME_SIZE;
                //Console.WriteLine("Verify AuthDatetime [{0}]", live.AuthDatetime.ToString("yyyy-MM-dd hh:mm:ss"));


                live.userType = pData[index++];
                //Console.WriteLine("Verify UserType [{0}]", live.UserType);

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600)
                {
                    live.userID = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }
                else
                {
                    live.userID = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }

                //Console.WriteLine("Verify UserID [{0}]", live.UserID);

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600)
                {
                    live.userName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERNAME_SIZE));
                    index += Define.USERNAME_SIZE;
                }
                else
                {
                    live.userName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERNAME_SIZE));
                    index += Define.USERNAME_SIZE;
                }


                //Console.WriteLine("Verify UserName [{0}]", live.UserName);

                live.authEstimate = (EAuthEstimate)pData[index++];
                //Console.WriteLine("Verify AuthEstimate [{0:X2}]", live.AuthEstimate);


                live.result = pData[index++];
                //Console.WriteLine("Verify Result [{0:X2}]", live.Result);


                byte[] temp = new byte[2];
                Buffer.BlockCopy(pData, index, temp, 0, 2);
                Array.Reverse(temp);

                live.authMethod = (EAuthMethod)Utill.Convert2ByteArrayToInt(temp);
                index += 2;
                //Console.WriteLine("Verify AuthMethod [{0:X2}][{1:X2}]", live.AuthMethod[0], live.AuthMethod[1]);

                live.authMode = (EAuthMode)pData[index++]; //0x60~0x6B 급식메뉴1
                live.AuthMode1 = (EMealType)pData[index++];//0x00 급식없음. 0x01 급식사용(시간설정없음),0x02 조식,0x03 중식,0x04 석식,0x05 야식,0x06 간식,0x07 시간초과인증
                // Console.WriteLine("Verify AuthMode [{0:X2}][{1:X2}]", live.AuthMode, live.AuthMode1);

                live.foodPrice = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.SH_INT_SIZE));

                index += Define.SH_INT_SIZE;

                live.rfidData = new byte[Define.RFID_SIZE];
                Buffer.BlockCopy(pData, index, live.rfidData, 0, Define.RFID_SIZE);
                index += Define.RFID_SIZE;

                live.faceSize = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.SH_INT_SIZE));
                index += Define.SH_INT_SIZE;

                //Console.WriteLine("========Verify Info========");
                //Console.WriteLine("Data Size : " + pData.Length);
                //Console.WriteLine("Face Size : " + live.FaceSize);
                //Console.WriteLine("============End============");
                //Console.WriteLine("");

                live.faceData = new byte[live.faceSize];
                Buffer.BlockCopy(pData, index, live.faceData, 0, live.faceSize);
                index += live.faceSize;
                index += Define.TAIL_SIZE;

                tempList.Add(live);
            } while (pData.Length != (index + Define.TAIL_SIZE));

            return tempList;
        }


        public static DIGET_ACCESS_NETWORK PacketToNetVerify(byte[] pData, int index, EModel model)
        {
            DIGET_ACCESS_NETWORK live = new DIGET_ACCESS_NETWORK();
            try
            {
                live.AuthMethod = new byte[2];
                Buffer.BlockCopy(pData, index, live.AuthMethod, 0, 2);
                index += 2;

                EAuthMethod pAuthMethod = (EAuthMethod)BitConverter.ToInt16(live.AuthMethod.Reverse().ToArray(), 0);


                live.AuthMode = new byte[2];
                Buffer.BlockCopy(pData, index, live.AuthMode, 0, 2);
                index += 2;

                // 인증모드 체크


                if ((pAuthMethod & EAuthMethod.ID) == EAuthMethod.ID)
                {
                    byte[] temp = new byte[Define.USERID_SIZE];
                    Buffer.BlockCopy(pData, index, temp, 0, Define.USERID_SIZE);
                    index += Define.USERID_SIZE;

                    if ((EModel)model == Shsystem.EModel.IF1000 ||
                        (EModel)model == Shsystem.EModel.ACU100 ||
                        (EModel)model == Shsystem.EModel.LockACU ||
                        (EModel)model == Shsystem.EModel.LockLCU ||
                        (EModel)model == Shsystem.EModel.OTR600)
                    {
                        live.UserID = Utill.ConvertByteArrayToDefault(temp);
                    }
                    else
                    {
                        live.UserID = Utill.ConvertByteArrayToUTF8(temp);
                    }
                }

                if ((pAuthMethod & EAuthMethod.FP) == EAuthMethod.FP)
                {
                    live.Data = new byte[Define.USER_FP_SIZE];
                    Buffer.BlockCopy(pData, index, live.Data, 0, Define.USER_FP_SIZE);
                    index += Define.USER_FP_SIZE;
                }
                if ((pAuthMethod & EAuthMethod.PW) == EAuthMethod.PW)
                {
                    live.Data = new byte[Define.USER_PASSWORD_SIZE];
                    Buffer.BlockCopy(pData, index, live.Data, 0, Define.USER_PASSWORD_SIZE);
                    index += Define.USER_PASSWORD_SIZE;
                }
                if ((pAuthMethod & EAuthMethod.RF) == EAuthMethod.RF)
                {
                    live.Data = new byte[Define.RFID_SIZE];
                    Buffer.BlockCopy(pData, index, live.Data, 0, Define.RFID_SIZE);
                    index += Define.RFID_SIZE;
                }
                if ((pAuthMethod & EAuthMethod.FACE) == EAuthMethod.FACE)
                {
                    live.Data = new byte[Define.USER_FACE_SIZE];
                    Buffer.BlockCopy(pData, index, live.Data, 0, Define.USER_FACE_SIZE);
                    index += Define.USER_FACE_SIZE;
                }

            }
            catch (Exception ex)
            {
                LogFile("DigetSDK", "PacketToNetVerify"+"/"+index.ToString()+"/"+ex.Message+"/"+ex.StackTrace);
            }

            //live.DataLength = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            //index += 2;



            return live;
        }

        public static DIGET_DEVICE PacketToDeviceInfo(byte[] pData, int index, EModel eModel = EModel.IF2000, int shfprotocol=0)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();
            info.deviceMAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
            {
                if (eModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
                }
                else
                {
                    info.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));
                }
            }
            else
            {
                info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
            }
            index += Define.NAME_SIZE;

            info.deviceDHCP = Convert.ToBoolean(pData[index++]);



            info.deviceIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceGateWay = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceSubNet = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);
            info.serverRecvPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);
            info.serverSenderPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            //info.version = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.SH_INT_SIZE));

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
  				eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                info.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            else
                info.Version = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;
            info.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;


            info.runmode = (ERunMode)pData[index++];
            info.fp_level = (int)pData[index++];

            return info;
        }
        public static DIGET_DEVICE14 PacketToDeviceInfo14(byte[] pData, int index, EModel eModel = EModel.OTR620, int shfprotocol=0)
        {
            DIGET_DEVICE14 info = new DIGET_DEVICE14();
            info.command = (byte)pData[index - 1];
            info.deviceMAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
            {
                if (eModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
                }
                else
                {
                    info.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));
                }
            }
            else
                info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
            index += Define.NAME_SIZE;

            info.deviceDHCP = Convert.ToBoolean(pData[index++]);



            info.deviceIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceGateWay = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceSubNet = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.readerPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverIP2 = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;
            info.serverPort2 = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            //info.version = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.SH_INT_SIZE));

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
  				eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                info.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            else
                info.Version = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;
            info.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;


            info.runmode = (ERunMode)pData[index++];
            info.authType = (EAuthType)pData[index++];
            info.managementType = (EManagementType)pData[index++];

            info.ipSwitch = (int)pData[index++];

            return info;
        }

        public static DIGET_DEVICE14 PacketToDeviceInfo3(byte[] pData, int index, EModel eModel = EModel.OTR620,int shfprotocol=0)
        {
            DIGET_DEVICE14 info = new DIGET_DEVICE14();
            info.command = (byte)pData[index - 1];

            info.deviceMAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
            {
                if (eModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
                }
                else
                {
                    info.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));
                }
            }
            else
                info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
            index += Define.NAME_SIZE;

            info.deviceDHCP = Convert.ToBoolean(pData[index++]);



            info.deviceIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceGateWay = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceSubNet = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.readerPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverType = Convert.ToInt32(pData[index++]);
            info.serverPort2 = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            //info.version = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.SH_INT_SIZE));

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                info.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            else
                info.Version = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;
            info.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;


            info.runmode = (ERunMode)pData[index++];
            info.authType = (EAuthType)pData[index++];
            info.managementType = (EManagementType)pData[index++];

            info.ipSwitch = (int)pData[index++];

            return info;
        }

        public static DIGET_DEVICE14 PacketToDeviceInfo4(byte[] pData, int index, EModel eModel = EModel.OTR620,int shfprotocol=0)
        {
            DIGET_DEVICE14 info = new DIGET_DEVICE14();
            info.command = (byte)pData[index - 1];

            info.deviceMAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
            {
                if (eModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
                }
                else
                {
                    info.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));
                }
            }
            else
                info.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
            index += Define.NAME_SIZE;

            info.deviceDHCP = Convert.ToBoolean(pData[index++]);



            info.deviceIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceGateWay = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceSubNet = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.readerPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            info.serverType = Convert.ToInt32(pData[index++]);
            info.serverPort2 = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);

            //info.version = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.SH_INT_SIZE));

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                info.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            else
                info.Version = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;
            info.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;


            info.runmode = (ERunMode)pData[index++];
            info.authType = (EAuthType)pData[index++];
            info.managementType = (EManagementType)pData[index++];

            info.ipSwitch = (int)pData[index++];
            info.MainDNSIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;
            info.SubDNSIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;
            if (Utill.IsEmptyArray(pData.SubArray(index, 13)))
                info.SystemID = "";
            else
                info.SystemID = Utill.ConvertByteArrayToDefault(pData.SubArray(index, 13));
            index += 13;
            info.serverIP2 = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));

            return info;
        }

        public static DIGET_DEVICESTATUS PacketToDeviceStatus(byte[] pData, int index)
        {
            DIGET_DEVICESTATUS info = new DIGET_DEVICESTATUS();

            info.MAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.DeviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;


            info.LockStatus = pData[index++];
            //info.DoorStatus = pData[index++];
            //info.GateSensor = pData[index++];
            info.ExitButton = pData[index++];
            info.CaseStatus = pData[index++];


            info.DoorRunMode = (EDoorMode)pData[index++];
            info.AlarmStatus = (EAlarmStatus)pData[index++];

            try
            {
                info.SetStatus = (ESetStatus)pData[index++];
            }
            catch (Exception)
            {
                info.SetStatus = ESetStatus.RELEASE;
                index++;
            }

            info.Interval = pData[index++];

            info.Type1 = (EModel)pData[index++];

            if (info.Type1 == Shsystem.EModel.IF1000 ||
                info.Type1 == Shsystem.EModel.ACU100 ||
                info.Type1 == Shsystem.EModel.LockACU ||
                info.Type1 == Shsystem.EModel.LockLCU ||
                info.Type1 == Shsystem.EModel.OTR600 ||
                info.Type1 == EModel.OTR610 ||
                info.Type1 == EModel.OTR620 ||
                info.Type1 == EModel.IPG100 ||
                info.Type1 == EModel.SHF2000 ||
                info.Type1 == EModel.SHF2000N ||
                info.Type1 == EModel.SHF3000 ||
                info.Type1 == EModel.SHF3000N)
                info.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            else
                info.Version = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.VERSION_SIZE));

            index += Define.VERSION_SIZE;

            info.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));

            return info;
        }

        public static List<DIGET_DEVICESTATUS> PacketToDeviceStatusForACU(byte[] pData, int index)
        {
            List<DIGET_DEVICESTATUS> infoList = new List<DIGET_DEVICESTATUS>();
            DIGET_DEVICESTATUS baseInfo = new DIGET_DEVICESTATUS();

            baseInfo.MAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            //try
            //{
            //    baseInfo.SetStatus = (ESetStatus)pData[index++];
            //}
            //catch (Exception)
            //{
                baseInfo.SetStatus = ESetStatus.RELEASE;
            //}

            //baseInfo.Interval = pData[index++];
            baseInfo.Interval = (pData[index++] & 0xff) << 0 |
                                (pData[index++] & 0xff) << 8;
            baseInfo.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;

            baseInfo.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;

            index += 1;  //485라인 번호 스킵한다.
            index += 20; //사용 상태 스킵한다.

            int statusCount = Convert.ToInt32(pData[index++]);

            infoList.Add(baseInfo);

            for (int count = 0; count < statusCount; count++)
            {
                DIGET_DEVICESTATUS tempInfo = new DIGET_DEVICESTATUS();
                tempInfo.MAC = baseInfo.MAC;
                tempInfo.Interval = baseInfo.Interval;
                tempInfo.Version = baseInfo.Version;
                tempInfo.Build = baseInfo.Build;

                tempInfo.DeviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
                index += Define.DEVICE_SIZE;
                
                tempInfo.Type1 = (EModel)pData[index++];

                tempInfo.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
                index += Define.VERSION_SIZE;

                tempInfo.LockStatus = pData[index++];
                tempInfo.ExitButton = pData[index++];
                tempInfo.CaseStatus = pData[index++];
                tempInfo.DoorRunMode = (EDoorMode)pData[index++];
                tempInfo.AlarmStatus = (EAlarmStatus)pData[index++];
                tempInfo.SetStatus = baseInfo.SetStatus;

                infoList.Add(tempInfo);
            }

            return infoList;
        }

        public static List<DIGET_DEVICESTATUS> PacketToDeviceStatusForElev(byte[] pData, int index)
        {
            List<DIGET_DEVICESTATUS> infoList = new List<DIGET_DEVICESTATUS>();
            DIGET_DEVICESTATUS baseInfo = new DIGET_DEVICESTATUS();

            baseInfo.MAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            //try
            //{
            //    baseInfo.SetStatus = (ESetStatus)pData[index++];
            //}
            //catch (Exception)
            //{
            baseInfo.SetStatus = ESetStatus.RELEASE;
            //}

            //baseInfo.Interval = pData[index++];
            baseInfo.Interval = (pData[index++] & 0xff) << 0 |
                                (pData[index++] & 0xff) << 8;
            baseInfo.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
            index += Define.VERSION_SIZE;

            baseInfo.Build = Utill.Convert7ByteArrayToDate(pData.SubArray(index, Define.DATETIME_SIZE));
            index += Define.DATETIME_SIZE;

            baseInfo.CaseStatus = pData[index++];//0:닫힘 1:열림
            index += 32; //사용 상태 스킵한다.

            int statusCount = Convert.ToInt32(pData[index++]);

            infoList.Add(baseInfo);

            for (int count = 0; count < statusCount; count++)
            {
                try
                {
                    DIGET_DEVICESTATUS tempInfo = new DIGET_DEVICESTATUS();
                    tempInfo.MAC = baseInfo.MAC;
                    tempInfo.Interval = baseInfo.Interval;
                    tempInfo.Version = baseInfo.Version;
                    tempInfo.Build = baseInfo.Build;
                
                    tempInfo.DeviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
                
                    index += Define.DEVICE_SIZE;

                    //tempInfo.Type1 = (EModel)pData[index++];

                    //tempInfo.Version = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.VERSION_SIZE));
                    //index += Define.VERSION_SIZE;

                    //tempInfo.LockStatus = pData[index++];
                    //tempInfo.ExitButton = pData[index++];
                    //tempInfo.CaseStatus = pData[index++];
                    tempInfo.DoorRunMode = (EDoorMode)pData[index++];
                    //tempInfo.AlarmStatus = (EAlarmStatus)pData[index++];
                    //tempInfo.SetStatus = baseInfo.SetStatus;
                    index += 10;
                    infoList.Add(tempInfo);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(count.ToString());
                }
            }

            return infoList;
        }

        public static byte PacketToLineNumberForACU(byte[] pData, int index)
        {
            index += Define.MAC_SIZE;
            index++; index++;
            index += Define.VERSION_SIZE;
            index += Define.DATETIME_SIZE;

            return pData[index];
        }

        public static DIGET_DEVICE PacketToNetwork(byte[] pData, int index)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();

            //info.Mac = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            info.deviceMAC = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            index += Define.MAC_SIZE;

            info.deviceDHCP = Convert.ToBoolean(pData[index++]);

            info.deviceIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceGateWay = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.deviceSubNet = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.serverPort = Utill.Convert2ByteArrayToInt(pData[index++], pData[index++]);
            return info;
        }

        public static DIGET_DEVICE PacketToConfig2(byte[] pData, int index)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();

            //info.Mac = Utill.ConvertByteArrayToHexString(pData.SubArray(index, Define.MAC_SIZE));
            info.swcms_domain = pData[index++];

            info.mainDNSIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.subDNSIP = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;

            info.IsKeepOpen = Convert.ToBoolean(pData[index++]);
            info.KeepOpenTime = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            info.IsForcedOpen = Convert.ToBoolean(pData[index++]);
            info.ForcedOpenTime = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            info.IsMuteEmer = Convert.ToBoolean(pData[index++]);

            return info;
        }
        public static DIGET_DEVICE PacketToConfigForACU(byte[] pData, int index)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();
            info.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            EModel eModel = (EModel)pData[index++];

            if (eModel == EModel.OTR600)
            {
                info.deviceModel = eModel;
                info.AcuReaderModel = EModel.OTR600A;
            }
            else if (eModel == EModel.LockACU ||
                     eModel == EModel.LockLCU)
            {
                info.deviceModel = eModel;
                info.AcuReaderModel = EModel.UNKNOWN;
            }
            else
            {
                info.deviceModel = EModel.OTR600;
                info.AcuReaderModel = eModel;
            }

            info.UseYN = pData[index++];
            info.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));
            index += Define.NAME_SIZE;
            info.InputSensor_Lock = (EInputSensor)pData[index++];
            info.InputSensor_Lock_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_DS = (EInputSensor)pData[index++];
            info.InputSensor_DS_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_EXIT = (EInputSensor)pData[index++];
            info.InputSensor_EXIT_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.OutputRelay1 = (EInputSensor)pData[index++];
            info.OutputRelay1_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            info.authEstimate = (EAuthEstimate)pData[index++];
            info.runmode = (ERunMode)pData[index++];
            info.accessmode = (EDoorMode)pData[index++];
            info.isSpread = Convert.ToBoolean(pData[index++]);
            info.volum_level = pData[index++];
            info.antipass = (EAntipass)pData[index++];

            int lineNumber = (info.deviceID % 100000) / 10000;
            int familyLockCount = pData[index++];

            for (int count = 0; count < familyLockCount; count++)
            {
                DIGET_ACUFamily acuFamily = new DIGET_ACUFamily();

                acuFamily.acuID = (info.deviceID / 100000) * 100000;
                acuFamily.deviceID = info.deviceID;
                acuFamily.useYN = pData[index++];

                switch (count)
                {
                    case 0: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1001; break;
                    case 1: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1002; break;
                    case 2: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1101; break;
                    case 3: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1102; break;
                    case 4: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1103; break;
                    case 5: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1104; break;
                    case 6: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1201; break;
                    case 7: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1202; break;
                    case 8: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1203; break;
                    case 9: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1204; break;
                    default: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 1001; break;
                }

                acuFamily.familyType = 1;

                info.ListAcuFamily.Add(acuFamily);
            }

            int familyZoneCount = pData[index++];
            bool[] familyZone = new bool[familyZoneCount];
            for (int count = 0; count < familyZoneCount; count++)
            {
                DIGET_ACUFamily acuFamily = new DIGET_ACUFamily();

                acuFamily.acuID = (info.deviceID / 100000) * 100000;
                acuFamily.deviceID = info.deviceID;
                acuFamily.useYN = pData[index++];
                switch (count)
                {
                    case 0: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2001; break;
                    case 1: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2002; break;
                    case 2: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2003; break;
                    case 3: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2004; break;
                    case 4: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2101; break;
                    case 5: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2102; break;
                    case 6: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2103; break;
                    case 7: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2104; break;
                    case 8: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2105; break;
                    case 9: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2106; break;
                    case 10: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2107; break;
                    case 11: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2108; break;
                    case 12: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2201; break;
                    case 13: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2202; break;
                    case 14: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2203; break;
                    case 15: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2204; break;
                    case 16: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2205; break;
                    case 17: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2206; break;
                    case 18: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2207; break;
                    case 19: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2208; break;
                    default: acuFamily.familyID = acuFamily.acuID + (lineNumber * 10000) + 2001; break;
                }

                acuFamily.familyType = 2;

                info.ListAcuFamily.Add(acuFamily);
            }

            return info;
        }
        public static DIGET_DEVICE PacketToConfig(byte[] pData, int index, EModel eModel,int shfprotocol=0)
        {
            DIGET_DEVICE stconfig = new DIGET_DEVICE();

            stconfig.deviceID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE));
            index += Define.DEVICE_SIZE;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
            {
                if (eModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    stconfig.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, 20));
                }
                else
                {
                    stconfig.deviceName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, 20));
                }
            }
            else
                stconfig.deviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, 20));
            index += 20;

            stconfig.user_length = Convert.ToInt32(pData[index++]);
            stconfig.authEstimate = (EAuthEstimate)pData[index++];
            stconfig.registercheck = Convert.ToBoolean(pData[index++]);
            stconfig.time_policy = pData[index++];
            stconfig.runmode = (ERunMode)pData[index++];
            stconfig.buttontable = Utill.ConvertByteArrayToHexString(pData.SubArray(index, 12));
            index += 12;

            int tempDoorMode = pData[index];

            if (tempDoorMode == (int)EDoorMode.OUTOPEN_DOORCLOSE ||
                tempDoorMode == (int)EDoorMode.OUTCLOSE_DOORCLOSE ||
                tempDoorMode == (int)EDoorMode.OUTRUN_DOORCLOSE ||
                tempDoorMode == (int)EDoorMode.RUN_DOORCLOSE)
            {
                stconfig.accessmode = (EDoorMode)tempDoorMode;
            }
            else
            {
                stconfig.accessmode = EDoorMode.NONE;
                stconfig.TimetableType = (ESetTimetable)pData[index];
            }

            index++;

            stconfig.id_fp = Convert.ToBoolean(pData[index++]);

            byte[] temp = new byte[2];
            Buffer.BlockCopy(pData, index, temp, 0, 2);
            Array.Reverse(temp);
            stconfig.defaultAuthMethod = (EAuthMethod)Utill.Convert2ByteArrayToInt(temp);
            index += 2;

            stconfig.logfull_policy = pData[index++];
            stconfig.error_type = (ErrorDisplay)pData[index++];
            stconfig.authdisplay = (EAuthDisplay)pData[index++];
            stconfig.authdisplay_count = pData[index++];
            stconfig.authdisplay_use = Convert.ToBoolean(pData[index++]);
            stconfig.authdisplay_type = (EAuthDisplayType)pData[index++];
            stconfig.fp_level = pData[index++];
            stconfig.face_type = pData[index++];
            stconfig.face_level = (EFaceLevel)pData[index++];
            stconfig.isCall = Convert.ToInt32(pData[index++]);
            stconfig.isPatrol = Convert.ToBoolean(pData[index++]);
            stconfig.isSpread = Convert.ToBoolean(pData[index++]);
            stconfig.patrolOpen = Convert.ToBoolean(pData[index++]);

            int infolen = pData[index++];

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 || 
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                stconfig.info_text = Utill.ConvertByteArrayToDefault(pData.SubArray(index, infolen));
            else
                stconfig.info_text = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, infolen));
            index += infolen;

            if (eModel == Shsystem.EModel.IF1000 ||
                eModel == Shsystem.EModel.ACU100 ||
                eModel == Shsystem.EModel.LockACU ||
                eModel == Shsystem.EModel.LockLCU ||
                eModel == Shsystem.EModel.OTR600 ||
                eModel == EModel.OTR610 ||
                eModel == EModel.OTR620 ||
                eModel == EModel.IPG100 ||
                eModel == EModel.SHF2000 ||
                eModel == EModel.SHF2000N ||
                eModel == EModel.SHF3000 ||
                eModel == EModel.SHF3000N)
                stconfig.info_call = Utill.ConvertByteArrayToDefault(pData.SubArray(index, 20)).Trim();
            else
                stconfig.info_call = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, 20)).Trim();
            index += 20;

            stconfig.info_call_num = pData[index++].ToString();
            stconfig.info_call_voice = pData[index++];


            stconfig.info_pcip = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;
            stconfig.info_mobileip = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;


            stconfig.video_port = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            stconfig.audio_port = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            stconfig.cms_type = (ECMS)pData[index++];
            stconfig.cms_console_id = pData[index++];
            stconfig.cms_aipc_ip = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));
            index += Define.IP_SIZE;
            stconfig.cms_aipc_port = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            stconfig.cms_aipc_id = pData[index++];
            stconfig.cms_aipc_index_use = Convert.ToBoolean(pData[index++]);
            stconfig.ReadyDisplayType = EReadyDisplay.Image; index++;//(EReadyDisplay)pData[index++];
            stconfig.manualDisplayChange = Convert.ToBoolean(pData[index++]);
            stconfig.patialResult = Convert.ToBoolean(pData[index++]);
            stconfig.volum_level = pData[index++];
            stconfig.volume_call_level = pData[index++];
            stconfig.beep_level = pData[index++];
            stconfig.time_format = pData[index++];
            stconfig.time_GMT = (Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2))).ToString().PadRight(3, '0');
            index += 2;
            stconfig.input_voice = pData[index++];
            stconfig.visitor_voice = pData[index++];
            stconfig.run_voice = pData[index++];
            stconfig.language = pData[index++];
            stconfig.dtmf = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.SH_INT_SIZE));

            return stconfig;
        }
        public static DIGET_DEVICE PacketToAttOption(byte[] pData, int index)
        {
            DIGET_DEVICE stattoption = new DIGET_DEVICE();

            stattoption.attType = (EATT)pData[index++];

            stattoption.attRepeat = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            stattoption.attWorkInStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, 2));
            index += 2;

            stattoption.attWorkInEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, 2));
            index += 2;

            stattoption.attWorkOutStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, 2));
            index += 2;

            stattoption.attWorkOutEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, 2));
            index += 2;

            return stattoption;
        }
        public static DIGET_FOODSETTING PacketToFoodSetting(byte[] pData, int index)
        {
            DIGET_FOODSETTING food = new DIGET_FOODSETTING();
            food.foodrunMode = pData[index++];
            food.onelimit = (int)pData[index++];
            food.foodPrintYN = Convert.ToBoolean(pData[index++]);

            food.moringCnt = (int)pData[index++];
            food.moringUse = Convert.ToBoolean(pData[index++]);
            food.moringStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;
            food.moringEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            food.lunchCnt = (int)pData[index++];
            food.lunchUse = Convert.ToBoolean(pData[index++]);
            food.lunchStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;
            food.lunchEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            food.dinnerCnt = (int)pData[index++];
            food.dinnerUse = Convert.ToBoolean(pData[index++]);
            food.dinnerStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;
            food.dinnerEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            food.midNightCnt = (int)pData[index++];
            food.midNightUse = Convert.ToBoolean(pData[index++]);
            food.midNightStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;
            food.midNightEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            food.snackCnt = (int)pData[index++];
            food.snackUse = Convert.ToBoolean(pData[index++]);
            food.snackStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;
            food.snackEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            food.menuCount = (int)pData[index++];


            food.moringMenu1 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu1 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu1 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu1 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu1 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu2 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu2 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu2 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu2 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu2 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;

            food.moringMenu3 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu3 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu3 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu3 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu3 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu4 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu4 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu4 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu4 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu4 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu5 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu5 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu5 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu5 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu5 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu6 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu6 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu6 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu6 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu6 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu7 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu7 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu7 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu7 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu7 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu8 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu8 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu8 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu8 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu8 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu9 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu9 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu9 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu9 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu9 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu10 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu10 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu10 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu10 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu10 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu11 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu11 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu11 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu11 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu11 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;


            food.moringMenu12 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.lunchMenu12 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.dinnerMenu12 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.midNightMenu12 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            index += 4;
            food.snackMenu12 = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));


            //food.menu_Price = new int[12, 5];    //메뉴(12) , 조식,중식,석식,야식,간식(5) 

            //for (int i = 0; i < 12; i++)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {
            //        food.menu_Price[i, j] = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
            //        index += 4;
            //    }
            //}

            //for (int i = index; i < food.menuUseCount; i += Define.SH_INT_SIZE)
            //{
            //    food.menu_Price[temp] = BitConverter.ToInt32(pData, i);
            //    temp++;
            //}

            return food;
        }
        public static DIGET_DEVICE PacketToFaceInfo(byte[] pData, int index)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();
            info.SECURITY_LEVEL = (EFaceSecurity)pData[index++];

            info.TH_ENROLL_INLIER_CNT = Convert.ToInt32(pData[index++]);
            info.TH_ENROLL_MEDIAN_ERROR = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE));
            index += Define.SH_SHORT_INT_SIZE;
            info.TH_ENROLL_RIP_ANGLE = Convert.ToInt32(pData[index++]);
            info.TH_ENROLL_ROP_ANGLE = Convert.ToInt32(pData[index++]);
            info.TH_ENROLL_EYE_DISTANCE = Convert.ToInt32(pData[index++]);
            info.TH_ENROLL_PITCH_ANGLE = Convert.ToInt32(pData[index++]);

            info.TH_INLIER_CNT = Convert.ToInt32(pData[index++]);
            info.TH_MEDIAN_ERROR = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE));
            index += Define.SH_SHORT_INT_SIZE;
            info.TH_RIP_ANGLE = Convert.ToInt32(pData[index++]);
            info.TH_ROP_ANGLE = Convert.ToInt32(pData[index++]);
            info.TH_EYE_DISTANCE = Convert.ToInt32(pData[index++]);
            info.TH_PITCH_ANGLE = Convert.ToInt32(pData[index++]);

            info.TH_IDENTIFICATION_CONFIDENCE = Convert.ToInt32(pData[index++]);
            info.TH_FEATURE_UPDATE_CONFIDENCE = Convert.ToInt32(pData[index++]);
            info.TH_FEATURE_STUDY = Convert.ToInt32(pData[index++]);
            info.TH_MOTION_INIT_FRAMECOUNT = Convert.ToInt32(pData[index++]);
            info.TH_MOTION_SENSITIVITY = Convert.ToInt32(pData[index++]);

            return info;
        }
        public static DIGET_DEVICE PacketToHardwareInfo(byte[] pData, int index)
        {
            DIGET_DEVICE info = new DIGET_DEVICE();
            info.cardType = (ECardMemoryType)pData[index++];
            info.cardAuth = (ECardMemoryAuth)pData[index++];
            info.cardMemoryCount = pData[index++];

            for (int count = info.cardMemoryCount; count > 0; count--)
            {
                info.cardMemorySector = pData[index++];
                info.cardMemoryBlock = pData[index++];
                info.cardMemoryKey = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.MAC_SIZE));
                index += Define.MAC_SIZE;
                info.cardMemoryAorB = (ECardMemoryAORB)pData[index++];
            }

            info.InputSensor_FS = (EInputSensor)pData[index++];
            info.InputSensor_FS_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_EXIT = (EInputSensor)pData[index++];
            info.InputSensor_EXIT_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_DS = (EInputSensor)pData[index++];
            info.InputSensor_DS_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_Lock = (EInputSensor)pData[index++];
            info.InputSensor_Lock_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_FP_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_Temper = Convert.ToBoolean(pData[index++]);
            info.OutputRelay1 = (EInputSensor)pData[index++];
            info.OutputRelay1_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.OutputRelay2 = (EInputSensor)pData[index++];
            info.OutputRelay2_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            if (pData.Length > index + 5)
            {
                info.lockCount = pData[index++];
                for (int i = 0; i < info.lockCount; i++)
                {
                    DIGET_LOCK elevLock = new DIGET_LOCK();
                    elevLock.LockID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, 4));
                    index += 4;
                    elevLock.useYN = pData[index++];
                    elevLock.DeviceName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.NAME_SIZE));
                    index += Define.NAME_SIZE;
                    elevLock.OutputRelay1 = (EInputSensor)pData[index++];
                    elevLock.OutputRelay1_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
                    index += 2;
                    elevLock.accessMode = (EAccessMode)pData[index++];
                    index += 100;
                    info.lstElevLock.Add(elevLock);
                }
            }
            return info;
        }
        public static DIGET_ACU PacketToHardwareInfoForACU(byte[] pData, int index)
        {
            DIGET_ACU acu = new DIGET_ACU();

            acu.acuID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE)); //ACU ID
            index += Define.DEVICE_SIZE;

            acu.acuName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.NAME_SIZE));//ACU Name
            index += Define.NAME_SIZE;

            acu.deviceCount = (int)pData[index++];//Reader Count

            acu.swCMSIPAddr = Utill.ConvertByteArrayToIP(pData.SubArray(index, Define.IP_SIZE));//SW 주장치 서버 IP
            index += Define.IP_SIZE;

            acu.swCMSPort = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE));//SW 주장치 포트
            index += Define.SH_SHORT_INT_SIZE;

            DIGET_ACULOCK shaLock1 = new DIGET_ACULOCK();
            DIGET_ACULOCK shaLock2 = new DIGET_ACULOCK();

            //SHA Lock 1~2
            int enableSHALcok1 = pData[index++];
            int enableSHALcok2 = pData[index++];

            shaLock1.acuID = acu.acuID;
            shaLock1.DeviceID = acu.acuID + 11001;
            shaLock1.useYN = enableSHALcok1;

            shaLock2.acuID = acu.acuID;
            shaLock2.DeviceID = acu.acuID + 11002;
            shaLock2.useYN = enableSHALcok2;

            acu.lstAcuLock.Add(shaLock1);
            acu.lstAcuLock.Add(shaLock2);


            DIGET_ACUZONE shaZone1 = new DIGET_ACUZONE();
            DIGET_ACUZONE shaZone2 = new DIGET_ACUZONE();
            DIGET_ACUZONE shaZone3 = new DIGET_ACUZONE();
            DIGET_ACUZONE shaZone4 = new DIGET_ACUZONE();

            //ZoneA N
            int enableSHAZone1 = pData[index++];
            int enableSHAZone2 = pData[index++];
            int enableSHAZone3 = pData[index++];
            int enableSHAZone4 = pData[index++];

            //ZoneA Name
            string SHAZoneName1 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
            string SHAZoneName2 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
            string SHAZoneName3 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
            string SHAZoneName4 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;

            //ZoneA Type
            EZoneType SHAZoneType1 = (EZoneType)pData[index++];
            EZoneType SHAZoneType2 = (EZoneType)pData[index++];
            EZoneType SHAZoneType3 = (EZoneType)pData[index++];
            EZoneType SHAZoneType4 = (EZoneType)pData[index++];

            //ZoneA 경계지연시간
            int SHASetTime1 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHASetTime2 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHASetTime3 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHASetTime4 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;

            //ZoneA 해제 지연시간
            int SHAClearTime1 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHAClearTime2 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHAClearTime3 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
            int SHAClearTime4 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;

            shaZone1.acuID = acu.acuID;
            shaZone1.zoneID = acu.acuID + 12001;
            shaZone1.zoneName = SHAZoneName1;
            shaZone1.useYN = enableSHAZone1;
            shaZone1.eType = SHAZoneType1;
            shaZone1.setTime = SHASetTime1;
            shaZone1.clearTime = SHAClearTime1;

            shaZone2.acuID = acu.acuID;
            shaZone2.zoneID = acu.acuID + 12002;
            shaZone2.zoneName = SHAZoneName2;
            shaZone2.useYN = enableSHAZone2;
            shaZone2.eType = SHAZoneType2;
            shaZone2.setTime = SHASetTime2;
            shaZone2.clearTime = SHAClearTime2;

            shaZone3.acuID = acu.acuID;
            shaZone3.zoneID = acu.acuID + 12003;
            shaZone3.zoneName = SHAZoneName3;
            shaZone3.useYN = enableSHAZone3;
            shaZone3.eType = SHAZoneType3;
            shaZone3.setTime = SHASetTime3;
            shaZone3.clearTime = SHAClearTime3;

            shaZone4.acuID = acu.acuID;
            shaZone4.zoneID = acu.acuID + 12004;
            shaZone4.zoneName = SHAZoneName4;
            shaZone4.useYN = enableSHAZone4;
            shaZone4.eType = SHAZoneType4;
            shaZone4.setTime = SHASetTime4;
            shaZone4.clearTime = SHAClearTime4;

            acu.lstAcuZone.Add(shaZone1);
            acu.lstAcuZone.Add(shaZone2);
            acu.lstAcuZone.Add(shaZone3);
            acu.lstAcuZone.Add(shaZone4);

            acu.deviceUsedCount = pData[index++];
            acu.deviceUsed = new byte[acu.deviceUsedCount];

            for (int count = 0; count < acu.deviceUsedCount; count++)
            {
                acu.deviceUsed[count] = pData[index++];
            }

            for (int count = 0; count < acu.deviceUsedCount; count++)
            {
                DIGET_ACULOCK acuReader = new DIGET_ACULOCK();
                acuReader.acuID = acu.acuID;
                switch (count % 10)
                {
                    case 0: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0101; break;
                    case 1: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0102; break;
                    case 2: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0103; break;
                    case 3: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0104; break;
                    case 4: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0105; break;
                    case 5: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0106; break;
                    case 6: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0107; break;
                    case 7: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0108; break;
                    case 8: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0109; break;
                    case 9: acuReader.DeviceID = acu.acuID + (((count / 10) + 1) * 10000) + 0110; break;
                }
                acuReader.useYN = Convert.ToInt32(acu.deviceUsed[count]);
                acu.lstAcuReader.Add(acuReader);
            }

            int SHLCount = pData[index++];
            for (int count = 0; count < SHLCount; count++)
            {
                int SHL485Line = (int)pData[index++];

                DIGET_ACULOCK shlLock1 = new DIGET_ACULOCK();
                DIGET_ACULOCK shlLock2 = new DIGET_ACULOCK();
                DIGET_ACULOCK shlLock3 = new DIGET_ACULOCK();
                DIGET_ACULOCK shlLock4 = new DIGET_ACULOCK();

                int enableSHLLcok1 = pData[index++];
                int enableSHLLcok2 = pData[index++];
                int enableSHLLcok3 = pData[index++];
                int enableSHLLcok4 = pData[index++];

                shlLock1.acuID = acu.acuID;
                shlLock1.useYN = enableSHLLcok1;

                shlLock2.acuID = acu.acuID;
                shlLock2.useYN = enableSHLLcok2;

                shlLock3.acuID = acu.acuID;
                shlLock3.useYN = enableSHLLcok3;

                shlLock4.acuID = acu.acuID;
                shlLock4.useYN = enableSHLLcok4;
                switch (count)
                {
                    case 0:
                        shlLock1.DeviceID = acu.acuID + (SHL485Line * 10000) + 1101;
                        shlLock2.DeviceID = acu.acuID + (SHL485Line * 10000) + 1102;
                        shlLock3.DeviceID = acu.acuID + (SHL485Line * 10000) + 1103;
                        shlLock4.DeviceID = acu.acuID + (SHL485Line * 10000) + 1104;
                        break;
                    case 1:
                        shlLock1.DeviceID = acu.acuID + (SHL485Line * 10000) + 1201;
                        shlLock2.DeviceID = acu.acuID + (SHL485Line * 10000) + 1202;
                        shlLock3.DeviceID = acu.acuID + (SHL485Line * 10000) + 1203;
                        shlLock4.DeviceID = acu.acuID + (SHL485Line * 10000) + 1204;
                        break;
                    default:
                        break;
                }

                acu.lstAcuLock.Add(shlLock1);
                acu.lstAcuLock.Add(shlLock2);
                acu.lstAcuLock.Add(shlLock3);
                acu.lstAcuLock.Add(shlLock4);


                DIGET_ACUZONE shlZone1 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone2 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone3 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone4 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone5 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone6 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone7 = new DIGET_ACUZONE();
                DIGET_ACUZONE shlZone8 = new DIGET_ACUZONE();

                int enableSHLZone1 = pData[index++];
                int enableSHLZone2 = pData[index++];
                int enableSHLZone3 = pData[index++];
                int enableSHLZone4 = pData[index++];
                int enableSHLZone5 = pData[index++];
                int enableSHLZone6 = pData[index++];
                int enableSHLZone7 = pData[index++];
                int enableSHLZone8 = pData[index++];

                //ZoneA Name
                string SHLZoneName1 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName2 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName3 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName4 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName5 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName6 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName7 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;
                string SHLZoneName8 = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.CMS_NAME_SIZE)); index += Define.CMS_NAME_SIZE;

                //ZoneA Type
                EZoneType SHLZoneType1 = (EZoneType)pData[index++];
                EZoneType SHLZoneType2 = (EZoneType)pData[index++];
                EZoneType SHLZoneType3 = (EZoneType)pData[index++];
                EZoneType SHLZoneType4 = (EZoneType)pData[index++];
                EZoneType SHLZoneType5 = (EZoneType)pData[index++];
                EZoneType SHLZoneType6 = (EZoneType)pData[index++];
                EZoneType SHLZoneType7 = (EZoneType)pData[index++];
                EZoneType SHLZoneType8 = (EZoneType)pData[index++];

                //ZoneA 경계지연시간
                int SHLSetTime1 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime2 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime3 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime4 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime5 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime6 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime7 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLSetTime8 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;

                //ZoneA 해제 지연시간
                int SHLClearTime1 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime2 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime3 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime4 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime5 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime6 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime7 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;
                int SHLClearTime8 = Utill.Convert2ByteArrayToInt(pData.SubArray(index, Define.SH_SHORT_INT_SIZE)); index += Define.SH_SHORT_INT_SIZE;

                shlZone1.acuID = acu.acuID;
                shlZone1.zoneName = SHLZoneName1;
                shlZone1.useYN = enableSHLZone1;
                shlZone1.eType = SHLZoneType1;
                shlZone1.setTime = SHLSetTime1;
                shlZone1.clearTime = SHLClearTime1;

                shlZone2.acuID = acu.acuID;
                shlZone2.zoneName = SHLZoneName2;
                shlZone2.useYN = enableSHLZone2;
                shlZone2.eType = SHLZoneType2;
                shlZone2.setTime = SHLSetTime2;
                shlZone2.clearTime = SHLClearTime2;

                shlZone3.acuID = acu.acuID;
                shlZone3.zoneName = SHLZoneName3;
                shlZone3.useYN = enableSHLZone3;
                shlZone3.eType = SHLZoneType3;
                shlZone3.setTime = SHLSetTime3;
                shlZone3.clearTime = SHLClearTime3;

                shlZone4.acuID = acu.acuID;
                shlZone4.zoneName = SHLZoneName4;
                shlZone4.useYN = enableSHLZone4;
                shlZone4.eType = SHLZoneType4;
                shlZone4.setTime = SHLSetTime4;
                shlZone4.clearTime = SHLClearTime4;

                shlZone5.zoneName = SHLZoneName5;
                shlZone5.useYN = enableSHLZone5;
                shlZone5.eType = SHLZoneType5;
                shlZone5.setTime = SHLSetTime5;
                shlZone5.clearTime = SHLClearTime5;

                shlZone6.acuID = acu.acuID;
                shlZone6.zoneName = SHLZoneName6;
                shlZone6.useYN = enableSHLZone6;
                shlZone6.eType = SHLZoneType6;
                shlZone6.setTime = SHLSetTime6;
                shlZone6.clearTime = SHLClearTime6;

                shlZone7.acuID = acu.acuID;
                shlZone7.zoneName = SHLZoneName7;
                shlZone7.useYN = enableSHLZone7;
                shlZone7.eType = SHLZoneType7;
                shlZone7.setTime = SHLSetTime7;
                shlZone7.clearTime = SHLClearTime7;

                shlZone8.acuID = acu.acuID;
                shlZone8.zoneName = SHLZoneName8;
                shlZone8.useYN = enableSHLZone8;
                shlZone8.eType = SHLZoneType8;
                shlZone8.setTime = SHLSetTime8;
                shlZone8.clearTime = SHLClearTime8;

                switch (count)
                {
                    case 0:
                        shlZone1.zoneID = acu.acuID + (SHL485Line * 10000) + 2101;
                        shlZone2.zoneID = acu.acuID + (SHL485Line * 10000) + 2102;
                        shlZone3.zoneID = acu.acuID + (SHL485Line * 10000) + 2103;
                        shlZone4.zoneID = acu.acuID + (SHL485Line * 10000) + 2104;
                        shlZone5.zoneID = acu.acuID + (SHL485Line * 10000) + 2105;
                        shlZone6.zoneID = acu.acuID + (SHL485Line * 10000) + 2106;
                        shlZone7.zoneID = acu.acuID + (SHL485Line * 10000) + 2107;
                        shlZone8.zoneID = acu.acuID + (SHL485Line * 10000) + 2108;
                        break;
                    case 1:
                        shlZone1.zoneID = acu.acuID + (SHL485Line * 10000) + 2201;
                        shlZone2.zoneID = acu.acuID + (SHL485Line * 10000) + 2202;
                        shlZone3.zoneID = acu.acuID + (SHL485Line * 10000) + 2203;
                        shlZone4.zoneID = acu.acuID + (SHL485Line * 10000) + 2204;
                        shlZone5.zoneID = acu.acuID + (SHL485Line * 10000) + 2205;
                        shlZone6.zoneID = acu.acuID + (SHL485Line * 10000) + 2206;
                        shlZone7.zoneID = acu.acuID + (SHL485Line * 10000) + 2207;
                        shlZone8.zoneID = acu.acuID + (SHL485Line * 10000) + 2208;
                        break;
                    default:
                        break;
                }

                acu.lstAcuZone.Add(shlZone1);
                acu.lstAcuZone.Add(shlZone2);
                acu.lstAcuZone.Add(shlZone3);
                acu.lstAcuZone.Add(shlZone4);
                acu.lstAcuZone.Add(shlZone5);
                acu.lstAcuZone.Add(shlZone6);
                acu.lstAcuZone.Add(shlZone7);
                acu.lstAcuZone.Add(shlZone8);
            }

            return acu;
        }
        public static DIGET_IPG PacketToHardwareInfoForIPG(byte[] pData, int index, int deviceID, EModel deviceType)
        {
            DIGET_IPG info = new DIGET_IPG();
            info.deviceID = deviceID;
            info.deviceModel = deviceType;

            info.InputSensor_EXIT = (EInputSensor)pData[index++];
            info.InputSensor_EXIT_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_DS = (EInputSensor)pData[index++];
            info.InputSensor_DS_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.InputSensor_Lock = (EInputSensor)pData[index++];
            info.InputSensor_Lock_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            info.OutputRelay1 = (EInputSensor)pData[index++];
            info.OutputRelay1_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            index += 8;

            for (int i = 0; i < 8; i++)
            {
                info.IPG_Zone_List[i].deviceID = info.deviceID;
                info.IPG_Zone_List[i].zoneID = i;
                info.IPG_Zone_List[i].useZone = Convert.ToBoolean(pData[index++]);
                info.IPG_Zone_List[i].zoneType = (EZoneType)Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
                index += 2;
            }

            info.useLightBar = Convert.ToBoolean(pData[index++]);
            info.LightBar_Time = Convert.ToInt32(pData[index++]);

            info.useControlEquip = Convert.ToBoolean(pData[index++]);
            info.controlEquipType = (EEquipType)pData[index++];
            info.controlCalcType = (ECalcType)pData[index++];
            info.controlZoneInfo = pData[index++];

            return info;
        }
        public static DIGET_TIMETABLE PacketToTimetable(byte[] pData, int index, int eModel=34, int customType=0)
        {
            int size = 2;
            if (eModel == (int)EModel.ELEVATOR || customType == (int)ECustomType.ELEVATOR)
            {
                size = 4;
            }
            DIGET_TIMETABLE tt = new DIGET_TIMETABLE();

            tt.TimetableType = (ESetTimetable)pData[index++];

            tt.VaildTimeStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            tt.VaildTimeEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
            index += Define.TIME_SIZE;

            tt.IsLeap = pData[index++] == 0 ? false : true;

            if (tt.IsLeap)
            {
                tt.dataInYear = pData.SubArray(index, 366 * size);
            }
            else
            {
                tt.dataInYear = pData.SubArray(index, 365 * size);
            }

            return tt;
        }
        public static List<DIGET_TIMETABLE> PacketToTimetableForACU(byte[] pData, int index)
        {
            List<DIGET_TIMETABLE> ttList = new List<DIGET_TIMETABLE>();
            int ttCount = pData[index++];

            for (int count = 0; count < ttCount; count++)
            {
                DIGET_TIMETABLE tt = new DIGET_TIMETABLE();

                tt.deviceuserID = Utill.Convert4ByteArrayToInt(pData.SubArray(index, Define.DEVICE_SIZE)).ToString();
                index += Define.DEVICE_SIZE;
                tt.deviceModel = (EModel)pData[index++];

                tt.TimetableType = (ESetTimetable)pData[index++];

                tt.VaildTimeStart = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
                index += Define.TIME_SIZE;

                tt.VaildTimeEnd = Utill.Convert2ByteArrayToDate(pData.SubArray(index, Define.TIME_SIZE));
                index += Define.TIME_SIZE;

                tt.IsLeap = pData[index++] == 0 ? false : true;

                if (tt.IsLeap)
                {
                    tt.dataInYear = pData.SubArray(index, 366 * 2);
                    index += 366 * 2;
                }
                else
                {
                    tt.dataInYear = pData.SubArray(index, 365 * 2);
                    index += 365 * 2;
                }

                ttList.Add(tt);
            }

            return ttList;
        }
        public static List<DIGET_USERINFO> PacketToUser(byte[] pData, int index, int model, bool ignoreRes = false)
        {
            List<DIGET_USERINFO> tempList = new List<DIGET_USERINFO>();

            do
            {
                DIGET_USERINFO data = new DIGET_USERINFO();
                //data.Face_thumbnail_length = new List<int>();
                data.userFaceThumbnail = new List<byte[]>();
                data.userFacedata = new List<byte[]>();

                //사용자는 또 헤더+바디+테일 로 이뤄지므로 인덱스에 헤더사이즈만큼 증가시긴다
                index += Define.HEADER_SIZE;

                if (!ignoreRes)
                {
                    //검색결과 0x00 성공 0x10 실패 0x15 실패(존재하지 않는 userID) 
                    int nResult = Convert.ToInt32(pData[index++]);
                    if (nResult != 0x00)
                    {
                        data.userID = "";
                        tempList.Add(data);
                        index += Define.TAIL_SIZE;
                        continue;
                    }
                }

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600)
                {
                    data.userID = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }
                else
                {
                    data.userID = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERID_SIZE));
                    index += Define.USERID_SIZE;
                }

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600)
                {
                    data.userName = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USERNAME_SIZE));
                    index += Define.USERNAME_SIZE;
                }
                else
                {
                    data.userName = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USERNAME_SIZE));
                    index += Define.USERNAME_SIZE;
                }

                data.userName = Utill.RemoveEndLine(data.userName);
                if (data.userName.Replace('\0', ' ').Trim().Length == 0)
                {
                    data.userName = "사용자" + double.Parse(data.userID).ToString();
                }

                data.departmentID = pData[index++];
                if (data.departmentID == 0)
                    data.departmentID = 1;

                data.userNumber = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USER_NUMBER_SIZE)); //파싱은 하지만 사용하진 않음
                data.userNumber = Utill.RemoveEndLine(data.userNumber);
                index += Define.USER_NUMBER_SIZE;

                byte[] temp = new byte[2];
                Buffer.BlockCopy(pData, index, temp, 0, 2);
                Array.Reverse(temp);
                data.authMethod = (EAuthMethod)Utill.Convert2ByteArrayToInt(temp);
                index += 2;

                data.userType = (EUserType)pData[index++];//패킷 0: 일반사용자 1: 관리자 2: 순찰자 3: 방문자  , tb_timetable.userType  0 장치, 1 사용자, 2 방문자
                data.guardType = pData[index++];
                data.setTimeSchedule = (ESetTimetable)pData[index++];

                if (data.setTimeSchedule == ESetTimetable.Time)
                {
                    data.validTimeStart = Utill.Convert6ByteArrayToDate(pData.SubArray(index, 6));
                    index += 6;
                    data.validTimeEnd = Utill.Convert6ByteArrayToDate(pData.SubArray(index, 6));
                    index += 6;
                }
                else if (data.setTimeSchedule == ESetTimetable.Year)
                {
                    data.isLeap = pData[index++] == 0 ? false : true;
                    if (!data.isLeap)
                    {
                        data.scheduleData = pData.SubArray(index, 365 * 2);
                        index += 365 * 2;
                    }
                    else
                    {
                        data.scheduleData = pData.SubArray(index, 366 * 2);
                        index += 366 * 2; //160328 lms추가
                    }
                }

                if ((EModel)model == Shsystem.EModel.IF1000 ||
                    (EModel)model == Shsystem.EModel.ACU100 ||
                    (EModel)model == Shsystem.EModel.LockACU ||
                    (EModel)model == Shsystem.EModel.LockLCU ||
                    (EModel)model == Shsystem.EModel.OTR600)
                {
                    data.authPW = Utill.ConvertByteArrayToDefault(pData.SubArray(index, Define.USER_PASSWORD_SIZE));
                    index += Define.USER_PASSWORD_SIZE;
                }
                else
                {
                    data.authPW = Utill.ConvertByteArrayToUTF8(pData.SubArray(index, Define.USER_PASSWORD_SIZE));
                    index += Define.USER_PASSWORD_SIZE;
                }

                data.uniquePW = Convert.ToBoolean(pData[index++]);

                data.userCardCount = pData[index++];

                if (data.userCardCount == 1)
                {
                    data.userCardNo1 = pData.SubArray(index, Define.RFID_SIZE);
                    index += Define.RFID_SIZE;
                }
                else if (data.userCardCount == 2)
                {
                    data.userCardNo1 = pData.SubArray(index, Define.RFID_SIZE);
                    index += Define.RFID_SIZE;
                    data.userCardNo2 = pData.SubArray(index, Define.RFID_SIZE);
                    index += Define.RFID_SIZE;
                }

                data.FP_Type = pData[index++];
                data.userFPCount = pData[index++];
                if (data.userFPCount == 1)
                {
                    data.userFpdata1 = pData.SubArray(index, Define.USER_FP_SIZE);
                    index += Define.USER_FP_SIZE;
                }
                else if (data.userFPCount == 2)
                {
                    data.userFpdata1 = pData.SubArray(index, Define.USER_FP_SIZE);
                    index += Define.USER_FP_SIZE;
                    data.userFpdata2 = pData.SubArray(index, Define.USER_FP_SIZE);
                    index += Define.USER_FP_SIZE;
                }


                data.Face_Type = pData[index++];
                data.userFaceCount = pData[index++];

                int[] thumbnailSize = new int[data.userFaceCount];

                for (int i = 0; i < data.userFaceCount; i++)
                {
                    int size = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
                    index += 2;
                    thumbnailSize[i] = size;
                }

                for (int i = 0; i < data.userFaceCount; i++)
                {
                    temp = pData.SubArray(index, thumbnailSize[i]);
                    data.userFaceThumbnail.Add(temp);
                    index += thumbnailSize[i];
                }

                for (int i = 0; i < data.userFaceCount; i++)
                {
                    temp = pData.SubArray(index, Define.USER_FACE_SIZE);
                    data.userFacedata.Add(temp);
                    index += Define.USER_FACE_SIZE;
                }
                //int isTransfer = pData[index++]; //0,1
                //if (isTransfer != 0x04)
                //{

                //}
                index += Define.TAIL_SIZE;

                tempList.Add(data);
                //int crc = DigetSDK.getSimpleUserCRC(data);
                //data.CheckSum = crc;
            } while (pData.Length > (index + Define.TAIL_SIZE));

            return tempList;
        }
        public static DIGET_UPDATE_DEVICE_LIST PacketToFile(byte[] pData, int index)
        {
            DIGET_UPDATE_DEVICE_LIST data = new DIGET_UPDATE_DEVICE_LIST();
            data.fileType = pData[index++];

            data.TotalCount = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            data.CurrentCount = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            data.BufLen = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            data.Buf = new byte[data.BufLen];
            Buffer.BlockCopy(pData, index, data.Buf, 0, data.BufLen);

            return data;
        }
public static DIGET_UDPGetTimetable PacketToUDPGetTimetable(byte[] pData, int index)
        {
            DIGET_UDPGetTimetable data = new DIGET_UDPGetTimetable();
            data.mac = pData.SubArray(index, 6);
            index += 6;
            data.SetTimeSchedule = pData[index++];
            string HH = string.Format("{0:X2}", pData[index++]);
            string mm = string.Format("{0:X2}", pData[index++]);            
            data.validTimeStart = HH+mm;
            HH = string.Format("{0:X2}", pData[index++]);
            mm = string.Format("{0:X2}", pData[index++]);
            data.validTimeEnd = HH + mm;
            data.ScheduleDataCount = pData[index++];
            data.ScheduleData = data.ScheduleDataCount == 1 ? pData.SubArray(index, 366 * 2) : pData.SubArray(index, 365 * 2);

            return data;
        }
        public static DIGET_UDPHardware1 PacketToUDPGetHardware1(byte[] pData, int index)
        {
            DIGET_UDPHardware1 data = new DIGET_UDPHardware1();
            data.mac = pData.SubArray(index, 6);
            index += 6;
            data.DS_Use = pData[index++];
            data.DS_Type = pData[index++];
            data.DS_Time = Utill.Convert2ByteArrayToInt( pData.SubArray(index, 2));
            index += 2;
            data.LS_Use = pData[index++];
            data.LS_Type = pData[index++];
            data.LS_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            data.Exit_Use = pData[index++];
            data.Exit_Type = pData[index++];
            data.Exit_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            data.Door_Use = pData[index++];
            data.Door_Type = pData[index++];
            data.Door_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;

            return data;
        }
        public static DIGET_UDPHardware1 PacketToUDPGetHardware4(byte[] pData, int index)
        {
            DIGET_UDPHardware1 data = new DIGET_UDPHardware1();
            data.mac = pData.SubArray(index, 6);
            index += 6;
            data.Close_Use = pData[index++];
            data.Close_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            data.PressureClose_Use = pData[index++];
            data.PressureClose_Time = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            
            return data;
        }
        public static DIGET_IPG PacketToUDPGetHardware2(byte[] pData, int index)
        {
            DIGET_IPG info = new DIGET_IPG();
            string mac = pData[index++].ToString("X2") + ":"
                + pData[index++].ToString("X2") + ":"
                + pData[index++].ToString("X2") + ":"
                + pData[index++].ToString("X2") + ":"
                + pData[index++].ToString("X2") + ":"
                + pData[index++].ToString("X2");
            info.deviceMAC = mac;
            for (int i = 0; i < 8; i++)
            {
                info.IPG_Zone_List[i].useZone = Convert.ToBoolean(pData[index++]);
                info.IPG_Zone_List[i].zoneType = (EZoneType)pData[index++];
            }

            info.useLightBar = Convert.ToBoolean(pData[index++]);
            info.LightBar_Time = Convert.ToInt32(pData[index++]);

            info.useControlEquip = Convert.ToBoolean(pData[index++]);
            info.controlEquipType = (EEquipType)pData[index++];
            info.controlCalcType = (ECalcType)pData[index++];
            info.controlZoneInfo = pData[index++];

            return info;
        }

        public static List<DIGET_KBEVENTCODE_USER_DETAIL> PacketToKBEventCodeUser(int eventCode, byte[] pData, int index, int count)
        {
            List<DIGET_KBEVENTCODE_USER_DETAIL> users = new List<DIGET_KBEVENTCODE_USER_DETAIL>();
            for (int i = 0; i < count; i++)
            {
                DIGET_KBEVENTCODE_USER_DETAIL userdetail = new DIGET_KBEVENTCODE_USER_DETAIL();
                userdetail.eventCode = eventCode;
                userdetail.dateTime = Utill.Convert7ByteArrayToDate(pData.SubArray(index, 7));
                index += 7;
                userdetail.userNumber = Utill.ConvertByteArrayToASCII(pData.SubArray(index, 7));
                index += 7;
                userdetail.userID = Utill.ConvertByteArrayToASCII(pData.SubArray(index, 16));
                index += 16;
                userdetail.userType = pData[index++];
                userdetail.setPermit = pData[index++];
                userdetail.authType = pData[index++];
                userdetail.editType = pData[index++];
                userdetail.rfid = pData.SubArray(index, 4);
                index += 4;
                users.Add(userdetail);
            }
            return users;
        }
        public static List<DIGET_KBEVENTCODE_INIT_DETAIL> PacketToKBEventCodeInit(byte[] pData, int index, int count)
        {
            List<DIGET_KBEVENTCODE_INIT_DETAIL> users = new List<DIGET_KBEVENTCODE_INIT_DETAIL>();
            for (int i = 0; i < count; i++)
            {
                DIGET_KBEVENTCODE_INIT_DETAIL userdetail = new DIGET_KBEVENTCODE_INIT_DETAIL();
                userdetail.dateTime = Utill.Convert7ByteArrayToDate(pData.SubArray(index, 7));
                index += 7;
                userdetail.type = pData[index++];
                userdetail.initType = pData[index++];
                userdetail.rfid = pData.SubArray(index, 4);
                index += 4;
                users.Add(userdetail);
            }
            return users;
        }
        public static List<DIGET_KBEVENTCODE_EVENT_DETAIL> PacketToKBEventCodeEvent(byte[] pData, int index, int count)
        {
            List<DIGET_KBEVENTCODE_EVENT_DETAIL> users = new List<DIGET_KBEVENTCODE_EVENT_DETAIL>();
            for (int i = 0; i < count; i++)
            {
                DIGET_KBEVENTCODE_EVENT_DETAIL userdetail = new DIGET_KBEVENTCODE_EVENT_DETAIL();
                userdetail.dateTime = Utill.Convert7ByteArrayToDate(pData.SubArray(index, 7));
                index += 7;
                userdetail.userNumber = Utill.ConvertByteArrayToASCII(pData.SubArray(index, 7));
                index += 7;                
                userdetail.workType = pData[index++];
                userdetail.authType = pData[index++];
                users.Add(userdetail);
            }
            return users;
        }
        public static byte[] PacketToUDPGetTimetableType(byte[] pData, int index)
        {
            return pData.SubArray(index, 480);
        }
        public static DIGET_SETKBBRNMASTER_RES PacketToKB_SETMASTER_RES(byte[] pData, int index)
        {
            DIGET_SETKBBRNMASTER_RES returnvar = new DIGET_SETKBBRNMASTER_RES();
            returnvar.successuserlst = new List<int>();
            List<int> userlist = new List<int>();
            var result = (int)pData[index];
            index++;
            var successcount = Utill.Convert2ByteArrayToInt(pData.SubArray(index, 2));
            index += 2;
            for (int i = 0; i < successcount; i++) {
                string userNumber = Utill.ConvertByteArrayToDefault(pData.SubArray(index, 7));
                var curruserid = int.Parse(userNumber);
                index += 7;
                userlist.Add(curruserid);
            }
            returnvar.successuserlst = userlist;
            returnvar.result = result;
            return returnvar;
        }
        #region 로그인 관련
        public static byte[] CheckLogin(bool Encrypt, int ClientID, string loginID, string ip, string mac)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertDateTo7ByteArray(DateTime.Now));
            body.AddRange(Utill.ConvertStringToByteArray(loginID, Define.USERID_SIZE));
            body.AddRange(Utill.ConvertIPToByteArray(ip));
            body.AddRange(Utill.ConvertHexStringToByteArray(mac));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_LOGIN_REQ, Encrypt, ClientID, body.ToArray());
        }
        #endregion

        public static byte[] NotifyRemoveDevice(int deviceID, bool Encrypt, int ClientID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo4ByteArray(deviceID));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_DISCONNECT_DEVICE, Encrypt, ClientID, body.ToArray());
        }

        public static byte[] SearchDevice(bool Encrypt, int ClientID)
        {
            return PacketParse.PackingOnlyCS((byte)FPCommand.UDP_SD_SEARCH_REQ, Encrypt, ClientID);
        }

        public static byte[] SetPolling(EModel EModel, int DeviceID, bool Encrypt, int ClientID, int interval)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo2ByteArray(interval));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_POLLINGINTERVAL, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] SetUDPOEMSetConfig(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo, int shfprotocol = 0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.AddRange(Utill.ConvertIntTo4ByteArray(stdeviceinfo.deviceID));

            if (stdeviceinfo.deviceModel == EModel.IF1000 ||
                stdeviceinfo.deviceModel == EModel.ACU100 ||
                stdeviceinfo.deviceModel == EModel.LockLCU ||
                stdeviceinfo.deviceModel == EModel.LockACU ||
                stdeviceinfo.deviceModel == EModel.OTR600 ||
                stdeviceinfo.deviceModel == EModel.OTR610 ||
                stdeviceinfo.deviceModel == EModel.OTR620 ||
                stdeviceinfo.deviceModel == EModel.IPG100 ||
                stdeviceinfo.deviceModel == EModel.SHF2000 ||
                stdeviceinfo.deviceModel == EModel.SHF2000N ||
                stdeviceinfo.deviceModel == EModel.SHF3000 ||
                stdeviceinfo.deviceModel == EModel.SHF3000N)
            {
                if (stdeviceinfo.deviceModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
                else
                {
                    body.AddRange(Utill.ConvertStringToByteArrayIF(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
            }
            else
                body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));

            return PacketParse.Packing((byte)FPCommand.UDP_SD_OEM_SETCONFIG_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray(),
                                       Convert.ToByte(stdeviceinfo.deviceChange));
        }
        
        public static byte[] SetUDPDeviceConfig1(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo,int shfprotocol=0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.AddRange(Utill.ConvertIntTo4ByteArray(stdeviceinfo.deviceID));

            if (stdeviceinfo.deviceModel == EModel.IF1000 ||
                stdeviceinfo.deviceModel == EModel.ACU100 ||
                stdeviceinfo.deviceModel == EModel.LockLCU ||
                stdeviceinfo.deviceModel == EModel.LockACU ||
                stdeviceinfo.deviceModel == EModel.OTR600 ||
                stdeviceinfo.deviceModel == EModel.OTR610 ||
                stdeviceinfo.deviceModel == EModel.OTR620 ||
                stdeviceinfo.deviceModel == EModel.IPG100 ||
                stdeviceinfo.deviceModel == EModel.SHF2000 ||
                stdeviceinfo.deviceModel == EModel.SHF2000N ||
                stdeviceinfo.deviceModel == EModel.SHF3000 ||
                stdeviceinfo.deviceModel == EModel.SHF3000N)
            {
                if (stdeviceinfo.deviceModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
                else
                {
                    body.AddRange(Utill.ConvertStringToByteArrayIF(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
            }
            else
                body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));

            return PacketParse.Packing((byte)FPCommand.UDP_SD_SETCONFIG1_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray(), 
                                       Convert.ToByte(stdeviceinfo.deviceChange));
        }
        public static byte[] SetUDPDeviceConfig12(bool Encrypt, int ClientID, DIGET_DEVICE14 stdeviceinfo,byte cmd=(byte)0x1D,int shfprotocol=0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.AddRange(Utill.ConvertIntTo4ByteArray(stdeviceinfo.deviceID));

            if (stdeviceinfo.deviceModel == EModel.IF1000 ||
                stdeviceinfo.deviceModel == EModel.ACU100 ||
                stdeviceinfo.deviceModel == EModel.LockLCU ||
                stdeviceinfo.deviceModel == EModel.LockACU ||
                stdeviceinfo.deviceModel == EModel.OTR600 ||
                stdeviceinfo.deviceModel == EModel.OTR610 ||
                stdeviceinfo.deviceModel == EModel.OTR620 ||
                stdeviceinfo.deviceModel == EModel.IPG100 ||
                stdeviceinfo.deviceModel == EModel.SHF2000 ||
                stdeviceinfo.deviceModel == EModel.SHF2000N ||
                stdeviceinfo.deviceModel == EModel.SHF3000 ||
                stdeviceinfo.deviceModel == EModel.SHF3000N)
            {
                if (stdeviceinfo.deviceModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
                else
                {
                    body.AddRange(Utill.ConvertStringToByteArrayIF(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
            }
            else
                body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.readerPort));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP2));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort2));
            body.Add(Convert.ToByte(stdeviceinfo.authType));
            body.Add(Convert.ToByte(stdeviceinfo.managementType));

            if(cmd==(byte)0x1D)
                return PacketParse.Packing((byte)FPCommand.UDP_SD_SETCONFIG12_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
            else
                return PacketParse.Packing((byte)cmd, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        public static byte[] SetUDPDeviceConfig3(bool Encrypt, int ClientID, DIGET_DEVICE14 stdeviceinfo, byte cmd,int shfprotocol=0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.AddRange(Utill.ConvertIntTo4ByteArray(stdeviceinfo.deviceID));

            if (stdeviceinfo.deviceModel == EModel.IF1000 ||
                stdeviceinfo.deviceModel == EModel.ACU100 ||
                stdeviceinfo.deviceModel == EModel.LockLCU ||
                stdeviceinfo.deviceModel == EModel.LockACU ||
                stdeviceinfo.deviceModel == EModel.OTR600 ||
                stdeviceinfo.deviceModel == EModel.OTR610 ||
                stdeviceinfo.deviceModel == EModel.OTR620 ||
                stdeviceinfo.deviceModel == EModel.IPG100 ||
                stdeviceinfo.deviceModel == EModel.SHF2000 ||
                stdeviceinfo.deviceModel == EModel.SHF2000N ||
                stdeviceinfo.deviceModel == EModel.SHF3000 ||
                stdeviceinfo.deviceModel == EModel.SHF3000N)
            {
                if (stdeviceinfo.deviceModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
                else
                {
                    body.AddRange(Utill.ConvertStringToByteArrayIF(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
            }
            else
                body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.readerPort));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));
            body.Add(Convert.ToByte(stdeviceinfo.serverType));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort2));
            body.Add(Convert.ToByte(stdeviceinfo.authType));
            body.Add(Convert.ToByte(stdeviceinfo.managementType));

            return PacketParse.Packing((byte)cmd, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        public static byte[] SetUDPDeviceConfig4(bool Encrypt, int ClientID, DIGET_DEVICE14 stdeviceinfo, byte cmd, int shfprotocol=0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.AddRange(Utill.ConvertIntTo4ByteArray(stdeviceinfo.deviceID));

            if (stdeviceinfo.deviceModel == EModel.IF1000 ||
                stdeviceinfo.deviceModel == EModel.ACU100 ||
                stdeviceinfo.deviceModel == EModel.LockLCU ||
                stdeviceinfo.deviceModel == EModel.LockACU ||
                stdeviceinfo.deviceModel == EModel.OTR600 ||
                stdeviceinfo.deviceModel == EModel.OTR610 ||
                stdeviceinfo.deviceModel == EModel.OTR620 ||
                stdeviceinfo.deviceModel == EModel.IPG100 ||
                stdeviceinfo.deviceModel == EModel.SHF2000 ||
                stdeviceinfo.deviceModel == EModel.SHF2000N ||
                stdeviceinfo.deviceModel == EModel.SHF3000 ||
                stdeviceinfo.deviceModel == EModel.SHF3000N)
            {
                if (stdeviceinfo.deviceModel == EModel.SHF2000N && shfprotocol == 1)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
                else
                {
                    body.AddRange(Utill.ConvertStringToByteArrayIF(stdeviceinfo.deviceName, Define.NAME_SIZE));
                }
            }
            else
                body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.readerPort));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));
            body.Add(Convert.ToByte(stdeviceinfo.serverType));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort2));
            body.Add(Convert.ToByte(stdeviceinfo.authType));
            body.Add(Convert.ToByte(stdeviceinfo.managementType));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.MainDNSIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.SubDNSIP));
            body.AddRange(Utill.ConvertStringToByteArray(stdeviceinfo.SystemID,13));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP2));//181018 추가
            body.AddRange(new byte[13]);

            return PacketParse.Packing((byte)cmd, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        
        public static byte[] SetUDPDeviceConfig3(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            body.Add(Convert.ToByte(stdeviceinfo.deviceChange));
            body.AddRange(new byte[20]);

            return PacketParse.Packing((byte)FPCommand.UDP_SD_SETCONFIG3_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        public static byte[] SetUDPDeviceConfig2(bool Encrypt, int ClientID, string Mac, string ServerIP, int ServerPort)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(Mac));

            if (ServerIP == "")
                ServerIP = "000.000.000.000";
            body.AddRange(Utill.ConvertIPToByteArray(ServerIP));

            body.AddRange(Utill.ConvertIntTo2ByteArray(ServerPort));


            return PacketParse.PackingOnlyCS((byte)FPCommand.UDP_SD_SETCONFIG2_REQ, Encrypt, ClientID, body.ToArray());
        }

        public static byte[] SetUDPDeviceConfigALL(bool Encrypt, int ClientID, string ServerIP, int ServerPort)
        {
            List<byte> body = new List<byte>();

            if (ServerIP == "")
                ServerIP = "000.000.000.000";
            body.AddRange(Utill.ConvertIPToByteArray(ServerIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(ServerPort));

            return PacketParse.PackingOnlyCS((byte)FPCommand.UDP_SD_SETCONFIG2ALL_REQ, Encrypt, ClientID, body.ToArray());

        }
        public static byte[] SetUDPDeviceMac(bool Encrypt, int ClientID, string mac, string changmac)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(mac));
            body.AddRange(Utill.ConvertHexStringToByteArray(changmac));

            return PacketParse.PackingOnlyCS((byte)FPCommand.UDP_SD_SETMAC_REQ, Encrypt, ClientID, body.ToArray());
        }
		public static byte[] UDPGetTimeTable(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));

            return PacketParse.Packing((byte)FPCommand.UDP_SD_GETTIMETABLE_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        public static byte[] UDPGetTimeTableType(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));

            return PacketParse.Packing((byte)FPCommand.UDP_SD_GETALLTIMETABLETYPE_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray());
        }
        public static byte[] RegDevice(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return null;
            //return PacketParse.Packing((byte)FPCommand.TCP_DS_REG, Encrypt, (int)EModel, DeviceID, ClientID);
        }


        #region 장치 대용량 파일 관련
        public static byte[] SetDeviceUpdate(int DeviceID, EModel EModel, bool Encrypt, int ClientID, int TotalPacketCount, int CurrentPacketCount, byte[] buf, EFiletype type)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(type));

            //TotalPacketCount
            body.AddRange(Utill.ConvertIntTo2ByteArray(TotalPacketCount));

            //CurrentPacketCount
            body.AddRange(Utill.ConvertIntTo2ByteArray(CurrentPacketCount));

            //buf_len
            body.AddRange(Utill.ConvertIntTo2ByteArray(buf.Length));

            //buf
            body.AddRange(buf);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_FILEDOWNLOAD_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] ResultDeviceUpdate(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EResult res)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(res));

            return PacketParse.Packing((byte)FPCommand.TCP_DS_FILEDOWNLOAD_RESULT, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] StopDeviceUpdate(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_FILEDOWNLOAD_STOP, Encrypt, (int)EModel, DeviceID, ClientID);
        }
        public static byte[] GetHistory(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EGetHistory type, DateTime dtstart, DateTime end)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(type));
            body.AddRange(Utill.ConvertDateTo4ByteArray(dtstart));
            body.AddRange(Utill.ConvertDateTo4ByteArray(end));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_BACKUPHISTORY_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] StopGetHistory(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_BACKUPHISTORY_STOP, Encrypt, (int)EModel, DeviceID, ClientID);
        }
        public static byte[] GetFile(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EBackup type)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(type));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_BACKUPHISTORY_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] GetFileStop(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_FILEUPLOAD_STOP, Encrypt, (int)EModel, DeviceID, ClientID);
        }
        #endregion
        #region 장치 설정
        public static byte[] ChangePort(int DeviceID, EModel EModel, bool Encrypt, int recvPort, int sendPort,int customType)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo2ByteArray(recvPort));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sendPort));
            body.AddRange(Utill.ConvertIntTo4ByteArray(DeviceID));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_CHANGEPORT_RES, Encrypt, (int)EModel, DeviceID, body.ToArray(),customType);
        }

        public static byte[] ChangeDevice(int DeviceID, EModel EModel, bool Encrypt)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_CHANGEDEVICE_RES, Encrypt, (int)EModel, DeviceID, 0);
        }

        public static byte[] GetDeviceTime(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETDATE_REQ, Encrypt, (int)EModel, DeviceID, ClientID);

        }
        public static byte[] SetDeviceTime(int DeviceID, EModel EModel, bool Encrypt, int ClientID, DateTime dtSet)
        {
            List<byte> body = new List<byte>();
            //DATETIME
            body.AddRange(Utill.ConvertDateTo7ByteArray(dtSet));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETDATE_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] SetDeviceSystemCMD(int DeviceID, EModel EModel, bool Encrypt, int ClientID, ESystemCMD type, string userID, string userName, EMealType mealType)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)type);
            body.AddRange(Utill.ConvertUserIDTo16ByteArray(userID));
            body.AddRange(Utill.ConvertStringToByteArray(userName, 20));
            body.Add((byte)mealType);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SYSTEMCMD_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] GetDeviceStatus(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_DEVICESTATUSINFO_REQ, Encrypt, (int)EModel, DeviceID, ClientID);
        }

        public static byte[] SetFoodSetting(bool Encrypt, int ClientID, DIGET_FOODSETTING food)
        {
            List<byte> body = new List<byte>();

            body.Add((byte)food.foodrunMode);
            body.Add((byte)food.onelimit);
            body.Add(Convert.ToByte(food.foodPrintYN));

            body.Add((byte)food.moringCnt);
            body.Add(Convert.ToByte(food.moringUse));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.moringStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.moringEnd));

            body.Add((byte)food.lunchCnt);
            body.Add(Convert.ToByte(food.lunchUse));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.lunchStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.lunchEnd));

            body.Add((byte)food.dinnerCnt);
            body.Add(Convert.ToByte(food.dinnerUse));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.dinnerStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.dinnerEnd));

            body.Add((byte)food.midNightCnt);
            body.Add(Convert.ToByte(food.midNightUse));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.midNightStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.midNightEnd));

            body.Add((byte)food.snackCnt);
            body.Add(Convert.ToByte(food.snackUse));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.snackStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(food.snackEnd));

            body.Add(Convert.ToByte(food.menuCount));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu1));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu1));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu1));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu1));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu1));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu2));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu2));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu2));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu2));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu2));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu3));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu3));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu3));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu3));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu3));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu4));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu4));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu4));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu4));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu4));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu5));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu5));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu5));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu5));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu5));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu6));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu6));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu6));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu6));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu6));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu7));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu7));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu7));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu7));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu7));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu8));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu8));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu8));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu8));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu8));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu9));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu9));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu9));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu9));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu9));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu10));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu10));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu10));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu10));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu10));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu11));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu11));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu11));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu11));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu11));

            body.AddRange(Utill.ConvertIntTo4ByteArray(food.moringMenu12));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.lunchMenu12));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.dinnerMenu12));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.midNightMenu12));
            body.AddRange(Utill.ConvertIntTo4ByteArray(food.snackMenu12));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETFOOD_REQ, Encrypt, (int)food.deviceModel, food.deviceID, ClientID, body.ToArray());

        }
        public static byte[] GetFoodSetting(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETFOOD_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }
        public static byte[] SetDeviceNetwork(bool Encrypt, int ClientID, DIGET_DEVICE stdeviceinfo, string mac = null)
        {
            List<byte> body = new List<byte>();

            if (string.IsNullOrEmpty(mac))
            {
                body.AddRange(Utill.ConvertHexStringToByteArray(stdeviceinfo.deviceMAC));
            }
            else
            {
                body.AddRange(Utill.ConvertHexStringToByteArray(mac));
            }
            body.Add(Convert.ToByte(stdeviceinfo.deviceDHCP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceIP));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceGateWay));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.deviceSubNet));
            body.AddRange(Utill.ConvertIPToByteArray(stdeviceinfo.serverIP));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stdeviceinfo.serverPort));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETNETWORK_REQ, Encrypt, (int)stdeviceinfo.deviceModel, stdeviceinfo.deviceID, ClientID, body.ToArray(),0x00,stdeviceinfo.customType);

        }
        public static byte[] GetDeviceNetwork(int DeviceID, EModel EModel, bool Encrypt, int ClientID, int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETNETWORK_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }
        public static byte[] SetDeviceConfig2(bool Encrypt, int ClientID, DIGET_DEVICE stconfig)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(stconfig.swcms_domain));
            body.AddRange(Utill.ConvertIPToByteArray(stconfig.mainDNSIP));
            body.AddRange(Utill.ConvertIPToByteArray(stconfig.subDNSIP));

            body.Add(Convert.ToByte(stconfig.IsKeepOpen));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.KeepOpenTime));
            body.Add(Convert.ToByte(stconfig.IsForcedOpen));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.ForcedOpenTime));

            body.Add(Convert.ToByte(stconfig.IsMuteEmer));
            //190125 추가
            if (stconfig.deviceModel == EModel.OTR620 ||
                stconfig.deviceModel == EModel.IPG100)
            {
                body.AddRange(Utill.ConvertIPToByteArray(stconfig.cms_aipc_ip));
                body.AddRange(new byte[492]);
            }
            else
            {
                body.AddRange(new byte[496]);
            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETCONFIG2_REQ, Encrypt, (int)stconfig.deviceModel, stconfig.deviceID, ClientID, body.ToArray(),0x00,stconfig.customType);

        }
        public static byte[] SetDeviceConfig(bool Encrypt, int ClientID, DIGET_DEVICE stconfig)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo4ByteArray(stconfig.deviceID));
            if (stconfig.deviceModel == EModel.IF1000 ||
                stconfig.deviceModel == EModel.OTR610 ||
                stconfig.deviceModel == EModel.OTR620||
                stconfig.deviceModel == EModel.IPG100
				)
                body.AddRange(Utill.ConvertStringToByteArrayIF(stconfig.deviceName, 20));
            else
                body.AddRange(Utill.ConvertStringToByteArray(stconfig.deviceName, 20));

            body.Add(Convert.ToByte(stconfig.user_length));
            body.Add(Convert.ToByte((int)stconfig.authEstimate));
            body.Add(Convert.ToByte(stconfig.registercheck));
            body.Add(Convert.ToByte(stconfig.time_policy));
            body.Add(Convert.ToByte(stconfig.runmode));

            if (stconfig.buttontable == "")
                body.AddRange(new byte[12]);
            else
                body.AddRange(Utill.ConvertHexStringToByteArray(stconfig.buttontable));


            body.Add(Convert.ToByte(stconfig.accessmode));
            body.Add(Convert.ToByte(stconfig.id_fp));


            byte[] defaultmethode = Utill.ConvertIntTo2ByteArray((int)stconfig.defaultAuthMethod);
            Array.Reverse(defaultmethode);
            body.AddRange(defaultmethode);

            body.Add(Convert.ToByte(stconfig.logfull_policy));
            body.Add(Convert.ToByte(stconfig.error_type));
            body.Add(Convert.ToByte(stconfig.authdisplay));
            body.Add(Convert.ToByte(stconfig.authdisplay_count));
            body.Add(Convert.ToByte(stconfig.authdisplay_use));
            body.Add((byte)stconfig.authdisplay_type);
            body.Add(Convert.ToByte(stconfig.fp_level));
            body.Add(Convert.ToByte(stconfig.face_type));
            body.Add(Convert.ToByte(stconfig.face_level));
            body.Add(Convert.ToByte(stconfig.isCall));
            body.Add(Convert.ToByte(stconfig.isPatrol));
            body.Add(Convert.ToByte(stconfig.isSpread));
            body.Add(Convert.ToByte(stconfig.patrolOpen));
            byte[] baInfo_text = System.Text.Encoding.UTF8.GetBytes(stconfig.info_text);
            //body.AddRange(Utill.ConvertIntTo2ByteArray(baInfo_text.Length));
            body.Add(Convert.ToByte(baInfo_text.Length));
            body.AddRange(baInfo_text);
            body.AddRange(Utill.ConvertStringToByteArray(stconfig.info_call, 20));
            body.Add(Convert.ToByte(stconfig.info_call.Length));
            body.Add(Convert.ToByte(stconfig.info_call_voice));
            body.AddRange(Utill.ConvertIPToByteArray(stconfig.info_pcip));
            body.AddRange(Utill.ConvertIPToByteArray(stconfig.info_mobileip));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.video_port));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.audio_port));
            body.Add(Convert.ToByte(stconfig.cms_type));
            body.Add(Convert.ToByte(stconfig.cms_console_id));
            //190125 추가
            if (stconfig.deviceModel == EModel.OTR620 || stconfig.deviceModel == EModel.IPG100)
            {
                stconfig.cms_aipc_ip = "";
            }
            body.AddRange(Utill.ConvertIPToByteArray(stconfig.cms_aipc_ip));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.cms_aipc_port));
            body.Add(Convert.ToByte(stconfig.cms_aipc_id));
            body.Add(Convert.ToByte(stconfig.cms_aipc_index_use));
            body.Add((byte)EReadyDisplay.Image); //body.Add(Convert.ToByte(stconfig.ReadyDisplayType));
            body.Add(Convert.ToByte(stconfig.manualDisplayChange));
            body.Add(Convert.ToByte(stconfig.patialResult));
            body.Add(Convert.ToByte(stconfig.volum_level));
            body.Add(Convert.ToByte(stconfig.volume_call_level));
            body.Add(Convert.ToByte(stconfig.beep_level));
            body.Add(Convert.ToByte(stconfig.time_format));
            body.AddRange(Utill.ConvertIntTo2ByteArray(Convert.ToInt32(stconfig.time_GMT)));
            body.Add(Convert.ToByte(stconfig.input_voice));
            body.Add(Convert.ToByte(stconfig.visitor_voice));
            body.Add(Convert.ToByte(stconfig.run_voice));
            body.Add(Convert.ToByte(stconfig.language));
            body.AddRange(Utill.ConvertStringToByteArray(stconfig.dtmf, 4));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETCONFIG_REQ, Encrypt, (int)stconfig.deviceModel, stconfig.deviceID, ClientID, body.ToArray(),0x00,stconfig.customType);
        }

        public static byte[] SetDeviceConfigForACU(bool Encrypt, int ClientID, DIGET_DEVICE stconfig, bool useNew)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo4ByteArray(stconfig.deviceID));

            if (stconfig.AcuReaderModel != EModel.UNKNOWN &&
                stconfig.AcuReaderModel != EModel.OTR600A)
                body.Add(Convert.ToByte(stconfig.AcuReaderModel));
            else
                body.Add(Convert.ToByte(stconfig.deviceModel));
            body.Add(Convert.ToByte(stconfig.UseYN));
            body.AddRange(Utill.ConvertStringToByteArrayIF(stconfig.deviceName, Define.NAME_SIZE));

            body.Add(Convert.ToByte(stconfig.InputSensor_Lock));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.InputSensor_Lock_Time));
            body.Add(Convert.ToByte(stconfig.InputSensor_DS));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.InputSensor_DS_Time));
            body.Add(Convert.ToByte(stconfig.InputSensor_EXIT));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.InputSensor_EXIT_Time));
            body.Add(Convert.ToByte(stconfig.OutputRelay1));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stconfig.OutputRelay1_Time));

            body.Add(Convert.ToByte((int)stconfig.authEstimate));
            body.Add(Convert.ToByte(stconfig.runmode));
            body.Add(Convert.ToByte(stconfig.accessmode));
            body.Add(Convert.ToByte(stconfig.isSpread));
            body.Add(Convert.ToByte(stconfig.volum_level));
            body.Add(Convert.ToByte(stconfig.antipass));

            #region Lock Family 설정 : lstACUFamilyLock 항상 총 갯수가 들어와야 함(10개)
            body.Add(Convert.ToByte(10)); //FamilyLockCount

            List<DIGET_ACUFamily> lstACUFamilyLock = stconfig.ListAcuFamily.Where(x => x.familyType == 1).ToList();
            for (int i = 0; i < 10; i++)
            {
                bool found = false;
                foreach (DIGET_ACUFamily acuFamily in lstACUFamilyLock)
                {
                    string lockid = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 2, 2);
                    string lockgubun = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 3, 1);//0:acu, 1:lcu1, 2:lcu2
                    if (i < 2) //lock acu
                    {
                        if (acuFamily.familyModel != EModel.LockACU)
                            continue;
                        if (Convert.ToInt32(lockid) == (i + 1) && acuFamily.useYN==1)
                        {
                            found = true;
                            break;
                        }
                    }
                    else if(i>=2 && i<6)//lock lcu1 
                    {
                        if (!(lockgubun=="1" && acuFamily.familyModel == EModel.LockLCU))
                            continue;
                        if (Convert.ToInt32(lockid) == (i - 1) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                    else if (i >= 6 && i < 10)//lock lcu2 
                    {
                        if (!(lockgubun == "2" && acuFamily.familyModel == EModel.LockLCU))
                            continue;
                        if (Convert.ToInt32(lockid) == (i - 5) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                }
                if(found)
                    body.Add((byte)0x01);
                else
                    body.Add((byte)0x00);
            }
            #endregion

            #region Zone Family 설정
            body.Add(Convert.ToByte(20)); //FamilyZoneCount

            List<DIGET_ACUFamily> lstACUFamilyZone = stconfig.ListAcuFamily.Where(x => x.familyType == 2).ToList();

            for (int i = 0; i < 20; i++)
            {
                bool found = false;
                foreach (DIGET_ACUFamily acuFamily in lstACUFamilyZone)
                {
                    string lockid = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 2, 2);
                    string lockgubun = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 3, 1);//0:acu, 1:lcu1, 2:lcu2
                    if (i < 4) //lock acu
                    {
                        if (acuFamily.familyModel != EModel.ZoneACU)
                            continue;
                        if (Convert.ToInt32(lockid) == (i + 1) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                    else if (i >= 4 && i < 12)//lock lcu1 
                    {
                        if (!(lockgubun == "1" && acuFamily.familyModel == EModel.ZoneLCU))
                            continue;
                        if (Convert.ToInt32(lockid) == (i - 3) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                    else if (i >= 12 && i < 20)//lock lcu2 
                    {
                        if (!(lockgubun == "2" && acuFamily.familyModel == EModel.ZoneLCU))
                            continue;
                        if (Convert.ToInt32(lockid) == (i - 11) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                }
                if (found)
                    body.Add((byte)0x01);
                else
                    body.Add((byte)0x00);
            }
            #endregion

            #region Device Family 설정
            if (useNew)
            {
                body.Add(Convert.ToByte(10));

                List<DIGET_ACUFamily> lstACUFamilyDevice = stconfig.ListAcuFamily.Where(x => x.familyType == 0).ToList();
                for (int i = 0; i < 10; i++)
                {
                    bool found = false;
                    foreach (DIGET_ACUFamily acuFamily in lstACUFamilyDevice)
                    {
                        string deviceid = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 2, 2);
                        string devicegubun = acuFamily.familyID.ToString().Substring(acuFamily.familyID.ToString().Length - 3, 1);//0:acu, 1:lcu1, 2:lcu2
                        
                        if (acuFamily.familyModel != EModel.OTR600)
                            continue;

                        if (Convert.ToInt32(deviceid) == (i + 1) && acuFamily.useYN == 1)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (found)
                        body.Add((byte)0x01);
                    else
                        body.Add((byte)0x00);
                }

                body.AddRange(new byte[100]);
            }
            #endregion

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETCONFIG_REQ, Encrypt, (int)stconfig.deviceModel, stconfig.deviceID, ClientID, body.ToArray());
        }
        public static byte[] GetDeviceConfig(int DeviceID, EModel EModel, bool Encrypt, int ClientID, int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETCONFIG_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }
        public static byte[] GetDeviceConfig2(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETCONFIG2_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null, 0x00, customType);
        }

        public static byte[] SetDeviceAtt(bool Encrypt, int ClientID, DIGET_DEVICE stattoption)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(stattoption.attType));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stattoption.attRepeat));

            body.AddRange(Utill.ConvertDateTo2ByteArray(stattoption.attWorkInStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(stattoption.attWorkInEnd));

            body.AddRange(Utill.ConvertDateTo2ByteArray(stattoption.attWorkOutStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(stattoption.attWorkOutEnd));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETATTOPTION_REQ, Encrypt, (int)stattoption.deviceModel, stattoption.deviceID, ClientID, body.ToArray(),0x00,stattoption.customType);


        }
        public static byte[] GetDeviceAtt(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETATTOPTION_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }



        public static byte[] SetTimetable(bool Encrypt, int ClientID, DIGET_TIMETABLE timetable,int customType=0)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)timetable.TimetableType);
            body.AddRange(Utill.ConvertDateTo2ByteArray(timetable.VaildTimeStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(timetable.VaildTimeEnd));
            body.Add(Convert.ToByte(timetable.IsLeap));
            body.AddRange(timetable.dataInYear);

            int deviceid = Convert.ToInt32(timetable.deviceuserID);
            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETTIMETABLE_REQ, Encrypt, (int)timetable.deviceModel, deviceid, ClientID, body.ToArray(),0x00,customType);


        }
        public static byte[] GetTimetable(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETTIMETABLE_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }
        public static byte[] SetTimetableType(bool Encrypt, int ClientID, int timetableid, byte[] typedata)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)timetableid);
            body.AddRange(typedata);

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SD_SETTIMETABLETYPE_REQ, Encrypt, ClientID, body.ToArray());
        }
        public static byte[] SetTimetableType(int DeviceID, EModel EModel, bool Encrypt, int timetableid, byte[] typedata)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)timetableid);
            body.AddRange(typedata);
            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETTIMETABLETYPE_REQ, Encrypt, (int)EModel, DeviceID, 0, body.ToArray());
        }
        public static byte[] SetAllTimetableType(int DeviceID, EModel EModel, bool Encrypt, byte[] timetable,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETALLTIMETABLETYPE_REQ, Encrypt, (int)EModel, DeviceID, 0, timetable,0x00,customType);
        }
        public static byte[] UDPSetAllTimetableType(byte[] mac, int DeviceID, EModel EModel, bool Encrypt, byte[] typedata)
        {
            List<byte> body = new List<byte>();
            body.AddRange(mac);
            body.AddRange(typedata);

            return PacketParse.Packing((byte)FPCommand.UDP_SD_SETALLTIMETABLETYPE_REQ, Encrypt, (int)EModel, DeviceID, 0, body.ToArray());
        }
        public static byte[] UDPSetTimetable(byte[] mac, bool Encrypt, int ClientID, DIGET_TIMETABLE timetable)
        {
            List<byte> body = new List<byte>();
            body.AddRange(mac);
            body.Add((byte)timetable.TimetableType);
            body.AddRange(Utill.ConvertDateTo2ByteArray(timetable.VaildTimeStart));
            body.AddRange(Utill.ConvertDateTo2ByteArray(timetable.VaildTimeEnd));
            body.Add(Convert.ToByte(timetable.IsLeap));
            body.AddRange(timetable.dataInYear);

            int deviceid = Convert.ToInt32(timetable.deviceuserID);
            return PacketParse.Packing((byte)FPCommand.UDP_SD_SETTIMETABLE_REQ, Encrypt, (int)timetable.deviceModel, deviceid, ClientID, body.ToArray());
        }
        //public static byte[] UDPSetHardware1(byte[] mac, bool Encrypt, int ClientID, DIGET_UDPHardware1 hardware)
        //{
        //    List<byte> body = new List<byte>();
        //    body.AddRange(mac);
        //    body.Add((byte)hardware.DS_Use);
        //    body.Add((byte)hardware.DS_Type);
        //    body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.DS_Time));
        //    body.Add((byte)hardware.LS_Use);
        //    body.Add((byte)hardware.LS_Type);
        //    body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.LS_Time));
        //    body.Add((byte)hardware.Exit_Use);
        //    body.Add((byte)hardware.Exit_Type);
        //    body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.Exit_Time));
        //    body.Add((byte)hardware.Door_Use);
        //    body.Add((byte)hardware.Door_Type);
        //    body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.Door_Time));

        //    int deviceid = hardware.deviceID;
        //    return PacketParse.Packing((byte)FPCommand.UDP_SD_SETHARDWARE1_REQ, Encrypt, (int)hardware.deviceModel, deviceid, ClientID, body.ToArray());
        //}
        //public static byte[] UDPGetHardware1(byte[] mac, bool Encrypt, int ClientID,int deviceid, EModel deviceModel)
        //{
        //    List<byte> body = new List<byte>();
        //    body.AddRange(mac);
        //    return PacketParse.Packing((byte)FPCommand.UDP_SD_GETHARDWARE1_REQ, Encrypt, (int)deviceModel, deviceid, ClientID, body.ToArray());
        //}
        //public static byte[] UDPSetHardware2(bool Encrypt, int ClientID, DIGET_IPG sthardware, IPG_ZONE_INFO[] IPGZoneArray)
        //{
        //    List<byte> body = new List<byte>();
        //    body.AddRange(Utill.ConvertHexStringToByteArray(sthardware.deviceMAC.Replace(":","")));

        //    foreach (IPG_ZONE_INFO IPGZone in IPGZoneArray)
        //    {
        //        body.Add(Convert.ToByte(IPGZone.useZone));
        //        body.Add(Convert.ToByte((int)IPGZone.zoneType));
        //    }

        //    body.Add(Convert.ToByte(sthardware.useLightBar));
        //    body.Add(Convert.ToByte(sthardware.LightBar_Time));
        //    body.Add(Convert.ToByte(sthardware.useControlEquip));
        //    body.Add(Convert.ToByte(sthardware.controlEquipType));
        //    body.Add(Convert.ToByte(sthardware.controlCalcType));
        //    body.Add(Convert.ToByte(sthardware.controlZoneInfo));

        //    return PacketParse.Packing((byte)FPCommand.UDP_SD_SETHARDWARE2_REQ, Encrypt, (int)sthardware.deviceModel, sthardware.deviceID, ClientID, body.ToArray());
        //}
        public static byte[] UDPGetHardware2(byte[] mac, bool Encrypt, int ClientID, int deviceid, EModel deviceModel)
        {
            List<byte> body = new List<byte>();
            body.AddRange(mac);
            return PacketParse.Packing((byte)FPCommand.UDP_SD_GETHARDWARE2_REQ, Encrypt, (int)deviceModel, deviceid, ClientID, body.ToArray());
        }
        public static byte[] UDPSetHardware4(byte[] mac, bool Encrypt, int ClientID, DIGET_UDPHardware1 hardware)
        {
            List<byte> body = new List<byte>();
            body.AddRange(mac);
            body.Add((byte)hardware.Close_Use);
            body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.Close_Time));
            body.Add((byte)hardware.PressureClose_Use);
            body.AddRange(Utill.ConvertIntTo2ByteArray(hardware.PressureClose_Time));
            body.AddRange(new byte[500]);

            int deviceid = hardware.deviceID;
            return PacketParse.Packing((byte)FPCommand.UDP_SD_SETHARDWARE4_REQ, Encrypt, (int)hardware.deviceModel, deviceid, ClientID, body.ToArray());
        }
        public static byte[] UDPGetHardware4(byte[] mac, bool Encrypt, int ClientID, int deviceid, EModel deviceModel)
        {
            List<byte> body = new List<byte>();
            body.AddRange(mac);
            return PacketParse.Packing((byte)FPCommand.UDP_SD_GETHARDWARE4_REQ, Encrypt, (int)deviceModel, deviceid, ClientID, body.ToArray());
        }
        public static byte[] GetFaceInfo(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETFACEINFO_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);
        }

        public static byte[] SetFaceInfo(bool Encrypt, int ClientID, DIGET_DEVICE stface)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(stface.SECURITY_LEVEL));
            body.Add(Convert.ToByte(stface.TH_ENROLL_INLIER_CNT));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stface.TH_ENROLL_MEDIAN_ERROR));
            body.Add(Convert.ToByte(stface.TH_ENROLL_RIP_ANGLE));
            body.Add(Convert.ToByte(stface.TH_ENROLL_ROP_ANGLE));
            body.Add(Convert.ToByte(stface.TH_ENROLL_EYE_DISTANCE));
            body.Add(Convert.ToByte(stface.TH_ENROLL_PITCH_ANGLE));

            body.Add(Convert.ToByte(stface.TH_INLIER_CNT));
            body.AddRange(Utill.ConvertIntTo2ByteArray(stface.TH_MEDIAN_ERROR));
            body.Add(Convert.ToByte(stface.TH_RIP_ANGLE));
            body.Add(Convert.ToByte(stface.TH_ROP_ANGLE));
            body.Add(Convert.ToByte(stface.TH_EYE_DISTANCE));
            body.Add(Convert.ToByte(stface.TH_PITCH_ANGLE));

            body.Add(Convert.ToByte(stface.TH_IDENTIFICATION_CONFIDENCE));
            body.Add(Convert.ToByte(stface.TH_FEATURE_UPDATE_CONFIDENCE));
            body.Add(Convert.ToByte(stface.TH_FEATURE_STUDY));
            body.Add(Convert.ToByte(stface.TH_MOTION_INIT_FRAMECOUNT));
            body.Add(Convert.ToByte(stface.TH_MOTION_SENSITIVITY));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETFACEINFO_REQ, Encrypt, (int)stface.deviceModel, stface.deviceID, ClientID, body.ToArray(),0x00,stface.customType);

        }

        public static byte[] GetHardwareInfo(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int customType=0)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETHWINFO_REQ, Encrypt, (int)EModel, DeviceID, ClientID,null,0x00,customType);

        }

        public static byte[] SetHardwareInfo(bool Encrypt, int ClientID, DIGET_DEVICE sthardware, List<DIGET_LOCK> lstElevLock=null)
        {
            List<byte> body = new List<byte>();
            
            int cardmemorycount = 0;
            body.Add(Convert.ToByte(sthardware.cardType));
            body.Add(Convert.ToByte(sthardware.cardAuth));
            if (sthardware.cardMemoryCount > 0)
            {
                cardmemorycount = 1;
            }
            body.Add(Convert.ToByte(cardmemorycount));
            if (sthardware.cardMemoryCount > 0)
            {
                body.Add(Convert.ToByte(sthardware.cardMemorySector));
                body.Add(Convert.ToByte(sthardware.cardMemoryBlock));
                body.AddRange(Utill.ConvertIPToByteArray(sthardware.cardMemoryKey));
                body.Add(Convert.ToByte(sthardware.cardMemoryAorB));
            }

            body.Add(Convert.ToByte(sthardware.InputSensor_FS));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_FS_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_EXIT));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_EXIT_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_DS));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_DS_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_Lock));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_Lock_Time));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_FP_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_Temper));
            body.Add(Convert.ToByte(sthardware.OutputRelay1));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.OutputRelay1_Time));
            body.Add(Convert.ToByte(sthardware.OutputRelay2));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.OutputRelay2_Time));
            if (lstElevLock != null)
            {
                body.Add(Convert.ToByte(lstElevLock.Count));
                foreach (DIGET_LOCK elevlock in lstElevLock)
                {
                    body.AddRange(Utill.ConvertIntTo4ByteArray(elevlock.LockID));
                    body.Add(Convert.ToByte(elevlock.useYN));
                    body.AddRange(Utill.ConvertStringToByteArray(elevlock.DeviceName, Define.NAME_SIZE));

                    body.Add(Convert.ToByte(elevlock.OutputRelay1));
                    body.AddRange(Utill.ConvertIntTo2ByteArray(elevlock.OutputRelay1_Time));

                    body.Add(Convert.ToByte(elevlock.accessMode));
                    body.AddRange(new byte[100]); //reserved            
                }
            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETHWINFO_REQ, Encrypt, (int)sthardware.deviceModel, sthardware.deviceID, ClientID, body.ToArray(),0x00,sthardware.customType);
        }

        public static byte[] SetHardwareInfo(bool Encrypt, int ClientID, DIGET_ACU acu)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo4ByteArray(acu.acuID));
            body.AddRange(Utill.ConvertStringToByteArrayIF(acu.acuName, Define.NAME_SIZE));
            body.Add(Convert.ToByte(acu.deviceCount));
            body.AddRange(Utill.ConvertIPToByteArray(acu.swCMSIPAddr));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.swCMSPort));

            body.Add(Convert.ToByte(acu.lstAcuLock[0].useYN));
            body.Add(Convert.ToByte(acu.lstAcuLock[1].useYN));

            body.Add(Convert.ToByte(acu.lstAcuZone[0].useYN));
            body.Add(Convert.ToByte(acu.lstAcuZone[1].useYN));
            body.Add(Convert.ToByte(acu.lstAcuZone[2].useYN));
            body.Add(Convert.ToByte(acu.lstAcuZone[3].useYN));

            body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[0].zoneName, Define.CMS_NAME_SIZE));
            body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[1].zoneName, Define.CMS_NAME_SIZE));
            body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[2].zoneName, Define.CMS_NAME_SIZE));
            body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[3].zoneName, Define.CMS_NAME_SIZE));

            body.Add(Convert.ToByte(acu.lstAcuZone[0].eType));
            body.Add(Convert.ToByte(acu.lstAcuZone[1].eType));
            body.Add(Convert.ToByte(acu.lstAcuZone[2].eType));
            body.Add(Convert.ToByte(acu.lstAcuZone[3].eType));

            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[0].setTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[1].setTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[2].setTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[3].setTime));

            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[0].clearTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[1].clearTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[2].clearTime));
            body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[3].clearTime));

            body.Add(Convert.ToByte(acu.deviceUsedCount));
            body.AddRange(acu.deviceUsed.ToArray());

            //body.Add(Convert.ToByte(acu.lcuCount));
            body.Add(Convert.ToByte(2));

            //for (int count = 0; count < acu.lcuCount; count++)
            for (int count = 0; count < 2; count++)
            {
                body.Add(Convert.ToByte(1)); //SHL 485 Line Number

                body.Add(Convert.ToByte(acu.lstAcuLock[(count * 4) + 2].useYN));
                body.Add(Convert.ToByte(acu.lstAcuLock[(count * 4) + 3].useYN));
                body.Add(Convert.ToByte(acu.lstAcuLock[(count * 4) + 4].useYN));
                body.Add(Convert.ToByte(acu.lstAcuLock[(count * 4) + 5].useYN));

                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 4].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 5].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 6].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 7].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 8].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 9].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 10].useYN));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 11].useYN));

                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 4].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 5].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 6].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 7].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 8].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 9].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 10].zoneName, Define.CMS_NAME_SIZE));
                body.AddRange(Utill.ConvertStringToByteArrayIF(acu.lstAcuZone[(count * 8) + 11].zoneName, Define.CMS_NAME_SIZE));

                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 4].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 5].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 6].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 7].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 8].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 9].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 10].eType));
                body.Add(Convert.ToByte(acu.lstAcuZone[(count * 8) + 11].eType));

                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 4].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 5].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 6].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 7].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 8].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 9].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 10].setTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 11].setTime));

                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 4].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 5].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 6].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 7].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 8].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 9].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 10].clearTime));
                body.AddRange(Utill.ConvertIntTo2ByteArray(acu.lstAcuZone[(count * 8) + 11].clearTime));
            }

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETHWINFO_REQ, Encrypt, (int)EModel.ACU100, acu.acuID, ClientID, body.ToArray());
        }

        public static byte[] SetHardwareInfo(bool Encrypt, int ClientID, DIGET_IPG sthardware, IPG_ZONE_INFO[] IPGZoneArray)
        {
            List<byte> body = new List<byte>();

            body.Add(Convert.ToByte(sthardware.InputSensor_EXIT));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_EXIT_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_DS));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_DS_Time));
            body.Add(Convert.ToByte(sthardware.InputSensor_Lock));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.InputSensor_Lock_Time));
            body.Add(Convert.ToByte(sthardware.OutputRelay1));
            body.AddRange(Utill.ConvertIntTo2ByteArray(sthardware.OutputRelay1_Time));
            body.AddRange(new byte[8]); //reserved

            foreach (IPG_ZONE_INFO IPGZone in IPGZoneArray)
            {
                body.Add(Convert.ToByte(IPGZone.useZone));
                body.AddRange(Utill.ConvertIntTo2ByteArray((int)IPGZone.zoneType));
            }

            body.Add(Convert.ToByte(sthardware.useLightBar));
            body.Add(Convert.ToByte(sthardware.LightBar_Time));
            body.Add(Convert.ToByte(sthardware.useControlEquip));
            body.Add(Convert.ToByte(sthardware.controlEquipType));
            body.Add(Convert.ToByte(sthardware.controlCalcType));
            body.Add(Convert.ToByte(sthardware.controlZoneInfo));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETHWINFO_REQ, Encrypt, (int)sthardware.deviceModel, sthardware.deviceID, ClientID, body.ToArray());
        }
        
        #endregion
        #region 사용자관련
        public static byte[] GetUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, string userid)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertUserIDTo16ByteArray(userid));
            //body.AddRange(Utill.ConvertStringToByteArray(userid, Define.USERID_SIZE, 0X30));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());


        }
        public static byte[] GetAllUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EGetUser type, bool save)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(type));

            //Save (0:조회용, 1:저장용)
            body.Add(Convert.ToByte(save));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETALLUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] GetAllUserStop(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_GETALLUSER_STOP, Encrypt, (int)EModel, DeviceID, ClientID);
        }

        public static byte[] RegUserCS(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EUserType selectType, string userid, bool isTransfer = false)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertUserIDTo16ByteArray(userid));
            body.Add(Convert.ToByte(selectType));
            body.Add(Convert.ToByte(isTransfer));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] RegAllUserCS(int DeviceID, EModel EModel, bool Encrypt, int ClientID, 
            int total, int current, int include, byte[] packet, bool isTransfer = false , bool bAllDel = false)
        {
            List<byte> body = new List<byte>();
            
            body.AddRange(Utill.ConvertIntTo4ByteArray(total));
            body.AddRange(Utill.ConvertIntTo4ByteArray(current));
			body.AddRange(Utill.ConvertIntTo2ByteArray(include));
            body.Add(Convert.ToByte(isTransfer));
            body.Add(Convert.ToByte(bAllDel));
            body.AddRange(packet);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGALLUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        //170111 lms 추가
        public static byte[] RegAllUserSD(int DeviceID, EModel EModel, bool Encrypt, int ClientID,
            int total, int current, byte[] packet, bool isTransfer)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo4ByteArray(total));
            body.AddRange(Utill.ConvertIntTo4ByteArray(current));
            body.Add(Convert.ToByte(isTransfer));
            body.Add(Convert.ToByte(true));//삭제후저장
            body.AddRange(packet);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGALLUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] RegAllUserSD(int DeviceID, EModel EModel, bool Encrypt, int ClientID,
            int total, int current, int included, byte[] packet, bool isTransfer)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo4ByteArray(total));
            body.AddRange(Utill.ConvertIntTo4ByteArray(current));
            body.AddRange(Utill.ConvertIntTo2ByteArray(included));
            body.Add(Convert.ToByte(isTransfer));
            body.Add(Convert.ToByte(true));//삭제후저장
            body.AddRange(packet);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGALLUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] RegUserSD(int DeviceID, EModel EModel, bool Encrypt, int ClientID, DIGET_USERINFO userdata, ERegUserOption eOption = ERegUserOption.ALL)
        {
            List<byte> body = new List<byte>();
            try
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userdata.userID));

                if (EModel == Shsystem.EModel.IF1000)
                    body.AddRange(Utill.ConvertStringToByteArrayIF(userdata.userName, Define.USERNAME_SIZE, 0x20));
                else
                    body.AddRange(Utill.ConvertStringToByteArray(userdata.userName, Define.USERNAME_SIZE, 0x20));

                body.Add(Convert.ToByte(0x00));
                body.AddRange(Utill.ConvertStringToByteArray(userdata.userNumber, Define.USER_NUMBER_SIZE, 0x20));  //보내기는 하지만 사용하지 않음

                byte[] authmethod = Utill.ConvertIntTo2ByteArray((int)userdata.authMethod);
                Array.Reverse(authmethod);
                body.AddRange(authmethod);

                body.Add(Convert.ToByte(userdata.userType));
                body.Add(Convert.ToByte(userdata.guardType));

                body.Add(Convert.ToByte(userdata.setTimeSchedule));

                if (userdata.setTimeSchedule == ESetTimetable.Time)
                {
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeStart));
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeEnd));
                }
                else if (userdata.setTimeSchedule == ESetTimetable.Year)
                {
                    //ScheduleDataCount
                    if (userdata.isLeap)
                    {
                        body.Add(Convert.ToByte(true));
                        if (userdata.scheduleData == null)
                            userdata.scheduleData = new byte[366 * 2];
                    }
                    else
                    {
                        body.Add(Convert.ToByte(false));
                        if (userdata.scheduleData == null)
                            userdata.scheduleData = new byte[365 * 2];
                    }

                    body.AddRange(userdata.scheduleData);
                }
                body.AddRange(Utill.ConvertStringToByteArray(userdata.authPW, Define.USER_PASSWORD_SIZE));
                body.Add(Convert.ToByte(userdata.uniquePW));

                if (eOption == ERegUserOption.OnlyCard)
                {
                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userCardCount == 0 && fpcount > 0)
                    {
                        string card = userdata.userID;
                        card = card.Insert(0, "04");

                        byte[] cardData = ASCIIEncoding.ASCII.GetBytes(card);

                        body.Add(Convert.ToByte(1));
                        byte[] temprf = Enumerable.Concat(cardData, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - cardData.Length)).ToArray();
                        body.AddRange(temprf);
                    }
                    else
                    {
                        body.Add(Convert.ToByte(userdata.userCardCount));
                        if (userdata.userCardNo1.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                            body.AddRange(temprf);
                        }

                        if (userdata.userCardNo2.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                            body.AddRange(temprf);
                        }
                    }

                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)
                    body.Add(Convert.ToByte(0));
                }
                else if (eOption == ERegUserOption.FillCard)
                {

                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userCardCount == 0 && fpcount > 0)
                    {
                        string card = userdata.userID;
                        card = card.Insert(0, "04");

                        byte[] cardData = ASCIIEncoding.ASCII.GetBytes(card);

                        body.Add(Convert.ToByte(1));
                        byte[] temprf = Enumerable.Concat(cardData, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - cardData.Length)).ToArray();
                        body.AddRange(temprf);
                    }
                    else
                    {
                        body.Add(Convert.ToByte(userdata.userCardCount));
                        if (userdata.userCardNo1.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                            body.AddRange(temprf);
                        }

                        if (userdata.userCardNo2.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                            body.AddRange(temprf);
                        }
                    }

                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)
                    if (EModel == Shsystem.EModel.OTR620 || EModel == Shsystem.EModel.IPG100)
                    {
                        body.Add(Convert.ToByte(0));
                    }
                    else
                    {
                        body.Add(Convert.ToByte(fpcount));

                        if (userdata.userFpdata1.Length > 0
                            && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata1);


                        if (userdata.userFpdata2.Length > 0
                            && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata2);
                    }
                }
                else
                {
                    body.Add(Convert.ToByte(userdata.userCardCount));
                    if (userdata.userCardNo1.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                        body.AddRange(temprf);
                    }

                    if (userdata.userCardNo2.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                        body.AddRange(temprf);
                    }


                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)

                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;
                    if (EModel == Shsystem.EModel.OTR620 || EModel == Shsystem.EModel.IPG100)
                    {
                        body.Add(Convert.ToByte(0));
                    }
                    else
                    {
                        body.Add(Convert.ToByte(fpcount));

                        if (userdata.userFpdata1.Length > 0
                            && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata1);


                        if (userdata.userFpdata2.Length > 0
                            && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata2);
                    }
                }

                body.Add(Convert.ToByte(userdata.Face_Type));


                if (EModel.MBIO2000 != EModel && EModel.MBIO3000 != EModel)
                {
                    body.Add(Convert.ToByte(0));
                }
                else
                {
                    body.Add(Convert.ToByte(userdata.userFaceCount));

                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(Utill.ConvertIntTo2ByteArray(userdata.userFaceThumbnail[i].Length));
                    }
                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(userdata.userFaceThumbnail[i]);
                    }
                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(userdata.userFacedata[i]);
                    }
                }

                body.Add(Convert.ToByte(userdata.isTransfer));
            }
            catch (Exception ex)
            {
                LogFile("DigetSDK", "RegUserSD 오류 " + ex.Message + " " + ex.StackTrace);
                                
            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] RegUserSDForElev(int DeviceID, EModel EModel, bool Encrypt, int ClientID, DIGET_USERINFO userdata
            , List<int> deviceList, ERegUserOption eOption = ERegUserOption.ALL)
        {
            List<byte> body = new List<byte>();
            try
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userdata.userID));

                if (EModel == Shsystem.EModel.IF1000)
                    body.AddRange(Utill.ConvertStringToByteArrayIF(userdata.userName, Define.USERNAME_SIZE, 0x20));
                else
                    body.AddRange(Utill.ConvertStringToByteArray(userdata.userName, Define.USERNAME_SIZE, 0x20));

                body.Add(Convert.ToByte(0x00));
                body.AddRange(Utill.ConvertStringToByteArray(userdata.userNumber, Define.USER_NUMBER_SIZE, 0x20));  //보내기는 하지만 사용하지 않음

                byte[] authmethod = Utill.ConvertIntTo2ByteArray((int)userdata.authMethod);
                Array.Reverse(authmethod);
                body.AddRange(authmethod);

                body.Add(Convert.ToByte(userdata.userType));
                body.Add(Convert.ToByte(userdata.guardType));

                body.Add(Convert.ToByte(userdata.setTimeSchedule));

                if (userdata.setTimeSchedule == ESetTimetable.Time)
                {
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeStart));
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeEnd));
                }
                else if (userdata.setTimeSchedule == ESetTimetable.Year)
                {
                    //ScheduleDataCount
                    if (userdata.isLeap)
                    {
                        body.Add(Convert.ToByte(true));
                        if (userdata.scheduleData == null)
                            userdata.scheduleData = new byte[366 * 2];
                    }
                    else
                    {
                        body.Add(Convert.ToByte(false));
                        if (userdata.scheduleData == null)
                            userdata.scheduleData = new byte[365 * 2];
                    }

                    body.AddRange(userdata.scheduleData);
                }
                body.AddRange(Utill.ConvertStringToByteArray(userdata.authPW, Define.USER_PASSWORD_SIZE));
                body.Add(Convert.ToByte(userdata.uniquePW));

                if (eOption == ERegUserOption.OnlyCard)
                {
                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userCardCount == 0 && fpcount > 0)
                    {
                        string card = userdata.userID;
                        card = card.Insert(0, "04");

                        byte[] cardData = ASCIIEncoding.ASCII.GetBytes(card);

                        body.Add(Convert.ToByte(1));
                        byte[] temprf = Enumerable.Concat(cardData, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - cardData.Length)).ToArray();
                        body.AddRange(temprf);
                    }
                    else
                    {
                        body.Add(Convert.ToByte(userdata.userCardCount));
                        if (userdata.userCardNo1.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                            body.AddRange(temprf);
                        }

                        if (userdata.userCardNo2.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                            body.AddRange(temprf);
                        }
                    }

                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)
                    body.Add(Convert.ToByte(0));
                }
                else if (eOption == ERegUserOption.FillCard)
                {

                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userCardCount == 0 && fpcount > 0)
                    {
                        string card = userdata.userID;
                        card = card.Insert(0, "04");

                        byte[] cardData = ASCIIEncoding.ASCII.GetBytes(card);

                        body.Add(Convert.ToByte(1));
                        byte[] temprf = Enumerable.Concat(cardData, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - cardData.Length)).ToArray();
                        body.AddRange(temprf);
                    }
                    else
                    {
                        body.Add(Convert.ToByte(userdata.userCardCount));
                        if (userdata.userCardNo1.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                            body.AddRange(temprf);
                        }

                        if (userdata.userCardNo2.Length > 0)
                        {
                            byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                            body.AddRange(temprf);
                        }
                    }

                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)
                    if (EModel == Shsystem.EModel.OTR620 || EModel == Shsystem.EModel.IPG100)
                    {
                        body.Add(Convert.ToByte(0));
                    }
                    else
                    {
                        body.Add(Convert.ToByte(fpcount));

                        if (userdata.userFpdata1.Length > 0
                            && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata1);


                        if (userdata.userFpdata2.Length > 0
                            && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata2);
                    }
                }
                else
                {
                    body.Add(Convert.ToByte(userdata.userCardCount));
                    if (userdata.userCardNo1.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                        body.AddRange(temprf);
                    }

                    if (userdata.userCardNo2.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                        body.AddRange(temprf);
                    }


                    body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)

                    int fpcount = 0;
                    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                        fpcount++;

                    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                        fpcount++;
                    if (EModel == Shsystem.EModel.OTR620 || EModel == Shsystem.EModel.IPG100)
                    {
                        body.Add(Convert.ToByte(0));
                    }
                    else
                    {
                        body.Add(Convert.ToByte(fpcount));

                        if (userdata.userFpdata1.Length > 0
                            && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata1);


                        if (userdata.userFpdata2.Length > 0
                            && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                            body.AddRange(userdata.userFpdata2);
                    }
                }

                body.Add(Convert.ToByte(userdata.Face_Type));


                if (EModel.MBIO2000 != EModel && EModel.MBIO3000 != EModel)
                {
                    body.Add(Convert.ToByte(0));
                }
                else
                {
                    body.Add(Convert.ToByte(userdata.userFaceCount));

                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(Utill.ConvertIntTo2ByteArray(userdata.userFaceThumbnail[i].Length));
                    }
                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(userdata.userFaceThumbnail[i]);
                    }
                    for (int i = 0; i < userdata.userFaceCount; i++)
                    {
                        body.AddRange(userdata.userFacedata[i]);
                    }
                }

                body.Add(Convert.ToByte(userdata.isTransfer));
                int authority = 0;
                foreach (int deviceID in deviceList)
                {
                    int temp = deviceID % 100;
                    switch (temp)
                    {
                        case 01: authority = authority | (0x01 << 0); break;
                        case 02: authority = authority | (0x01 << 1); break;
                        case 03: authority = authority | (0x01 << 2); break;
                        case 04: authority = authority | (0x01 << 3); break;
                        case 05: authority = authority | (0x01 << 4); break;
                        case 06: authority = authority | (0x01 << 5); break;
                        case 07: authority = authority | (0x01 << 6); break;
                        case 08: authority = authority | (0x01 << 7); break;
                        case 09: authority = authority | (0x01 << 8); break;
                        case 10: authority = authority | (0x01 << 9); break;
                        case 11: authority = authority | (0x01 << 10); break;
                        case 12: authority = authority | (0x01 << 11); break;
                        case 13: authority = authority | (0x01 << 12); break;
                        case 14: authority = authority | (0x01 << 13); break;
                        case 15: authority = authority | (0x01 << 14); break;
                        case 16: authority = authority | (0x01 << 15); break;
                        case 17: authority = authority | (0x01 << 16); break;
                        case 18: authority = authority | (0x01 << 17); break;
                        case 19: authority = authority | (0x01 << 18); break;
                        case 20: authority = authority | (0x01 << 19); break;
                        case 21: authority = authority | (0x01 << 20); break;
                        case 22: authority = authority | (0x01 << 21); break;
                        case 23: authority = authority | (0x01 << 22); break;
                        case 24: authority = authority | (0x01 << 23); break;
                        case 25: authority = authority | (0x01 << 24); break;
                        case 26: authority = authority | (0x01 << 25); break;
                        case 27: authority = authority | (0x01 << 26); break;
                        case 28: authority = authority | (0x01 << 27); break;
                        case 29: authority = authority | (0x01 << 28); break;
                        case 30: authority = authority | (0x01 << 29); break;
                        case 31: authority = authority | (0x01 << 30); break;
                        case 32: authority = authority | (0x01 << 31); break;
                        
                        default: break;
                    }
                }

                body.AddRange(BitConverter.GetBytes(authority).Reverse());//4byte
                body.AddRange(new byte[4]);
                body.AddRange(new byte[300]);
            }
            catch (Exception ex)
            {
                LogFile("DigetSDK", "RegUserSD 오류 " + ex.Message + " " + ex.StackTrace);

            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] RegUserSDForACU(int DeviceID, EModel EModel, bool Encrypt, int ClientID, DIGET_USERINFO userdata, List<int> deviceList)
        {
            List<byte> body = new List<byte>();
            try
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userdata.userID));
                body.AddRange(Utill.ConvertStringToByteArrayIF(userdata.userName, Define.USERNAME_SIZE, 0x20));
                body.Add(Convert.ToByte(0x00));
                body.AddRange(Utill.ConvertStringToByteArray(userdata.userNumber, Define.USER_NUMBER_SIZE, 0x20));  //보내기는 하지만 사용하지 않음

                byte[] authmethod = Utill.ConvertIntTo2ByteArray((int)userdata.authMethod);
                Array.Reverse(authmethod);
                body.AddRange(authmethod);

                body.Add(Convert.ToByte(userdata.userType));
                body.Add(Convert.ToByte(userdata.guardType));

                body.Add(Convert.ToByte(userdata.setTimeSchedule));

                if (userdata.setTimeSchedule == ESetTimetable.Time)
                {
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeStart));
                    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeEnd));
                }

                int fpcount = 0;
                if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
                    fpcount++;

                if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
                    fpcount++;

                if (userdata.userCardCount == 0 && fpcount > 0)
                {
                    string card = userdata.userID;
                    card = card.Insert(0, "04");

                    byte[] cardData = ASCIIEncoding.ASCII.GetBytes(card);

                    body.Add(Convert.ToByte(1));
                    byte[] temprf = Enumerable.Concat(cardData, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - cardData.Length)).ToArray();
                    body.AddRange(temprf);
                }
                else
                {
                    body.Add(Convert.ToByte(userdata.userCardCount));
                    if (userdata.userCardNo1.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
                        body.AddRange(temprf);
                    }

                    if (userdata.userCardNo2.Length > 0)
                    {
                        byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
                        body.AddRange(temprf);
                    }
                }

                body.Add(Convert.ToByte(userdata.isTransfer));

                int authority = 0;
                foreach (int deviceID in deviceList)
                {
                    int temp = deviceID % 100000;
                    switch (temp)
                    {
                        case 10101: authority = authority | (0x01 << 0); break;
                        case 10102: authority = authority | (0x01 << 1); break;
                        case 10103: authority = authority | (0x01 << 2); break;
                        case 10104: authority = authority | (0x01 << 3); break;
                        case 10105: authority = authority | (0x01 << 4); break;
                        case 10106: authority = authority | (0x01 << 5); break;
                        case 10107: authority = authority | (0x01 << 6); break;
                        case 10108: authority = authority | (0x01 << 7); break;
                        case 10109: authority = authority | (0x01 << 8); break;
                        case 10110: authority = authority | (0x01 << 9); break;
                        default: break;
                    }
                }

                body.AddRange(BitConverter.GetBytes(authority).Reverse());
                body.AddRange(new byte[300]);
            }
            catch (Exception ex)
            {
                LogFile("DigetSDK", "RegUserSD 오류 " + ex.Message + " " + ex.StackTrace);

            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGUSER_ACU_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        private static Object logthisLock = new Object();
        public static void LogFile(string fileName, string LogMessage)
        {
            string fullpath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\" + fileName + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

            lock (logthisLock)
            {
                FileStream fsException = null;
                StreamWriter swException = null;

                try
                {
                    fsException = new FileStream(fullpath, FileMode.Append);
                    swException = new StreamWriter(fsException, System.Text.Encoding.Default);
                    swException.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff") + "] " + LogMessage);
                }
                catch (Exception ex)
                { }
                finally
                {
                    if (swException != null)
                        swException.Close();

                    if (fsException != null)
                        fsException.Close();
                }
            }
        }

        #region getUserCRC(Unused)
        //public static int getUserCRC(DIGET_USERINFO userdata)
        //{
        //    List<byte> body = new List<byte>();

        //    body.AddRange(Utill.ConvertUserIDTo16ByteArray(userdata.userID));

        //    body.AddRange(Utill.ConvertStringToByteArray(userdata.userName, Define.USERNAME_SIZE, 0x20));

        //    body.Add(Convert.ToByte(userdata.departmentID));
        //    body.AddRange(Utill.ConvertStringToByteArray(userdata.userNumber, Define.USER_NUMBER_SIZE, 0x20));  //보내기는 하지만 사용하지 않음

        //    byte[] authmethod = Utill.ConvertIntTo2ByteArray((int)userdata.authMethod);
        //    Array.Reverse(authmethod);
        //    body.AddRange(authmethod);

        //    body.Add(Convert.ToByte(userdata.userType));
        //    body.Add(Convert.ToByte(userdata.guardType));

        //    body.Add(Convert.ToByte(userdata.setTimeSchedule));
        //    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeStart));
        //    body.AddRange(Utill.ConvertDateTo6ByteArray(userdata.validTimeEnd));

        //    if (userdata.isLeap)
        //    {
        //        body.Add(Convert.ToByte(true));
        //        if (userdata.scheduleData == null)
        //            userdata.scheduleData = new byte[366 * 2];
        //    }
        //    else
        //    {
        //        body.Add(Convert.ToByte(false));
        //        if (userdata.scheduleData == null)
        //            userdata.scheduleData = new byte[365 * 2];
        //    }

        //    body.AddRange(userdata.scheduleData);

        //    body.AddRange(Utill.ConvertStringToByteArray(userdata.authPW, Define.USER_PASSWORD_SIZE));
        //    body.Add(Convert.ToByte(userdata.uniquePW));

        //    body.Add(Convert.ToByte(userdata.userCardCount));
        //    if (userdata.userCardNo1.Length > 0)
        //    {
        //        byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
        //        body.AddRange(temprf);
        //    }

        //    if (userdata.userCardNo2.Length > 0)
        //    {
        //        byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
        //        body.AddRange(temprf);
        //    }


        //    //body.Add(Convert.ToByte(0X01));  //FPTYPE 현재 사용안함(제거)

        //    int fpcount = 0;
        //    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
        //        fpcount++;

        //    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
        //        fpcount++;

        //    body.Add(Convert.ToByte(fpcount));

        //    if (userdata.userFpdata1.Length > 0
        //        && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
        //        body.AddRange(userdata.userFpdata1);


        //    if (userdata.userFpdata2.Length > 0
        //        && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
        //        body.AddRange(userdata.userFpdata2);


        //    //body.Add(Convert.ToByte(userdata.Face_Type));

        //    //얼굴 값은 우선 무시 170330 ksw
        //    //body.Add(Convert.ToByte(0));
        //    //if (EModel.IF1000 == EModel || EModel.SHF2000 == EModel ||
        //    //    EModel.SHF2000N == EModel || EModel.SHF3000 == EModel)
        //    //{
        //    //    body.Add(Convert.ToByte(0));
        //    //}
        //    //else
        //    //{
        //    //    body.Add(Convert.ToByte(userdata.userFaceCount));

        //    //    for (int i = 0; i < userdata.userFaceCount; i++)
        //    //    {
        //    //        body.AddRange(Utill.ConvertIntTo2ByteArray(userdata.userFaceThumbnail[i].Length));
        //    //    }
        //    //    for (int i = 0; i < userdata.userFaceCount; i++)
        //    //    {
        //    //        body.AddRange(userdata.userFaceThumbnail[i]);
        //    //    }
        //    //    for (int i = 0; i < userdata.userFaceCount; i++)
        //    //    {
        //    //        body.AddRange(userdata.userFacedata[i]);
        //    //    }
        //    //}

        //    body.Add(Convert.ToByte(userdata.isTransfer));

        //    return CRC.CalcCrc16(0xFFFF, body.ToArray(), body.ToArray().Length);
        //}

        //public static int getSimpleUserCRC(DIGET_USERINFO userdata)
        //{
        //    List<byte> body = new List<byte>();

        //    body.AddRange(Utill.ConvertUserIDTo16ByteArray(userdata.userID));

        //    body.AddRange(Utill.ConvertStringToByteArray(userdata.authPW, Define.USER_PASSWORD_SIZE));

        //    body.Add(Convert.ToByte(userdata.userCardCount));
        //    if (userdata.userCardNo1.Length > 0)
        //    {
        //        byte[] temprf = Enumerable.Concat(userdata.userCardNo1, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo1.Length)).ToArray();
        //        body.AddRange(temprf);
        //    }

        //    if (userdata.userCardNo2.Length > 0)
        //    {
        //        byte[] temprf = Enumerable.Concat(userdata.userCardNo2, Enumerable.Repeat<Byte>(0, Define.RFID_SIZE - userdata.userCardNo2.Length)).ToArray();
        //        body.AddRange(temprf);
        //    }

        //    int fpcount = 0;
        //    if (userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
        //        fpcount++;

        //    if (userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
        //        fpcount++;

        //    body.Add(Convert.ToByte(fpcount));

        //    if (userdata.userFpdata1.Length > 0
        //        && userdata.userFpdata1.All(singleByte => singleByte == 0) == false)
        //        body.AddRange(userdata.userFpdata1);


        //    if (userdata.userFpdata2.Length > 0
        //        && userdata.userFpdata2.All(singleByte => singleByte == 0) == false)
        //        body.AddRange(userdata.userFpdata2);

        //    return CRC.CalcCrc16(0xFFFF, body.ToArray(), body.ToArray().Length);
        //}
        #endregion


        public static byte[] DelMultiUserRes(int DeviceID, EModel EModel, bool Encrypt, int ClientID, List<string> userids,byte resultdata)
        {
            List<byte> body = new List<byte>();

            foreach (string userID in userids)
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userID));
            }
            body.InsertRange(0, Utill.ConvertIntTo2ByteArray(userids.Count));
            body.Add((byte)resultdata);

            byte[] result = PacketParse.Packing((byte)FPCommand.TCP_DS_MULT_DELUSER_RES, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());

            return result;
        }
        public static byte[] DelUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, string userid)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertUserIDTo16ByteArray(userid));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_DELUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] DelMultiUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, List<string> userids)
        {
            List<byte> body = new List<byte>();

            foreach (string userID in userids)
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userID));
            }
            body.InsertRange(0, Utill.ConvertIntTo2ByteArray(userids.Count));

            byte[] result = PacketParse.Packing((byte)FPCommand.TCP_SD_MULT_DELUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());

            return result;
        }

        public static byte[][] DelMultiUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, string[] userids)
        {
            List<byte> body = new List<byte>();
            List<byte[]> bodyList = new List<byte[]>();
            int count = 0;
            do
            {
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userids[count++]));
                if (count % 30 == 0)
                {
                    body.InsertRange(0, Utill.ConvertIntTo2ByteArray(30));
                    bodyList.Add(body.ToArray());
                    body.Clear();
                }
                else if (count == userids.Length)
                {
                    body.InsertRange(0, Utill.ConvertIntTo2ByteArray(count % 30));
                    bodyList.Add(body.ToArray());
                }
            } while (count < userids.Length);

            byte[][] result = new byte[bodyList.Count][];

            for (int index = 0; index < bodyList.Count; index++)
            {
                result[index] = PacketParse.Packing((byte)FPCommand.TCP_SD_MULT_DELUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, bodyList[index]);
            }

            return result;
        }

        public static byte[] DelAllUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EInitUser type)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(type));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_DELALLUSER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());

        }

        public static byte[] SetUserRelease(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EToRelease type)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(type));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_USERRELEASE_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());

        }

        public static byte[] StopRegAllUser(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGALLUSER_STOP, Encrypt, (int)EModel, DeviceID, ClientID);
        }

        public static byte[] RegAllUserRes(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EResult res,int customType)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_DS_REGALLUSER_RES, Encrypt, (int)EModel, DeviceID, ClientID, new byte[]{(byte)res, 0x00, 0x00, 0x00, 0x00},0x00,customType);
        }

        public static byte[] SetPhonebook(int DeviceID, EModel EModel, string userid, string loginid, string infoname, 
            string infoip, string mobileip, int vport, int aport, bool isinfo, bool Encrypt, int ClientID,int hangul=0)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertUserIDTo16ByteArray(userid));
            body.AddRange(Utill.ConvertStringToByteArray(loginid, Define.USERID_SIZE));
            if(hangul==0) //utf-8(기존)
                body.AddRange(Utill.ConvertStringToByteArray(infoname, Define.USERNAME_SIZE, 0x20));
            else
                body.AddRange(Utill.ConvertStringToByteArrayIF(infoname, Define.USERNAME_SIZE, 0x20));

            if (infoip == "")
                infoip = "000.000.000.000";

            body.AddRange(Utill.ConvertIPToByteArray(infoip));

            if (mobileip == "")
                mobileip = "000.000.000.000";

            body.AddRange(Utill.ConvertIPToByteArray(mobileip));
            body.AddRange(Utill.ConvertIntTo2ByteArray(vport));
            body.AddRange(Utill.ConvertIntTo2ByteArray(aport));
            body.Add(Convert.ToByte(isinfo));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETFACESEEINFO_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] SetPhonebookList(int DeviceID, EModel EModel, int total, int current, byte[] faceseeInfo, bool Encrypt, int ClientID)
        {
            List<byte> body = new List<byte>();

            body.AddRange(Utill.ConvertIntTo2ByteArray(total));
            body.AddRange(Utill.ConvertIntTo2ByteArray(current));
            body.AddRange(faceseeInfo);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETFACESEELIST_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] SetDeviceList(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            return PacketParse.Packing((byte)FPCommand.TCP_SM_SETDEVICELIST_REQ, Encrypt, (int)EModel, DeviceID, ClientID);
        }

        public static byte[] SetResult(FPCommand comm, int DeviceID, EModel EModel, EResult result, bool Encrypt, int ClientID)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(result));

            return PacketParse.Packing((byte)comm, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        #endregion
        #region 장치 인증 관련
        public static byte[] GetFaceImage(Int64 accessKey, bool Encrypt, int ClientID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo8ByteArray(accessKey));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GETFACECAPTURE_REQ, Encrypt, ClientID, body.ToArray());
        }

        public static byte[] parseStatusInfoToPacket(bool Encrypt, EModel eModel, int deviceID, DIGET_DEVICESTATUS status)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertHexStringToByteArray(status.MAC)); //MAC
            body.AddRange(Utill.ConvertIntTo4ByteArray(status.DeviceID)); //ID
            body.Add((byte)status.LockStatus);//Lockstatus
            body.Add((byte)status.ExitButton);//ExitStatus
            body.Add((byte)status.CaseStatus);//CaseStatus
            body.Add((byte)status.DoorRunMode);//DoorStatus
            body.Add((byte)status.AlarmStatus);//AlarmStatus
            body.AddRange(Utill.ConvertIntTo2ByteArray(status.Interval));//Interval
            body.Add((byte)status.Type1);//Model
            body.AddRange(Utill.ConvertStringToByteArray(status.MAC, 12)); //Version
            body.AddRange(Utill.ConvertDateTo7ByteArray(status.Build)); //BuildDate

            return PacketParse.Packing((byte)FPCommand.TCP_DS_DEVICESTATUSINFO, Encrypt, (int)eModel, deviceID, body.ToArray());
        }
        
        #endregion
        #region 알람 관련
        public static byte[] SetWaveAlram(bool Encrypt, int ClientID, EAlarm alarm, string firstDeviceMac)
        {
            List<byte> body = new List<byte>();

            body.Add((byte)alarm);
            body.AddRange(Utill.ConvertHexStringToByteArray(firstDeviceMac));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SD_WAVEALARM_REQ, Encrypt, ClientID, body.ToArray());

        }
        public static byte[] SetWaveAlram(bool Encrypt, int ClientID, int deviceID, EModel model, EAlarm alarm, string firstDeviceMac)
        {
            List<byte> body = new List<byte>();

            body.Add((byte)alarm);
            body.AddRange(Utill.ConvertHexStringToByteArray(firstDeviceMac));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_SD_WAVEALARM_REQ, Encrypt, ClientID, deviceID, model, body.ToArray());

        }
        #endregion
        #region 관리소프트웨어 설정 관련
        public static byte[] SetClientOption(bool Encrypt, int ClientID)
        {
            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_SYNCOPTION_DB_REQ, Encrypt, ClientID);
        }
        #endregion

        public static byte[] SetEtcReq(int DeviceID, EModel EModel, bool Encrypt, int ClientID)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)0x01);
            for(int i=0;i<800;i++)
                body.Add((byte)0x00);

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETETC_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] AddGroup(int DeviceID, EModel EModel, bool Encrypt, int ClientID, int groupID, EZoneType groupType)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo4ByteArray(groupID));
            body.Add(Convert.ToByte(groupType));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_ADDGROUP_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        public static byte[] DelGroup(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EGroupCommand groupComm, int groupID)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(groupComm));
            body.AddRange(Utill.ConvertIntTo4ByteArray(groupID));
            
            return PacketParse.Packing((byte)FPCommand.TCP_SD_DELGROUP_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }

        #region 대유 게이트웨이 관련
        public static byte[] GatewayInformation(bool Encrypt, int ClientID, string gatewayID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_INFORMATION, Encrypt, ClientID, body.ToArray());
        }

        #region IR_CONTROL
        public static byte[] GatewayIRControl(bool Encrypt, int ClientID, string gatewayID, string irID, int onValue)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));
            body.AddRange(Utill.ConvertStringToByteArrayIF(irID, 4));
            body.AddRange(Utill.ConvertStringToByteArrayIF(string.Format("{0:D2}", onValue), 2));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_IR_CONTROL, Encrypt, ClientID, body.ToArray());
        }

        public static byte[] GatewayIRControl(bool Encrypt, int ClientID, string gatewayID, string irID, bool isCool, int degree)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));
            body.AddRange(Utill.ConvertStringToByteArrayIF(irID, 4));
            if (isCool)
                body.Add((byte)(0x32));
            else
                body.Add((byte)(0x46));
            body.AddRange(Utill.ConvertStringToByteArrayIF((degree % 10).ToString(), 1));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_IR_CONTROL, Encrypt, ClientID, body.ToArray());
        }
        #endregion
        #region REGISTRATION
        public static byte[] GatewayRegistration(bool Encrypt, int ClientID, string gatewayID, string nodeID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));
            body.AddRange(Utill.ConvertStringToByteArrayIF(nodeID, 4));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_REGISTRATION, Encrypt, ClientID, body.ToArray());
        }

        public static byte[] GatewayExpireRegistration(bool Encrypt, int ClientID, string gatewayID, string nodeID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));
            body.AddRange(Utill.ConvertStringToByteArrayIF(nodeID, 4));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_EXPIRE_REGISTRATION, Encrypt, ClientID, body.ToArray());
        }
        #endregion
        #region PROVISION
        public static byte[] GatewayProvisionAdd(bool Encrypt, int ClientID, string gatewayID)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertStringToByteArrayIF(gatewayID, 16));

            return PacketParse.PackingOnlyCS((byte)FPCommand.TCP_CS_GATEWAY_PROVISION, Encrypt, ClientID, body.ToArray());
        }
        #endregion
        #endregion

        #region 지문등록모드
        public static byte[] SetEnrollMode(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EEnrollMode enrollMode)
        {
            List<byte> body = new List<byte>();
            body.Add(Convert.ToByte(enrollMode));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_SETENROLLMODE_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        #endregion

        public static byte[] SD_RegUserRes(int DeviceID, EModel EModel, bool Encrypt, int ClientID, EResult res, string userID = "")
        {
            List<byte> body = new List<byte>();
            body.Add((byte)res);
            if (!string.IsNullOrEmpty(userID))
                body.AddRange(Utill.ConvertUserIDTo16ByteArray(userID));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_REGUSER_RES, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        #region 국민은행
        public static byte[] SetConfigKBReq(int DeviceID, EModel EModel, bool Encrypt, int ClientID,int start, int end)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo2ByteArray(start));
            body.AddRange(Utill.ConvertIntTo2ByteArray(end));

            return PacketParse.Packing((byte)FPCommand.TCP_SD_KB_SETCONFIG_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] SetDisableAuthorityKBReq(int DeviceID, EModel EModel, bool Encrypt, int ClientID, int GuardType, List<string> lstuserNumber)
        {
            List<byte> body = new List<byte>();
            body.Add((byte)GuardType);
            body.AddRange(Utill.ConvertIntTo2ByteArray(lstuserNumber.Count));
            for (int i = 0; i < lstuserNumber.Count; i++)
            {
                body.AddRange(Utill.ConvertStringToByteArray(lstuserNumber[i], 7, 0x20));  //보내기는 하지만 사용하지 않음
            }
            return PacketParse.Packing((byte)FPCommand.TCP_SD_KB_DISABLEAUTHORITY_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        public static byte[] SetBRNMasterKBReq(int DeviceID, EModel EModel, bool Encrypt, int ClientID, List<string> lstuserId)
        {
            List<byte> body = new List<byte>();
            body.AddRange(Utill.ConvertIntTo2ByteArray(lstuserId.Count));
            if(lstuserId.Count > 0)
            {
                for (int i = 0; i < lstuserId.Count; i++)
                {
                    body.AddRange(Utill.ConvertStringToByteArray(lstuserId[i].ToString(), 7, 0x20));
                    //body.AddRange(Utill.ConvertHexStringToByteArray(Utill. ));  //유저아이디를 바디에 삽입
                }
            }

           
            return PacketParse.Packing((byte)FPCommand.TCP_SD_KB_SETBRNMASTER_REQ, Encrypt, (int)EModel, DeviceID, ClientID, body.ToArray());
        }
        #endregion
    }
}
