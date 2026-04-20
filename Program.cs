/*=========================================================================================
'   Author :  Bella
'
'   Company:  SHSystem
'
'   Date   :  November 1, 2015
'   
'   Comment:  다이제 서버 콘솔 시작 클래스
'=========================================================================================*/

using SuperSocket.SocketBase;
using SuperSocket.SocketEngine;
using SuperSocket.SocketService;
using System;
using System.Runtime.InteropServices;
using System.ServiceProcess;

namespace Server
{
    class Program
    {
        private static bool setConsoleColor;    //콘솔에 출력되는 폰트 컬러

        /// <summary>
        /// 폰트 컬러 체크
        /// </summary>
        static void CheckCanSetConsoleColor()
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.ResetColor();
                setConsoleColor = true;
            }
            catch
            {
                setConsoleColor = false;
            }
        }

        /// <summary>
        /// 폰트 컬러 세팅
        /// </summary>
        /// <param name="color">폰트 컬러</param>
        private static void SetConsoleColor(ConsoleColor color)
        {
            if (setConsoleColor)
                Console.ForegroundColor = color;
        }

        /// <summary>
        /// 메인
        /// </summary>
        /// <param name="args">r(콘솔실행)  i(윈도우서비스 설치)  u(윈도우서비스 삭제)</param>
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to KTT2.0 ServerService!");

            //전처리, 디버깅일떄는 무조건 콘솔로 운영되며 릴리즈모드에서만 3가지 argument 받아서 타입별로 실행 됨
#if Debug
            RunAsConsole();
#else
            if (!Environment.UserInteractive)//Windows Service
            {
                RunAsService();
                return;
            }

            SetConsoleIcon(Properties.Resources.ProgramIcon_server);
            RunAsConsole();
            string exeArg = string.Empty;
            if (args == null || args.Length < 1)
            {
                Console.WriteLine("Welcome to SuperSocket SocketService!");

                Console.WriteLine("Please press a key to continue...");
                Console.WriteLine("-[r]: Run this application as a console application;");
                Console.WriteLine("-[i]: Install this application as a Windows Service;");
                Console.WriteLine("-[u]: Uninstall this Windows Service application;");

                //Run("r", null);
                while (true)
                {
                    exeArg = Console.ReadKey().KeyChar.ToString();
                    Console.WriteLine();

                    if (Run(exeArg, null))
                        break;
                }
            }
            else
            {
                exeArg = args[0];

                if (!string.IsNullOrEmpty(exeArg))
                    exeArg = exeArg.TrimStart('-');

                Run(exeArg, args);
            }

#endif

        }

        private static bool Run(string exeArg, string[] startArgs)
        {
            
            switch (exeArg.ToLower())
            {

                case ("i"):
                    SelfInstaller.InstallMe();
                    SelfInstaller.FireWellAuthorize("KTTelecop Integrated Server");
                    SelfInstaller.SetRecoveryOptions("KTTelecop Integrated Server");
                    //Console.ReadKey();
                    return true;

                case ("u"):
                    SelfInstaller.UninstallMe();
                    //Console.ReadKey();
                    return true;

                case ("r"):
                    RunAsConsole();
                    return true;

                default:
                    Console.WriteLine("Invalid argument!");
                    return false;
            }

        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetConsoleIcon(IntPtr hIcon);

        public static void SetConsoleIcon(System.Drawing.Icon icon)
        {
            SetConsoleIcon(icon.Handle);
        }

        private static void RunAsConsole()
        {
            //_handler += new EventHandler(Handler);
            //SetConsoleCtrlHandler(_handler, true);

            CheckCanSetConsoleColor();
            Console.WriteLine("Initializing...");

            // 서버엔진 부팅 설정 불러오기 (app.config 파일 참조)
            IBootstrap bootstrap = BootstrapFactory.CreateBootstrap();

            // 서버엔진 초기화 (app.config 파일 참조)
            if (!bootstrap.Initialize())
            {
                SetConsoleColor(ConsoleColor.Red);
                Console.WriteLine("Failed to initialize!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Starting...");
            
            // 다이제 서버엔진 시작
            StartResult result = bootstrap.Start();

            switch (result)
            {
                case (StartResult.None):
                    SetConsoleColor(ConsoleColor.Red);
                    Console.WriteLine("No server is configured, please check you configuration!");
                    Console.ReadKey();
                    return;

                case (StartResult.Success):
                    Console.WriteLine("The SuperSocket ServiceEngine has been started!");
                    break;

                case (StartResult.Failed):
                    SetConsoleColor(ConsoleColor.Red);
                    Console.WriteLine("Failed to start the SuperSocket ServiceEngine! Please check error log for more information!");
                    Console.ReadKey();
                    return;

                case (StartResult.PartialSuccess):
                    SetConsoleColor(ConsoleColor.Red);
                    Console.WriteLine("Some server instances were started successfully, but the others failed! Please check error log for more information!");
                    break;
            }

            Console.WriteLine("-------------------------------------------------------------------");

            foreach (var server in bootstrap.AppServers)
            {
                if (server.State == ServerState.Running)
                {
                    SetConsoleColor(ConsoleColor.Green);
                    Console.WriteLine("- {0} has been started", server.Name);
                }
                else
                {
                    SetConsoleColor(ConsoleColor.Red);
                    Console.WriteLine("- {0} failed to start", server.Name);
                }
            }

            Console.ResetColor();
            Console.WriteLine("-------------------------------------------------------------------");

            Console.ResetColor();
            Console.WriteLine("Enter key 'quit' to stop the ServiceEngine.");

            Console.ReadKey();

            // 다이제 서버엔진 종료
            bootstrap.Stop();
            Console.WriteLine("The SuperSocket ServiceEngine has been stopped!");
        }

        static void RunAsService()
        {
            ServiceBase[] servicesToRun;

            servicesToRun = new ServiceBase[] { new MainService() };

            ServiceBase.Run(servicesToRun);
        }

    }
}
