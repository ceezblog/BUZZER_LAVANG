using Microsoft.Win32;
//using BUZZER_APP.Resources;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Advertisement;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Devices.Enumeration;
using Windows.Devices.Radios;
using Windows.Security.Cryptography;
using Windows.Storage.Streams;
using Windows.System;



namespace BUZZER_APP
{
    public delegate void SetMyCallback(int value);    // for all different child class can have access to
    public delegate void SetMyCallbackStr(string text);
    
    public partial class MainDialog : Form
    {
        List<My_BLE_Device> _ble_dev_list = new List<My_BLE_Device>();

        BluetoothLEDevice bleObj;
        GattDeviceService gattSer;
        GattCharacteristic gattRX;
        GattCharacteristic gattTX;

        ulong current_dev_address;

        string saved_BLE_name_str;
        ulong saved_BLE_address_ul;
        bool isAutoConnect;
        //uint lockoutDelay = 10;  // 10s is default

        public static bool bRun_UpdateBarService = false;

        public static bool bRun_Translate = false;

        public SetMyCallback myCallback;

        static BluetoothLEAdvertisementWatcher ble_watcher;
        DeviceWatcher deviceWatcher;    // to store name of devices

        bool isConnect = false;

        public static bool bleRadio_ready = false;
        public static bool app_started = false;

        static byte BM_SEPARATOR = 129;

        // Available messages
        // Reset: +RS, +CL
        // Last player pressed: V00 --> V18 = player #18 press last time before reset
        // Enter demo:  M00, M01, M02, M03
        // Set Light delay: L25 = 25s, L00 = request
        // Current player: P12 --> player #12, P00 --> ready


        // P, M, V, L, +C
        bool reset_on;
        int prev_player, current_player, demo_no, lamp_delay;
        bool lock_out;

        public MainDialog()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        public bool ControlInvokeRequired(System.Windows.Forms.Control c, Action a)
        {
            if (c.InvokeRequired) c.Invoke(new MethodInvoker(delegate { a(); }));
            else return false;

            return true;
        }

        public void ChangeLabel(Control control, string text, Color forecolor, Color backcolor)
        {
            if (ControlInvokeRequired(control, () => ChangeLabel(control, text, forecolor, backcolor))) return;
            control.Text = text;
            control.BackColor = backcolor;
            control.ForeColor = forecolor;
        }

        public void ChangeColor(Control control, Color forecolor, Color backcolor)
        {
            if (ControlInvokeRequired(control, () => ChangeColor(control, forecolor, backcolor))) return;
            control.ForeColor = forecolor;
            control.BackColor = backcolor;
        }

        public void HideControl(Control control, bool enable)
        {
            if (ControlInvokeRequired(control, () => HideControl(control, enable))) return;
            control.Visible = !enable;
        }

        public void EnableControl(Control control, bool enable)
        {
            if (ControlInvokeRequired(control, () => EnableControl(control, enable))) return;
            control.Enabled = enable;
        }

