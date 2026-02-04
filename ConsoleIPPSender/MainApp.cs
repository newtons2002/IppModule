using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using IPP;

namespace ConsoleIPPSender
{
    class MainApp
    {
        public static async Task Main(string[] args)
        {
            if(args.Length < 2)
            {
                Console.WriteLine("사용법 : {0} <Printer IP> <Operation ID> <Path-To-File:Option>", Process.GetCurrentProcess().ProcessName);
                return;
            }

            //----- Get IP Address ----------
            string ipAddr = args[0];
            if(ipAddr.IndexOf(":") < 0)
            {
                ipAddr += ":631";
            }
            Console.WriteLine($"접속 주소 : {ipAddr}");

            //----- Get Operation ID ----------
            short opVal;
            string opString = args[1].ToLower();
            if(!IPPUtil.OpTable.TryGetValue(opString, out opVal))
            {
                Console.WriteLine("지정하신 동작ID는 없거나 지원하지 않습니다.");
                Console.WriteLine("지원 동작은 하기와 같습니다.");
                Console.WriteLine("Print-Job");
                Console.WriteLine("Print-Uri");
                Console.WriteLine("Validate-Job");
                Console.WriteLine("Create-Job");
                Console.WriteLine("Get-Printer-Attributes");
                Console.WriteLine("Get-Jobs");
                Console.WriteLine("Pause-Printer");
                Console.WriteLine("Resume-Printer");
                Console.WriteLine("Purge-Jobs");
                Console.WriteLine("Send-Document");
                Console.WriteLine("Send-Uri");
                Console.WriteLine("Cancel-Job");
                Console.WriteLine("Get-Job-Attributes");
                Console.WriteLine("Hold-Job");
                Console.WriteLine("Release-Job");
                Console.WriteLine("Restart-Job");
                return;
            }

            //----- (Optional) Read File ----------
            byte[] data = null;
            if (opVal == OPERATION_TAG.PRINT_JOP_OP)
            {
                if (args.Length < 3)
                {
                    Console.WriteLine("지정하신 동작은 파일 정보가 필요합니다. 다시 확인하시기 바랍니다.");
                    return;
                }

                string filePath = args[2];
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("지정하신 File을 찾을 수가 없습니다. 다시 확인하시기 바랍니다.");
                    return;
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    data = new byte[fs.Length];
                    fs.Read(data, 0, data.Length);
                }
            }

            IppRequest msg = new IppRequest()
            {
                IpAddr = ipAddr,
                UserName = "hyungsung",
                OperationId = opVal,
                RawData = data
            };

            try
            {
                msg.Generate(); // send

                await IPPUtil.Send(msg);
            }
            catch(Exception e)
            {
                Console.WriteLine($"실행 실패 : {e.Message}");
            }
        }
    }
}
