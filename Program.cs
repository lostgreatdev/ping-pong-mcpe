using System;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Linq;
using System.Collections;

namespace pipo;

class Program{

	public static async Task Main(string[] args){
		using Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		var localIP = new IPEndPoint(IPAddress.Parse("0.0.0.0"), 19133);
		udpSocket.Bind(localIP);

		byte[] data = new byte[1492];

		while(true){
			EndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);
			var result = await udpSocket.ReceiveFromAsync(data, SocketFlags.None, remoteEp);
			var remoteIp = (IPEndPoint)result.RemoteEndPoint;

			Console.WriteLine($"Получено {result.ReceivedBytes} байт от {remoteIp.Address}:{remoteIp.Port}");
			//Console.WriteLine($"{Encoding.UTF8.GetString(data, 0, result.ReceivedBytes)}");
			//Console.WriteLine(string.Join(" ", data));
			if (TryParseUnconnectedPing(data))
			{
			    Console.WriteLine($"Получен Unconnected Ping");
			    await sendPong(data, remoteIp, udpSocket);
			}
			else
			{
			    //nope
			}
		}
	}

	public static bool TryParseUnconnectedPing(byte[] data)
    {

        if (data == null || data.Length < 25)
            return false;

        if (data[0] != 0x01)
            return false;

        byte[] pistrun = new byte[]
        {
            0x00, 0xFF, 0xFF, 0x00, 0xFE, 0xFE, 0xFE, 0xFE,
            0xFD, 0xFD, 0xFD, 0xFD, 0x12, 0x34, 0x56, 0x78
        };

        Span<byte> actual = data.AsSpan(9, 16);
        if (!pistrun.AsSpan().SequenceEqual(actual))
            return false;

        return true;
    }

    public static async Task sendPong(byte[] data, IPEndPoint remoteIp, Socket udpSocket){
	    string Motd = "MCPE;SOSALDO;113;1.1.5;0;1;13253860892328930865;pukikaki;Survival;";
	    var pong = new List<byte> { 0x1C };
	    
	    byte[] timestamp = data.Skip(1).Take(8).ToArray();
	    pong.AddRange(timestamp);

	    var bbb = timestamp;
	    Array.Reverse(bbb);
	    Console.WriteLine(BitConverter.ToInt64(bbb));
	    var rnd = new Random();
	    Console.WriteLine((ulong)rnd.Next(10000000, 99999999));

	    
	    ulong sg = 13253860892328930865;
	    byte[] serverguid = BitConverter.GetBytes(sg);
	    Array.Reverse(serverguid);
	    pong.AddRange(serverguid);
	    
	    pong.AddRange(new byte[]{
	        0x00, 0xFF, 0xFF, 0x00, 0xFE, 0xFE, 0xFE, 0xFE,
	        0xFD, 0xFD, 0xFD, 0xFD, 0x12, 0x34, 0x56, 0x78
	    });
	    
	    byte[] utf8 = Encoding.UTF8.GetBytes(Motd);
	    byte[] lengthBytes = BitConverter.GetBytes((ushort)utf8.Length);
	    
	    if (BitConverter.IsLittleEndian)
	    {
	        Array.Reverse(lengthBytes);
	    }
	    
	    pong.AddRange(lengthBytes);
	    pong.AddRange(utf8);
	    
	    Console.WriteLine($"Отправляем PONG ({pong.Count} байт)");
	    
	    await udpSocket.SendToAsync(pong.ToArray(), SocketFlags.None, remoteIp);
	}
}