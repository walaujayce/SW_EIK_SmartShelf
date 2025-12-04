using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SmartShelf.Host;
using SmartShelf.Models;
using static SmartShelf.Utils.Enums;

namespace SmartShelf.ViewModels
{
    public class MainVM : ViewModelBase
    {
        private string _mainWindowTitle = "Smart Shelf V0.0.1";
        public string MainWindowTitle
        {
            get { return _mainWindowTitle; }
            set { _mainWindowTitle = value; OnPropertyChanged(); }
        }
        private int _ratioS1 = 0;
        public int RatioS1
        {
            get { return _ratioS1; }
            set { _ratioS1 = value; OnPropertyChanged(); }
        }
        private int _ratioS2 = 0;
        public int RatioS2
        {
            get { return _ratioS2; }
            set { _ratioS2 = value; OnPropertyChanged(); }
        }
        private int _ratioM11 = 0;
        public int RatioM11
        {
            get { return _ratioM11; }
            set { _ratioM11 = value; OnPropertyChanged(); }
        }
        private int _ratioM12 = 0;
        public int RatioM12
        {
            get { return _ratioM12; }
            set { _ratioM12 = value; OnPropertyChanged(); }
        }
        private int _ratioM21 = 0;
        public int RatioM21
        {
            get { return _ratioM21; }
            set { _ratioM21 = value; OnPropertyChanged(); }
        }
        private int _ratioM22 = 0;
        public int RatioM22
        {
            get { return _ratioM22; }
            set { _ratioM22 = value; OnPropertyChanged(); }
        }
        private int _ratioM31 = 0;
        public int RatioM31
        {
            get { return _ratioM31; }
            set { _ratioM31 = value; OnPropertyChanged(); }
        }
        private int _ratioM32 = 0;
        public int RatioM32
        {
            get { return _ratioM32; }
            set { _ratioM32 = value; OnPropertyChanged(); }
        }
        private int _ratioM41 = 0;
        public int RatioM41
        {
            get { return _ratioM41; }
            set { _ratioM41 = value; OnPropertyChanged(); }
        }
        private int _ratioM42 = 0;
        public int RatioM42
        {
            get { return _ratioM42; }
            set { _ratioM42 = value; OnPropertyChanged(); }
        }
        private int _ratioM51 = 0;
        public int RatioM51
        {
            get { return _ratioM51; }
            set { _ratioM51 = value; OnPropertyChanged(); }
        }
        private int _ratioM52 = 0;
        public int RatioM52
        {
            get { return _ratioM52; }
            set { _ratioM52 = value; OnPropertyChanged(); }
        }
        private int _ratioL11 = 0;
        public int RatioL11
        {
            get { return _ratioL11; }
            set { _ratioL11 = value; OnPropertyChanged(); }
        }
        private int _ratioL12 = 0;
        public int RatioL12
        {
            get { return _ratioL12; }
            set { _ratioL12 = value; OnPropertyChanged(); }
        }
        private int _ratioL13 = 0;
        public int RatioL13
        {
            get { return _ratioL13; }
            set { _ratioL13 = value; OnPropertyChanged(); }
        }
        private int _ratioL21 = 0;
        public int RatioL21
        {
            get { return _ratioL21; }
            set { _ratioL21 = value; OnPropertyChanged(); }
        }
        private int _ratioL22 = 0;
        public int RatioL22
        {
            get { return _ratioL22; }
            set { _ratioL22 = value; OnPropertyChanged(); }
        }
        private int _ratioL23 = 0;
        public int RatioL23
        {
            get { return _ratioL23; }
            set { _ratioL23 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundS1 = Brushes.White;
        public Brush BackgroundS1
        {
            get { return _backgroundS1; }
            set { _backgroundS1 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundS2 = Brushes.White;
        public Brush BackgroundS2
        {
            get { return _backgroundS2; }
            set { _backgroundS2 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM11 = Brushes.White;
        public Brush BackgroundM11
        {
            get { return _backgroundM11; }
            set { _backgroundM11 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM12 = Brushes.White;
        public Brush BackgroundM12
        {
            get { return _backgroundM12; }
            set { _backgroundM12 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM21 = Brushes.White;
        public Brush BackgroundM21
        {
            get { return _backgroundM21; }
            set { _backgroundM21 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM22 = Brushes.White;
        public Brush BackgroundM22
        {
            get { return _backgroundM22; }
            set { _backgroundM22 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM31 = Brushes.White;
        public Brush BackgroundM31
        {
            get { return _backgroundM31; }
            set { _backgroundM31 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM32 = Brushes.White;
        public Brush BackgroundM32
        {
            get { return _backgroundM32; }
            set { _backgroundM32 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM41 = Brushes.White;
        public Brush BackgroundM41
        {
            get { return _backgroundM41; }
            set { _backgroundM41 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM42 = Brushes.White;
        public Brush BackgroundM42
        {
            get { return _backgroundM42; }
            set { _backgroundM42 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM51 = Brushes.White;
        public Brush BackgroundM51
        {
            get { return _backgroundM51; }
            set { _backgroundM51 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundM52 = Brushes.White;
        public Brush BackgroundM52
        {
            get { return _backgroundM52; }
            set { _backgroundM52 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL11 = Brushes.White;
        public Brush BackgroundL11
        {
            get { return _backgroundL11; }
            set { _backgroundL11 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL12 = Brushes.White;
        public Brush BackgroundL12
        {
            get { return _backgroundL12; }
            set { _backgroundL12 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL13 = Brushes.White;
        public Brush BackgroundL13
        {
            get { return _backgroundL13; }
            set { _backgroundL13 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL21 = Brushes.White;
        public Brush BackgroundL21
        {
            get { return _backgroundL21; }
            set { _backgroundL21 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL22 = Brushes.White;
        public Brush BackgroundL22
        {
            get { return _backgroundL22; }
            set { _backgroundL22 = value; OnPropertyChanged(); }
        }
        private Brush _backgroundL23 = Brushes.White;
        public Brush BackgroundL23
        {
            get { return _backgroundL23; }
            set { _backgroundL23 = value; OnPropertyChanged(); }
        }
        private string _connectionStatus = "斷綫";
        public string ConnectionStatus
        {
            get { return _connectionStatus; }
            set { _connectionStatus = value; OnPropertyChanged(); }
        }
        private Brush _connectionButtonBackground = Brushes.White;
        public Brush ConnectionButtonBackground
        {
            get { return _connectionButtonBackground; }
            set { _connectionButtonBackground = value; OnPropertyChanged(); }

        }
        private string _contentTextblock = "";
        public string ContentTextblock
        {
            get { return _contentTextblock; }
            set { _contentTextblock = value; OnPropertyChanged(); }
        }
        private List<byte> tempArray = new();
        public MainVM() 
        {
            //shelfList = new List<Shelf>()
            //{
            //    new Shelf
            //    {
            //        Name = "S1",
            //        Ratio = 0,
            //        Status = 0,
            //    },
            //};
        }

        private ComPort? comPort = null;
        public delegate void DelegateComPortData(byte[] data);

        public delegate void DelegateComPortStatus(bool isConnected);
        public async Task ConnectComPort()
        {
            string busReportedDeviceDesc = "CP2102 USB to UART Bridge Controller";

            string wmiQuery = "SELECT * FROM Win32_PnPEntity WHERE ClassGuid=\"{4d36e978-e325-11ce-bfc1-08002be10318}\"";

            var ports = new List<PortInfo>();

            using (var searcher = new ManagementObjectSearcher(wmiQuery))
            {
                foreach (var device in searcher.Get())
                {
                    var p = new PortInfo();

                    // Get the "Friendly Name" from the Caption property
                    p.FriendlyName = device["Caption"]?.ToString();
                    if (p.FriendlyName == null || !p.FriendlyName.Contains("USB", StringComparison.OrdinalIgnoreCase))
                    {
                        continue; // Skip devices with no caption
                    }

                    // Parse the COM port name (e.g., "COM3") from the friendly name
                    p.PortName = ParseComPort(p.FriendlyName);
                    if (string.IsNullOrEmpty(p.PortName))
                    {
                        continue; // Skip if we can't find a COM port name
                    }

                    // --- This is the key part for "Bus reported device description" ---
                    try
                    {
                        ManagementObject? device2 = searcher.Get().OfType<ManagementObject>().FirstOrDefault();
                        if (device2 == null) continue;
                        // Prepare to call the GetDeviceProperties method
                        var inParams = device2.GetMethodParameters("GetDeviceProperties");
                        inParams["devicePropertyKeys"] = new string[] { "DEVPKEY_Device_BusReportedDeviceDesc" };

                        // Call the method and get the output
                        var outParams = device2.InvokeMethod("GetDeviceProperties", inParams, null);

                        // Check the result
                        if ((uint)outParams["ReturnValue"] == 0)
                        {
                            var properties = outParams["deviceProperties"] as ManagementBaseObject[];
                            if (properties != null && properties.Length > 0)
                            {
                                // The 'Data' field contains the description
                                p.BusDescription = properties[0]["Data"]?.ToString();
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // This property might not exist for all ports (e.g., old built-in ports)
                        p.BusDescription = "N/A";
                    }

                    if (string.IsNullOrEmpty(p.BusDescription))
                    {
                        p.BusDescription = "N/A";
                    }
                    ports.Add(p);
                }
            }

            foreach (var port in ports)
            {
                if (port.BusDescription == busReportedDeviceDesc)
                {
                    comPort = ComPort.Instance;
                    comPort.SetDelegate(new DelegateComPortData(ComPortDataListener));
                    comPort.SetDelegate(new DelegateComPortStatus(ComPortStatusListener));
                    comPort.Connection($"COM{port.PortName.Split("COM")[1]}");
                }
            }            
        }
        private void ComPortDataListener(byte[] data)
        {
            try
            {
                if(data.Length >= 54)
                {
                    if (data[2] == 0x04 && data[3] == 0xE1)
                    {
                        AnalyseData(data);
                    }
                    else
                    {
                        Debug.WriteLine("No classified read data: " + string.Join(" ", data));
                    }
                }
                else
                {
                    // not enough data
                    tempArray.AddRange(data);
                    if(tempArray.Count >= 54)
                    {
                        if (tempArray[2] == 0x04 && tempArray[3] == 0xE1)
                        {
                            AnalyseData([.. tempArray]);
                        }
                        else
                        {
                            Debug.WriteLine("No classified read data: " + string.Join(" ", tempArray));
                        }
                        tempArray.Clear();
                    }
                }

            }
            catch (Exception ex) { Debug.WriteLine($"[MainVM]: {ex.Message}"); }
        }

        private void ComPortStatusListener(bool isConnected)
        {
            if (isConnected)
            {
                _=ReadRealTimeComPortAsync();
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    ConnectionButtonBackground = new SolidColorBrush(Color.FromRgb(0xB3, 0xCE, 0xFA));
                }));
            }
            else
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    ConnectionButtonBackground = new SolidColorBrush(Color.FromRgb(0xF6, 0xB3, 0xA1));
                }));
            }
            count = 1;
        }

        public async Task ReadRealTimeComPortAsync()
        {
            await Task.Delay(10);
            await Task.Run(() =>
            {
                comPort?.SendCommand(HostCmds.RealTime_Command());
            });
        }
        private string? ParseComPort(string friendlyName)
        {
            // Regex to find (COMx)
            var match = Regex.Match(friendlyName, @"\(COM\d+\)");
            if (match.Success)
            {
                // Return just "COMx"
                return match.Value.Trim('(', ')');
            }
            return null;
        }
        private Brush GetColorBaseOnStatus(byte value)
        {
            return value switch
            {
                (byte)EStatus.INCREASE => Brushes.Green,
                (byte)EStatus.DECREASE => Brushes.Red,
                (byte)EStatus.NONE => Brushes.White,
                _ => Brushes.Yellow,
            };
        }
        private void AnalyseData(byte[] input)
        {
            PrintResultInContent(input);
            byte[] inputArray = [.. input.Skip(18)];
            Debug.WriteLine($"Read[{inputArray.Length}]: {String.Join(" ", inputArray)}");
            RatioS1 = inputArray[0];
            RatioS2 = inputArray[2];
            RatioM11 = inputArray[4];
            RatioM12 = inputArray[6];
            RatioM21 = inputArray[8];
            RatioM22 = inputArray[10];
            RatioM31 = inputArray[12];
            RatioM32 = inputArray[14];
            RatioM41 = inputArray[16];
            RatioM42 = inputArray[18];
            RatioM51 = inputArray[20];
            RatioM52 = inputArray[22];
            RatioL11 = inputArray[24];
            RatioL12 = inputArray[26];
            RatioL13 = inputArray[28];
            RatioL21 = inputArray[30];
            RatioL22 = inputArray[32];
            RatioL23 = inputArray[34];

            BackgroundS1 = GetColorBaseOnStatus(inputArray[1]);
            BackgroundS2 = GetColorBaseOnStatus(inputArray[3]);
            BackgroundM11 = GetColorBaseOnStatus(inputArray[5]);
            BackgroundM12 = GetColorBaseOnStatus(inputArray[7]);
            BackgroundM21 = GetColorBaseOnStatus(inputArray[9]);
            BackgroundM22 = GetColorBaseOnStatus(inputArray[11]);
            BackgroundM31 = GetColorBaseOnStatus(inputArray[13]);
            BackgroundM32 = GetColorBaseOnStatus(inputArray[15]);
            BackgroundM41 = GetColorBaseOnStatus(inputArray[17]);
            BackgroundM42 = GetColorBaseOnStatus(inputArray[19]);
            BackgroundM51 = GetColorBaseOnStatus(inputArray[21]);
            BackgroundM52 = GetColorBaseOnStatus(inputArray[23]);
            BackgroundL11 = GetColorBaseOnStatus(inputArray[25]);
            BackgroundL12 = GetColorBaseOnStatus(inputArray[27]);
            BackgroundL13 = GetColorBaseOnStatus(inputArray[29]);
            BackgroundL21 = GetColorBaseOnStatus(inputArray[31]);
            BackgroundL22 = GetColorBaseOnStatus(inputArray[33]);
            BackgroundL23 = GetColorBaseOnStatus(inputArray[35]);
        }
        private Queue timeQueue = new Queue();
        private int count = 1;
        private void PrintResultInContent(byte[] input)
        {
            string output = "";
            long millisecond = input[11] * 256 + input[10];
            string temp = $"20{input[17]}-{input[16]:D2}-{input[15]:D2}  {input[14]:D2}:{input[13]:D2}:{input[12]:D2}.{millisecond:D3} [{count++}]\n";
            
            timeQueue.Enqueue(temp);
            while (timeQueue.Count > 10)
            {
                timeQueue.Dequeue();
            }
            
            foreach(var item in timeQueue)
            {
                output += item.ToString(); 
            }
            ContentTextblock = output;
     
        }
    }
}
