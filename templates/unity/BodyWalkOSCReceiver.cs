using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace BodyWalkVR.Integration
{
    /// <summary>
    /// A lightweight, zero-dependency UDP listener that parses simple OSC packets from BodyWalkVR.
    /// Default port is 9000.
    /// </summary>
    public class BodyWalkOSCReceiver : MonoBehaviour
    {
        [Header("OSC Settings")]
        public int listenPort = 9000;

        [Header("Live Data (Read-Only)")]
        [Range(-1f, 1f)]
        public float Vertical = 0f;
        
        [Range(-1f, 1f)]
        public float Horizontal = 0f;
        
        public bool Jump = false;

        private UdpClient udpClient;
        private Thread receiveThread;
        private bool isRunning;

        // Thread-safe backing variables
        private float _vertical;
        private float _horizontal;
        private bool _jump;

        private void Start()
        {
            isRunning = true;
            receiveThread = new Thread(ReceiveData)
            {
                IsBackground = true
            };
            receiveThread.Start();
            Debug.Log($"[BodyWalkVR] Listening for OSC on port {listenPort}...");
        }

        private void Update()
        {
            // Sync values to main thread
            Vertical = _vertical;
            Horizontal = _horizontal;
            Jump = _jump;
        }

        private void ReceiveData()
        {
            try
            {
                udpClient = new UdpClient(listenPort);
                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);

                while (isRunning)
                {
                    byte[] data = udpClient.Receive(ref anyIP);
                    ParseOSCPacket(data);
                }
            }
            catch (SocketException ex)
            {
                if (isRunning)
                    Debug.LogWarning($"[BodyWalkVR] Socket Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[BodyWalkVR] Receive Thread Error: {ex.Message}");
            }
        }

        private void ParseOSCPacket(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return;

            int i = 0;
            // 1. Read Address String
            string address = "";
            while (i < bytes.Length && bytes[i] != 0)
            {
                address += (char)bytes[i];
                i++;
            }
            
            // OSC padding (multiple of 4)
            i = (i + 4) & ~3;
            if (i >= bytes.Length) return;

            // 2. Read Type Tags
            string tags = "";
            if (bytes[i] == ',')
            {
                i++;
                while (i < bytes.Length && bytes[i] != 0)
                {
                    tags += (char)bytes[i];
                    i++;
                }
                i = (i + 4) & ~3;
            }

            if (i >= bytes.Length || tags.Length == 0) return;

            // 3. Read First Value based on Tag
            if (tags[0] == 'f' && i + 4 <= bytes.Length)
            {
                // OSC uses Big Endian
                byte[] fBytes = new byte[] { bytes[i + 3], bytes[i + 2], bytes[i + 1], bytes[i] };
                float val = BitConverter.ToSingle(fBytes, 0);

                if (address == "/input/Vertical") _vertical = val;
                else if (address == "/input/Horizontal") _horizontal = val;
            }
            else if (tags[0] == 'i' || tags[0] == 'T' || tags[0] == 'F')
            {
                bool val = false;
                if (tags[0] == 'T') val = true;
                else if (tags[0] == 'F') val = false;
                else if (tags[0] == 'i' && i + 4 <= bytes.Length)
                {
                    byte[] iBytes = new byte[] { bytes[i + 3], bytes[i + 2], bytes[i + 1], bytes[i] };
                    int iVal = BitConverter.ToInt32(iBytes, 0);
                    val = iVal > 0;
                }

                if (address == "/input/Jump") _jump = val;
            }
        }

        private void OnDestroy()
        {
            isRunning = false;
            if (udpClient != null)
            {
                udpClient.Close();
                udpClient = null;
            }
            if (receiveThread != null && receiveThread.IsAlive)
            {
                receiveThread.Abort();
            }
        }
    }
}