        public void ChangeText(Control control, String text)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(control, () => ChangeText(control, text))) return;
            control.Text = text;
            control.ForeColor = Color.Blue;
        }

        public void AppendText(TextBox control, String text)
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(control, () => AppendText(control, text))) return;
            control.AppendText(text);
        }

        public void ClearText(Control control)
        {
            if (ControlInvokeRequired(control, () => ClearText(control))) return;
            control.Text = "";
        }

        async Task Disconnect_BLE()
        {
            await gattRX.WriteClientCharacteristicConfigurationDescriptorAsync(GattClientCharacteristicConfigurationDescriptorValue.None);
            gattRX.ValueChanged -= Characteristic_ValueChanged;
            gattSer.Dispose();
            bleObj.Dispose();

            Callback_DeviceDisconnected();
        }

        async Task SendData_BLE(byte[] data)
        {
            if (!isConnect) return;
            var writer = new DataWriter();
            writer.WriteBytes(data);    // WriteByte used for simplicity. Other common functions - WriteInt16 and WriteSingle
            await gattTX.WriteValueAsync(writer.DetachBuffer());
        }

        async Task Connect_BLE(ulong dev_address)
        {
            // Connect to target
            try
            {
                bleObj = await BluetoothLEDevice.FromBluetoothAddressAsync(dev_address).AsTask().TimeoutAfter(10000);

                // get list of Gatt service
                var result = await bleObj.GetGattServicesAsync(BluetoothCacheMode.Uncached);
                if (result.Status == 0) // no problem
                {
                    bool found = false;
                    foreach (GattDeviceService ser in result.Services) //search through services to get our target services
                    {
                        //ser.Uuid.  {0000fff1-0000-1000-8000-00805f9b34fb}
                        if (ser.Uuid.ToString().Contains("0000fff0")) // found our Gatt service
                        {
                            gattSer = ser;
                            found = true;
                        }
                    }

                    if (!found)     //if not found the correct gatt service
                    {
                        bleObj.Dispose();
                        return;
                    }

                    var result2 = await gattSer.GetCharacteristicsAsync();

                    if (result2.Status == GattCommunicationStatus.Success && result2.Characteristics.Count > 1)
                    {
                        gattRX = result2.Characteristics[0];    // FFF3 as RX (or TX of ESP32)
                        gattTX = result2.Characteristics[1];    // FFF2 as TX (or RX of ESP32)

                        // check if UUIDs are match
                        if (!gattRX.Uuid.ToString().Contains("0000fff1") || !gattTX.Uuid.ToString().Contains("0000fff2"))
                        {
                            bleObj.Dispose();
                            return;
                        }
                    }
                    else
                    {
                        bleObj.Dispose();
                        return;
                    }

                    // looking good, we got a solid connection

                    var temp_ble_dev = _ble_dev_list.Find(x => x.address.Equals(dev_address));

                    scan_tick_timer.Stop();
                    scan_timer.Stop();
                    ble_watcher.Stop();
                    bt_Scan.Text = "SCAN";
                    //bt_DiagStart.Enabled = true;

                    // Subcribe to value_changed on RX characteristic => callback Characteristic_ValueChanged()

                    var status = await gattRX.WriteClientCharacteristicConfigurationDescriptorAsync(GattClientCharacteristicConfigurationDescriptorValue.Notify);
                    if (status == GattCommunicationStatus.Success)
                    {
                        gattRX.ValueChanged += Characteristic_ValueChanged;

                        isConnect = true;
                        bt_Connect.Text = "DISCONNECT";
                        bt_Connect.Enabled = true;

                        Callback_DeviceConnected();
                    }

                    current_dev_address = dev_address;
                    return; // Connect successfully 
                }

                // handle error
                bt_Connect.Enabled = true;
            }
            catch { }
        }


        public void Update_listBoxBLE()
        {
            //Check if invoke requied if so return - as i will be recalled in correct thread
            if (ControlInvokeRequired(this.lbox_BLE_list, () => Update_listBoxBLE())) return;

            this.lbox_BLE_list.Items.Clear();
            foreach (var item in _ble_dev_list)
            {
                string text = item.name + "  ...  rssi: " + item.RSSI.ToString();
                this.lbox_BLE_list.Items.Add(text);
            }
        }

        private void BLE_watcher_receive(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
        {
            if (args.Advertisement.LocalName.Contains("BUZZER")) // || args.Advertisement.LocalName.Contains("BLE")) // found device
            {
                var found_ble_dev = new My_BLE_Device(args.Advertisement.LocalName, args.BluetoothAddress, args.RawSignalStrengthInDBm);

                // check in our list if not exist
                if (_ble_dev_list.Count == 0 || !_ble_dev_list.Exists(x => x.address.Equals(found_ble_dev.address)))
                {
                    _ble_dev_list.Add(found_ble_dev);
                    Update_listBoxBLE();
                }
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            this.Hide();
            current_dev_address = 0;
            isAutoConnect = false;
            lb_ble_name.Text = "";
            lb_SavedBLE_name.Text = "";

            //lbox_BLE_list.

            ble_watcher = new BluetoothLEAdvertisementWatcher();
            ble_watcher.Received += BLE_watcher_receive;


            // With BluetoothLEAdvertisementWatcher we have rssi and MAC address
            // Combine with DeviceWatcher, we have localname for the BLEadvertisementWatcher
            // We have to maintain both watcher to get full information needed
            // But to connect, we just need BLE MAC address

            string _aqsAllBLEDevices = "(System.Devices.Aep.ProtocolId:=\"{bb7bb05e-5972-42b5-94fc-76eaa7084d49}\")";
            string[] _requestedBLEProperties = { "System.Devices.Aep.DeviceAddress", "System.Devices.Aep.Bluetooth.Le.IsConnectable", };
            deviceWatcher = DeviceInformation.CreateWatcher(_aqsAllBLEDevices, _requestedBLEProperties, DeviceInformationKind.AssociationEndpoint);

            deviceWatcher.Updated += (_, __) => { };
            deviceWatcher.Added += (_, __) => { };
            deviceWatcher.Start();

            Task t1 = CheckBluetoothIsEnabledAsync();
            Task t2 = Task.Delay(1000);

            Task finish_t = await Task.WhenAny(t1, t2);

            if (!bleRadio_ready || t1 != finish_t)
            {
                bt_Scan.Enabled = false;
                //tb_extra_info.Text = "Bluetooth must be ON to use this app";
            }

            //app_started
            this.Show();
            this.Activate();

            saved_BLE_name_str = readRegistry("BLE_name");
            saved_BLE_address_ul = readRegistry_UL("BLE_address");
            if (readRegistry("AutoConnect") == "true") isAutoConnect = true;
            else isAutoConnect = false;

            if (saved_BLE_name_str.Length > 4 && saved_BLE_address_ul > 0 && isAutoConnect)
            {
                lb_ble_name.Text = saved_BLE_name_str;
                bt_Scan.Enabled = false;
                //bt_Connect.Enabled = false;
                lbox_BLE_list.Enabled = false;
                lb_SavedBLE_name.Text = saved_BLE_name_str;
                reconnect_timer.Enabled = true;
                current_dev_address = saved_BLE_address_ul;
            }

            tb_delay.Text = "";
            lb_last.Text = "";
            lb_player.Text = "";
            bt_demo1.Enabled = false;
            bt_demo2.Enabled = false;
            bt_demo3.Enabled = false;
            lb_RESET.BackColor = SystemColors.ButtonFace;

            bt_Scan.PerformClick();
        }

        public static async Task CheckBluetoothIsEnabledAsync()
        {
            bleRadio_ready = false;
            var radios = await Radio.GetRadiosAsync();
            var bluetoothRadio = radios.FirstOrDefault(radio => radio.Kind == RadioKind.Bluetooth);
            if (bluetoothRadio != null && bluetoothRadio.State == RadioState.On) bleRadio_ready = true;
        }

        string readRegistry(string mySubkey)
        {
            string ret = "";
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER");
            if (key != null)
            {
                ret = key.GetValue(mySubkey).ToString();
                key.Close();
            }
            return ret;
        }
        ulong readRegistry_UL(string mySubkey)
        {
            ulong ul = 0;
            string ret = "";
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER");
            if (key != null)
            {
                ret = key.GetValue(mySubkey).ToString();
                key.Close();
            }
            ulong.TryParse(ret, out ul);

            return ul;
        }

        void writeRegistry(string mySubkey, string value)
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER", true);
            if (key == null)
            {
                RegistryKey key2 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com", true);
                if (key2 == null)
                {
                    RegistryKey key3 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE", true);
                    key3.CreateSubKey("ceezblog.com");
                    key3.Close();
                    key2 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com", true);

                }
                key2.CreateSubKey("BUZZER");
                key2.Close();

                key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER", true);
            }

            key.SetValue(mySubkey, value);
            key.Close();
        }

        void writeRegistry(string mySubkey, ulong value)
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER", true);
            if (key == null)
            {
                RegistryKey key2 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com", true);
                if (key2 == null)
                {
                    RegistryKey key3 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE", true);
                    key3.CreateSubKey("ceezblog.com");
                    key3.Close();
                    key2 = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com", true);

                }
                key2.CreateSubKey("BUZZER");
                key2.Close();

                key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\ceezblog.com\BUZZER", true);
            }

            key.SetValue(mySubkey, value.ToString());
            key.Close();
        }



        private void bt_Scan_Click(object sender, EventArgs e)
        {

            if (ble_watcher.Status == BluetoothLEAdvertisementWatcherStatus.Started)
            {
                scan_timer.Stop();
                ble_watcher.Stop();
                //deviceWatcher.Stop();
                bt_Scan.Text = "SCAN";
                scan_tick_timer.Stop();
                return;
            }

            scan_timer.Interval = 60000; // scan for 60s then stop
            scan_timer.Start();
            bt_Scan.Text = "STOP";
            ble_watcher.Start();
            //deviceWatcher.Start();

            scan_tick_timer.Interval = 130;
            scan_tick_timer.Start();
            _ble_dev_list.Clear();

        }

        private void btConnect_Click(object sender, EventArgs e)
        {
            if (!isConnect)
            {
                if (lbox_BLE_list.Items.Count == 0 || lbox_BLE_list.SelectedIndex == -1) return;
                try { if (lbox_BLE_list.SelectedItem.Equals(null)) return; }
                catch { return; }

                scan_timer.Stop();
                ble_watcher.Stop();
                bt_Scan.Text = "SCAN";
                if (lbox_BLE_list.Items.Count > 0 && _ble_dev_list.Count > 0 && lbox_BLE_list.SelectedIndex >= 0 && lbox_BLE_list.SelectedIndex <= _ble_dev_list.Count)
                {
                    var selected_dev = _ble_dev_list[lbox_BLE_list.SelectedIndex];
                    _ = Connect_BLE(selected_dev.address);
                }

                //tb_Stat.Text = "Connecting...";
                bt_Connect.Enabled = false;
            }
            else //disconnect
            {
                _ = Disconnect_BLE();

                isConnect = false;
                bt_Connect.Text = "CONNECT";
                bt_Connect.Enabled = true;
                lbox_BLE_list.Visible = true;
            }

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            bleObj?.Dispose();  //check for null then dispose.

        }


        private void lbxBLE_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbox_BLE_list.SelectedIndex >= 0) bt_Connect.Enabled = true;
            else bt_Connect.Enabled = false;
            /*
            if (bleObj != null && bleObj.ConnectionStatus == BluetoothConnectionStatus.Connected)
            {
                btConnect.Enabled = true;
                btConnect.Text = "DISCONNECT";
            }*/
        }

        void Characteristic_ValueChanged(GattCharacteristic sender, GattValueChangedEventArgs args)
        {
            //var newValue = Utilities.FormatValue(args.CharacteristicValue, _dataFormat);

            byte[] data;
            CryptographicBuffer.CopyToByteArray(args.CharacteristicValue, out data);
            ProcessData(data);
        }

        //private byte[] uchar4 = new byte[4]; // this to store the convert string

        private byte[] Uint16_to_HexChar4(UInt16 number16)
        {
            byte[] uchar4 = new byte[4];

            int halfbyte_A = number16 >> 12, halfbyte_B = (number16 >> 8) & 0x0F, halfbyte_C = (number16 & 0xF0) >> 4, halfbyte_D = number16 & 0x0F;
            uchar4[0] = halfbyte_to_char((byte)halfbyte_A);
            uchar4[1] = halfbyte_to_char((byte)halfbyte_B);
            uchar4[2] = halfbyte_to_char((byte)halfbyte_C);
            uchar4[3] = halfbyte_to_char((byte)halfbyte_D);
            return uchar4;
        }

        private byte[] Uint8_to_HexChar2(byte number8)
        {
            byte[] uchar2 = new byte[2];

            int halfbyte_A = number8 >> 4, halfbyte_B = number8 & 0x0F;
            uchar2[0] = halfbyte_to_char((byte)halfbyte_A);
            uchar2[1] = halfbyte_to_char((byte)halfbyte_B);
            return uchar2;
        }

        byte halfbyte_to_char(byte halfbyte)
        {
            if (halfbyte > 15) return (byte)48; //as '0'
            if (halfbyte < 10) return (byte)(48 + halfbyte);
            if (halfbyte >= 10) return (byte)(55 + halfbyte); //char(65) + halfbyte(10..15) - 10;
            return (byte)48;
        }

        int char_to_halfbyte(byte ch)
        {
            int k = 0;
            if (ch >= 48 && ch <= 57) k = ch - 48;  //as in '0'..'9' =
            if (ch >= 65 && ch <= 70) k = ch - 55; //
            return k;
        }

        int HexChar_to_uint32(byte[] puchar)
        {
            int a = char_to_halfbyte(puchar[0]),
                    b = char_to_halfbyte(puchar[1]),
                    c = char_to_halfbyte(puchar[2]),
                    d = char_to_halfbyte(puchar[3]),
                    e = char_to_halfbyte(puchar[4]),
                    f = char_to_halfbyte(puchar[5]),
                    g = char_to_halfbyte(puchar[6]),
                    h = char_to_halfbyte(puchar[7]);

            return (int)(a << 28) | (b << 24) | (c << 20) | (d << 16) | (e << 12) | (f << 8) | (g << 4) | h;
        }


        int HexChar_to_uint16(byte[] puchar)
        {
            int a = char_to_halfbyte(puchar[0]) << 12,
                    b = char_to_halfbyte(puchar[1]) << 8,
                    c = char_to_halfbyte(puchar[2]) << 4,
                    d = char_to_halfbyte(puchar[3]);
            int ret = a + b + c + d;

            return (int)ret;
        }

        // Convert 2-byte string to uint8
        int HexChar_to_uint8(byte[] puchar)
        {
            int a = char_to_halfbyte(puchar[0]) << 4, b = char_to_halfbyte(puchar[1]);
            return a + b;
        }

        bool dev_connected = false;
        void Callback_DeviceConnected()
        {
            check_connection_timer.Start();
            check_connection_timer.Interval = 5000;
            bt_Scan.Enabled = false;

            dev_connected = true;

            lbox_BLE_list.Enabled = false;
            ChangeText(lb_ble_name, bleObj.Name);

            if (saved_BLE_address_ul > 0)
            {
                reconnect_timer.Enabled = true;
            }
            bt_AutoConnect.Enabled = true;
            UpdateService.Enabled = true;
        }

        void Callback_DeviceDisconnected()
        {
            // change GUI

            bt_Scan.Enabled = true;
            lbox_BLE_list.Enabled = true;
            ChangeText(lb_ble_name, "");
            
            dev_connected = true;

            if (isAutoConnect) reconnect_timer.Enabled = true;
            else reconnect_timer.Enabled = false;
            UpdateService.Enabled = false;
        }

        void setDemoBTN()
        {
            switch(demo_no)
            {
                case 0:
                    if (lock_out) {ChangeLabel(lb_status, "Locked out", Color.Black, Color.Orange);}
                    else {ChangeLabel(lb_status, "Normal", Color.Black, Color.Lime);}
                    break;

                case 1:
                    ChangeLabel(lb_status, "No lock out", Color.Crimson, SystemColors.Info);
                    break;

                case 2:
                    ChangeLabel(lb_status, "LED chasing", Color.Crimson, SystemColors.Info);
                    break;

                case 3:
                    ChangeLabel(lb_status, "Blinking", Color.Crimson, SystemColors.Info);
                    break;
            }
        }

        void ProcessData(byte[] data)
        {
            byte[] val = new byte[2];
            int tnum = 0;
            for (int i = 0; i < data.Length-3; i++)
            {
                // tacho
                switch ((char) data[i])
                {
                    case '+':
                        if (data[i + 1] == 'R' || data[i + 1] == 'C')
                        {
                            reset_on = true;
                            i += 2;
                            demo_no = 0;
                        }
                        break;
                    
                    case '-':
                        if (data[i + 1] == 'R' || data[i + 1] == 'C')
                        {
                            reset_on = false;
                            i += 2;
                            demo_no = 0;
                        }
                        break;

                    case 'V':
                        val[0] = data[i + 1];
                        val[1] = data[i + 2];
                        prev_player = HexChar_to_uint8(val);
                        i += 2;
                        break;

                    case 'P':
                        val[0] = data[i + 1];
                        val[1] = data[i + 2];
                        current_player = HexChar_to_uint8(val);
                        if (current_player != 0) { lock_out = true; }
                        else lock_out = false;
                        i += 2;
                        break;

                    case 'M':
                        val[0] = data[i + 1];
                        val[1] = data[i + 2];
                        tnum = HexChar_to_uint8(val);
                        if (tnum > 0 && tnum < 4)
                        demo_no = tnum;
                        setDemoBTN();
                        i += 2;
                        break;

                    case 'L':
                        val[0] = data[i + 1];
                        val[1] = data[i + 2];
                        lamp_delay = HexChar_to_uint8(val);
                        i += 2;
                        break;


                    default:
                        break;

                } // end switch{}

            } //end for()

        }



        private void scan_timer_Tick(object sender, EventArgs e)
        {
            bt_Scan.Text = "SCAN";
            //AppendText(tb_Stat, Environment.NewLine);
            //AppendText(tb_Stat, "Scanning stopped.");
            scan_timer.Stop();
            scan_tick_timer.Stop();
            ble_watcher.Stop();
        }

        //private int min_count;
        //private int sec_count;
        private void check_conenction_timer_Tick(object sender, EventArgs e)
        {
            if (bleObj != null) if (bleObj.ConnectionStatus == BluetoothConnectionStatus.Disconnected)
                {

                    isConnect = false;
                    bt_Connect.Text = "CONNECT";

                    Callback_DeviceDisconnected();
                }


        }


        private int progress_count;
        private bool progress_direction_up = true;

        private const int bar_len = 12;
        // scanning animation
        private void scan_tick_timer_Tick(object sender, EventArgs e)
        {
            string text = "";

            for (int i = 0; i <= bar_len; i++)
            {
                if (i < progress_count) text += " ";
                if (i == progress_count) text += "...";
                if (i > progress_count) text += " ";
            }

            lb_ble_name.Text = text;

            if (progress_direction_up) progress_count++;
            else progress_count--;

            if (progress_count >= bar_len) progress_direction_up = false;
            if (progress_count <= 0) progress_direction_up = true;
        }

        private void lbox_BLE_list_DoubleClick(object sender, EventArgs e)
        {
            if (lbox_BLE_list.SelectedIndex >= 0)
            {
                bt_Connect.PerformClick();
            }
        }

        private void reconnect_timer_Tick(object sender, EventArgs e)
        {
            if (!isConnect && current_dev_address > 0) _ = Connect_BLE(current_dev_address);
        }

        private void UpdateBarService_Tick(object sender, EventArgs e)
        {
            if (dev_connected)
            {                
                bt_demo1.Enabled = true;
                bt_demo2.Enabled = true;
                bt_demo3.Enabled = true;
                lb_RESET.BackColor = SystemColors.Info;

                setDemoBTN();

                if (current_player > 0)
                {
                    lb_player.Text = "#" + current_player.ToString();
                    lock_out = true;
                }
                else
                {
                    lb_player.Text = "";
                    lock_out = false;
                }

                if (prev_player > 0) lb_last.Text = "#" + prev_player.ToString();
                else lb_last.Text = "";

                if (lamp_delay > 0 && tb_delay.ReadOnly == true) tb_delay.Text = lamp_delay.ToString() + " s";
                //else tb_delay.Text = "";

                if (reset_on) lb_RESET.BackColor = Color.Blue;
                else lb_RESET.BackColor = SystemColors.Info;
            }
            else
            {
                
                bt_demo1.Enabled = false;
                bt_demo2.Enabled = false;
                bt_demo3.Enabled = false;
                lb_player.Text = "";
                lb_last.Text = "";
                tb_delay.Text = "";
                lb_RESET.BackColor = SystemColors.ButtonFace;
            }

            
        }

        private void bt_clear_auto_Click(object sender, EventArgs e)
        {
            writeRegistry("BLE_name", "");
            writeRegistry("BLE_address", "");
            writeRegistry("AutoConnect", "false");

            saved_BLE_name_str = "";
            saved_BLE_address_ul = 0;
            isAutoConnect = false;

            bt_Scan.Enabled = true;
            bt_Connect.Enabled = true;
            lbox_BLE_list.Enabled = true;
            lb_SavedBLE_name.Text = "";
        }
        private void bt_AutoConnect_Click(object sender, EventArgs e)
        {
            if (!isConnect) return;

            writeRegistry("BLE_name", lb_ble_name.Text);
            writeRegistry("BLE_address", current_dev_address);
            writeRegistry("AutoConnect", "true");

            saved_BLE_name_str = lb_ble_name.Text;
            saved_BLE_address_ul = current_dev_address;
            isAutoConnect = true;

            lb_ble_name.Text = saved_BLE_name_str;
            bt_Scan.Enabled = false;
            //bt_Connect.Enabled = false;
            lbox_BLE_list.Enabled = false;
            lb_SavedBLE_name.Text = saved_BLE_name_str;
        }

        private void bt_demo1_Click(object sender, EventArgs e)
        {
            byte[] text = new byte[4];
            text[0] = (byte)'M';
            text[1] = (byte)'0';
            text[2] = (byte)'1';
            text[3] = BM_SEPARATOR;
            //text[4] = 0;
            _ = SendData_BLE(text);
        }

        private void bt_demo2_Click(object sender, EventArgs e)
        {
            byte[] text = new byte[4];
            text[0] = (byte)'M';
            text[1] = (byte)'0';
            text[2] = (byte)'2';
            text[3] = BM_SEPARATOR;
            //text[4] = 0;
            _ = SendData_BLE(text);
        }

        private void bt_demo3_Click(object sender, EventArgs e)
        {
            byte[] text = new byte[4];
            text[0] = (byte)'M';
            text[1] = (byte)'0';
            text[2] = (byte)'3';
            text[3] = BM_SEPARATOR;
            //text[4] = 0;
            _ = SendData_BLE(text);
        }

        private void lb_RESET_Click(object sender, EventArgs e)
        {
            byte[] text = new byte[4];
            text[0] = (byte)'-';
            text[1] = (byte)'C';
            text[2] = (byte)'L';
            text[3] = BM_SEPARATOR;
            //text[4] = 0;
            _ = SendData_BLE(text);
        }

        void ble_setLampDelay(byte second)
        {
            byte[] text = new byte[4];
            byte[] ch;// = new char[2];
            ch = Uint8_to_HexChar2(second);

            text[0] = (byte)'L';
            text[1] = ch[0];
            text[2] = ch[1];
            text[3] = BM_SEPARATOR;
            //text[4] = 0;
            _ = SendData_BLE(text);
        }

        private void tb_delay_KeyUp(object sender, KeyEventArgs e)
        {
            //int k = e.KeyValue;

            if (e.KeyCode == Keys.Escape)
            {
                tb_delay.ReadOnly = true;
                tb_delay.Text = lamp_delay.ToString() + " s";
                tb_delay.SelectionStart = tb_delay.Text.Length;
            }

            if (e.KeyCode == Keys.Enter)
            {
                byte k = 10;
                int t;
                int.TryParse(tb_delay.Text, out t);
                if (t > 60 || t < 1) t = 10; //invalid value
                k = (byte)t;
                if (t != lamp_delay) // update otherwise doing nothing
                {
                    ble_setLampDelay(k);
                }

                tb_delay.ReadOnly = true;
                tb_delay.Text = lamp_delay.ToString() + " s";
                tb_delay.SelectionStart = tb_delay.Text.Length;
            }

            //tb_delay.ReadOnly = true;
            //if (k == VirtualKey.Enter)
        }

        private void tb_delay_DoubleClick(object sender, EventArgs e)
        {
            if (!dev_connected) return; //if there is no client connected

            tb_delay.ReadOnly = false;
            tb_delay.Text = lamp_delay.ToString();
            tb_delay.SelectionStart = tb_delay.Text.Length;
        }

        private void tb_delay_Leave(object sender, EventArgs e)
        {
            tb_delay.ReadOnly = true;
            tb_delay.Text = lamp_delay.ToString() + " s";
            tb_delay.SelectionStart = tb_delay.Text.Length;
        }

        private void MainDialog_ResizeBegin(object sender, EventArgs e)
        {

        }

        private void MainDialog_ResizeEnd(object sender, EventArgs e)
        {

        }

        private void TranslateService_Tick(object sender, EventArgs e)
        {

        }
    }
    public class My_BLE_Device
    {
        public string name;
        public ulong address;
        public short RSSI;

        public My_BLE_Device(string device_name, ulong device_address, short my_RSSI)
        {
            name = device_name;
            address = device_address;
            RSSI = my_RSSI;
        }
    }


    // Provide TimeoutAfter method to cancel the task after specific time, this for BLE connection without blocking the app
    public static class TaskExtensions
    {
        public static async Task<TResult> TimeoutAfter<TResult>(this Task<TResult> task, ulong milisecond)
        {
            using (var timeoutCancellationTokenSource = new CancellationTokenSource())
            {
                var completedTask = await Task.WhenAny(task, Task.Delay(TimeSpan.FromMilliseconds(milisecond), timeoutCancellationTokenSource.Token));
                if (completedTask == task)
                {
                    timeoutCancellationTokenSource.Cancel();
                    return await task;  // Very important in order to propagate exceptions
                }
                else
                {
                    throw new TimeoutException("The operation has timed out.");
                }
            }
        }
    }

}
