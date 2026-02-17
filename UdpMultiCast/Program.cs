using System.Net;
using System.Net.Sockets;
using System.Text;

// --- CONFIGURACIÓN MULTICAST ---
string ipGrupo = "239.0.0.222"; // IP del grupo (frecuencia)
int puerto = 15000;

// --- 1. EL RECEPTOR (Sintoniza la frecuencia) ---
var receptorTask = Task.Run(() =>
{
    using UdpClient receptor = new UdpClient();

    // Configuración necesaria para reutilizar el puerto
    receptor.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
    receptor.Client.Bind(new IPEndPoint(IPAddress.Any, puerto));

    // UNIRSE AL GRUPO MULTICAST
    receptor.JoinMulticastGroup(IPAddress.Parse(ipGrupo));
    Console.WriteLine($"[Receptor] Escuchando en el grupo {ipGrupo}...");

    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
    byte[] data = receptor.Receive(ref remoteEP);

    Console.WriteLine($"[Receptor] ¡Mensaje Multicast de {remoteEP}: {Encoding.UTF8.GetString(data)}");

    receptor.DropMulticastGroup(IPAddress.Parse(ipGrupo)); // Salir del grupo
});

// --- 2. EL EMISOR (Anuncia a todo el grupo) ---
await Task.Delay(1000);

using UdpClient emisor = new UdpClient();
// TTL (Time To Live): 1 = Solo red local, no salta routers.
emisor.JoinMulticastGroup(IPAddress.Parse(ipGrupo));

byte[] mensaje = Encoding.UTF8.GetBytes("¡Hola a todos en el grupo!");
IPEndPoint destino = new IPEndPoint(IPAddress.Parse(ipGrupo), puerto);

Console.WriteLine("[Emisor] Enviando anuncio al grupo...");
await emisor.SendAsync(mensaje, mensaje.Length, destino);

await receptorTask;