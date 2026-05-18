using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System;

public class UDPReceiver : MonoBehaviour
{
    public int port = 5005;  // Portnummer, auf der die UDP-Daten empfangen werden sollen
    UdpClient udpClient;

    private string data;

    void Start()
    {
        // Initialisiere den UDP-Client
        udpClient = new UdpClient(port);

        // Beginne mit dem Empfangen von Daten im Hintergrund
        udpClient.BeginReceive(new System.AsyncCallback(ReceiveCallback), null);
    }

    // Empfangsrückruffunktion
    void ReceiveCallback(System.IAsyncResult result)
    {
        // Ende des Empfangs und Erhalt der Daten
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, port);
        byte[] receivedBytes = udpClient.EndReceive(result, ref endPoint);
        string receivedData = Encoding.ASCII.GetString(receivedBytes);

        // Gib die empfangenen Daten auf der Konsole aus
        Debug.Log("Received data: " + receivedData);
        
        data = receivedData;

        // Beginne erneut mit dem Empfangen von Daten
        udpClient.BeginReceive(new System.AsyncCallback(ReceiveCallback), null);
    }

    void OnDestroy()
    {
        // Schließe den UDP-Client, wenn das Spielobjekt zerstört wird
        if (udpClient != null)
        {
            udpClient.Close();
        }
    }

    void Update()
    {
        if(data == null) return;
        // Auflösunf der kamera ist 600x400, also 600/2 = 300, 400/2 = 200 ist die Mitte, das Paket ist wie folgt aufgebaut send_data(f"Face Position: ({face_center_x}, {face_center_y})")
        string[] coordinates = data.Split(new string[] { "Face Position: (", ", ", ")" }, System.StringSplitOptions.RemoveEmptyEntries);
        if (coordinates.Length == 2)
        {            float x = float.Parse(coordinates[0]) - 300; // Verschiebung zur Mitte der Kamera
            float y = float.Parse(coordinates[1]) - 200; // Verschiebung zur Mitte der Kamera
            Debug.Log($"Moving object to: ({x}, {y})");
            transform.position = new Vector2(-x, -y)/200; // Bewegung basierend auf den empfangenen Koordinaten
        }
    }
}
