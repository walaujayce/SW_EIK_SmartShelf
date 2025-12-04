using System.Diagnostics;
using System.IO.Ports;
using static SmartShelf.ViewModels.MainVM;

namespace SmartShelf.Host
{
    public class ComPort
    {
        private Thread? readThread;
        private SerialPort? serialPort;
        private byte[]? buffer;
        private CancellationTokenSource? _cts;
        private string comPort = "";

        public bool Connected { get; set; } = false;
        public DelegateComPortData? delegateComPortData;

        public DelegateComPortStatus? delegateComPortStatus;
        public ComPort()
        {

        }

        private static ComPort _instance;
        private static readonly object _lock = new object();
        public static ComPort Instance
        {
            get
            {
                // Ensure thread safety
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ComPort();
                    }
                }
                return _instance;
            }
        }
        public void SetDelegate(DelegateComPortData callback)
        {
            delegateComPortData = callback;
        }
        public void SetDelegate(DelegateComPortStatus callback)
        {
            delegateComPortStatus = callback;
        }
        public void Connection(string portName)
        {
            if (portName == "")
            {
                Connected = false;
                return;
            }

            if (serialPort != null)
            {
                Disconnection();
            }

            serialPort = new SerialPort();
            serialPort.PortName = portName;
            serialPort.BaudRate = 115200;
            serialPort.Parity = Parity.None;
            serialPort.StopBits = StopBits.One;
            serialPort.DataBits = 8;
            serialPort.ReadTimeout = 500;
            serialPort.WriteTimeout = 500;
            serialPort.DtrEnable = true;
            serialPort.Open();

            Connected = serialPort.IsOpen;
            comPort = portName;
            if (Connected)
            {
                delegateComPortStatus?.Invoke(true);
                _cts = new CancellationTokenSource();

                readThread = new Thread(SPI_Read);
                readThread.IsBackground = true;
                readThread.Start();
            }
            else
            {
                delegateComPortStatus?.Invoke(false);
            }
        }

        public void Disconnection()
        {
            if (readThread != null)
            {
                readThread = null;
            }

            if (serialPort != null)
            {
                if (serialPort.IsOpen == true)
                {
                    serialPort.DtrEnable = false;
                    serialPort.RtsEnable = false;
                    serialPort.DiscardOutBuffer();
                    serialPort.DiscardInBuffer();
                    serialPort.Close();
                    serialPort.Dispose();
                    Connected = false;
                }
                else
                {
                    serialPort.Close();
                    serialPort.Dispose();
                    serialPort = null;
                }
            }
        }

        public void SendCommand(byte[] cmdBytes)
        {
            if (serialPort != null && serialPort.IsOpen == true)
            {
                serialPort.DiscardOutBuffer();
                serialPort.DiscardInBuffer();
                serialPort.Write(cmdBytes, 0, cmdBytes.Length);
                Debug.WriteLine($"Write[{cmdBytes.Length}]: " + string.Join(" ", cmdBytes));
            }
        }
        public void SPI_Read()
        {
            try
            {
                if (serialPort == null)
                {
                    return;
                }
                if (_cts == null) return;
                while (!_cts.IsCancellationRequested)
                {
                    if (serialPort.BytesToRead != 0)
                    {
                        buffer = new byte[serialPort.BytesToRead];
                        int bufferLength = serialPort.Read(buffer, 0, buffer.Length);
                        //Debug.WriteLine($"Read[{bufferLength}]: {string.Join(" ", buffer)}");
                        //buffer[27] = 21;
                        if (buffer.Length > 0)
                        {
                            delegateComPortData?.Invoke(buffer);
                        }
                        Array.Clear(buffer);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[COMPORT]Exception: " + ex.Message);
                delegateComPortStatus?.Invoke(false);
            }
        }
    }
}
