namespace YMH219_ChatApp.Models;

public class ConnectedClientInfo
{
    public string ClientId { get; }
    public string Username { get; set; }
    public string RemoteEndPoint { get; }
    public DateTime ConnectedAt { get; }

    public ConnectedClientInfo(string clientId, string username, string remoteEndPoint)
    {
        ClientId = clientId;
        Username = username;
        RemoteEndPoint = remoteEndPoint;
        ConnectedAt = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Username} | {RemoteEndPoint} | Bağlandı: {ConnectedAt:HH:mm:ss}";
    }
}
