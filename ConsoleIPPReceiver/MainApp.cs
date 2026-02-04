using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using IPP;

namespace ConsoleIPPReceiver
{
    class MainApp
    {
        // IPP 표준 포트는 631이지만, 권한 문제나 테스트 용이성을 위해 6310 사용
        private const string UrlPrefix = "http://+:631/ipp/";

        static async Task Main(string[] args)
        {
            if (!HttpListener.IsSupported)
            {
                Console.WriteLine("이 OS에서는 HttpListener를 지원하지 않습니다.");
                return;
            }

            using var listener = new HttpListener();
            listener.Prefixes.Add(UrlPrefix);

            try
            {
                listener.Start();
                Console.WriteLine($"IPP 서버가 {UrlPrefix}에서 시작합니다.");
                Console.WriteLine("종료하려면 Ctrl+C를 이용하세요");

                while (listener.IsListening)
                {
                    // 클라이언트 접속 대기 (비동기)
                    var context = await listener.GetContextAsync();

                    // 각 요청을 별도의 Task로 실행하여 동시성 확보 (Fire-and-forget)
                    _ = Task.Run(() => HandleRequestAsync(context));
                }
            }
            catch (HttpListenerException hlex)
            {
                Console.Error.WriteLine($"HttpListener Error: {hlex.Message}");
                Console.Error.WriteLine("팁: 윈도우에서는 '관리자 권한'으로 실행해야 포트를 열 수 있는 경우가 많습니다.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"General Error: {ex.Message}");
            }
        }

        private static async Task HandleRequestAsync(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Request received from {request.RemoteEndPoint}");

            try
            {
                // 1. Method & Content-Type 검증
                if (request.HttpMethod != "POST")
                {
                    response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
                    response.Close();
                    return;
                }

                // IPP Content-Type 체크 (느슨하게 체크하거나 생략 가능)
                if (request.ContentType != null && !request.ContentType.StartsWith("application/ipp"))
                {
                    Console.WriteLine($"Warning: Unexpected Content-Type: {request.ContentType}");
                    // 엄격하게 처리하려면 여기서 415 반환
                }

                // 2. Request Body 읽기 (바이너리)
                byte[] requestBytes;
                using (var ms = new MemoryStream())
                {
                    await request.InputStream.CopyToAsync(ms);
                    requestBytes = ms.ToArray();
                }

                Console.WriteLine($"-> Received {requestBytes.Length} bytes.");

                short status_code = 0;
                IppRequest ippReceive = new IppRequest();   // 받은 request data 처리
                try
                {
                    Console.WriteLine($"-> Start parsing received message.");
                    ippReceive.Parse(requestBytes);
                    Console.WriteLine($"-> Parsing received message is done.");
                }
                catch(Exception e)
                {
                    status_code = STATUS_CODE.CLIENT_ERROR_BAD_REQUEST;
                    Console.WriteLine($"요청 해석 오류 : {e.Message}");
                }

                IppResponse ippSend = new IppResponse()
                {
                    IpAddr = request.RemoteEndPoint.ToString(),
                    RequestId = ippReceive.RequestId,
                    StatusCode = status_code,
                };

                try
                {
                    Console.WriteLine($"-> Start generate message to send.");
                    ippSend.Generate();
                    Console.WriteLine($"-> Generating message to send is done.");
                    
                    byte[] responseBytes = ippSend.GetBytes();

                    // 3. Response 설정
                    response.StatusCode = (int)HttpStatusCode.OK; // IPP는 내부 에러가 있어도 HTTP 200을 주로 사용
                    response.ContentType = "application/ipp";
                    response.ContentLength64 = responseBytes.Length;

                    // 4. Response Body 쓰기
                    await response.OutputStream.WriteAsync(responseBytes, 0, responseBytes.Length);
                    await response.OutputStream.FlushAsync();
                    Console.WriteLine($"<- Sent {responseBytes.Length} bytes.");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"응답 생성 오류 : {e.Message}");
                    response.StatusCode = (int)HttpStatusCode.InternalServerError; // IPP는 내부 에러가 있어도 HTTP 200을 주로 사용
                    await response.OutputStream.FlushAsync();
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error handling request: {ex.Message}");
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            finally
            {
                // 반드시 스트림과 응답을 닫아주어야 함
                response.Close();
            }
        }
    }
}
