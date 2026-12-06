using System.Runtime.InteropServices;

public static class Program
{
    [DllImport("libc")] private static unsafe extern int socket(int domain, int type, int protocol);
    [DllImport("libc")] private static unsafe extern int bind(int socket, byte* address, uint length);
    [DllImport("libc")] private static unsafe extern int listen(int socket, int backlog);
    [DllImport("libc")] private static unsafe extern int accept(int socket, nint address, nint length);
    [DllImport("libc")] private static unsafe extern nint read(int descriptor, byte* buffer, nuint length);
    [DllImport("libc")] private static unsafe extern nint write(int descriptor, byte* buffer, nuint length);
    [DllImport("libc")] private static unsafe extern int close(int descriptor);

    public static int Main()
    {
        unsafe
        {
            int listener = socket(2, 1, 0); // AF_INET, SOCK_STREAM
            if (listener < 0) return 1;
            byte* address = stackalloc byte[16];
            for (int i = 0; i < 16; i++) address[i] = 0;
            address[0] = 2; // AF_INET on little-endian Linux ARM64
            address[2] = 31; address[3] = 144; // port 8080, network order
            if (bind(listener, address, 16) != 0 || listen(listener, 32) != 0) return 2;

            byte* request = stackalloc byte[4096];
            while (true)
            {
                int client = accept(listener, 0, 0);
                if (client < 0) continue;
                if (read(client, request, 4096) > 0)
                {
                    fixed (byte* reply = "HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: 15\r\nConnection: close\r\n\r\n{\"status\":\"ok\"}"u8)
                    {
                        int sent = 0;
                        while (sent < 105)
                        {
                            nint written = write(client, reply + sent, (nuint)(105 - sent));
                            if (written <= 0) break;
                            sent += (int)written;
                        }
                    }
                }
                close(client);
            }
        }
    }
}
