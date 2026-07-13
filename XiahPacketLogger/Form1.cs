using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Tamir.IPLib;
using Tamir.IPLib.Packets;
using System.Threading;
using System.IO;

namespace XiahPacketLogger
{
    public partial class Form1 : Form
    {
        private List<TextPlugins> Plugins = new List<TextPlugins>();
        #region Types
        public Thread mainTrd = null;
        public bool isRunning = false;
        public PcapDeviceList devices = null;
        public PcapDevice device = null;
        public int packetsCaptured = 0;
        public byte key = 0;
        public string port = null;
        public string LoggerName = null;
        #endregion

        public Form1()
        {
            InitializeComponent();
            InitDeviceList();
            InitPacketPluginsList();
            AddLog("Select log interface to start packet capture");
        }

        private void InitDeviceList()
        {
            try
            {
                /* Retrieve the device list */
                devices = SharpPcap.GetAllDevices();

                /*If no device exists, print error */
                if (devices.Count < 1)
                {
                    //m_Messages.Text = "No device found on this machine";
                    return;
                }

                int i = 0;

                /* Scan the list printing every entry */
                list_interfaces.BeginUpdate();

                foreach (PcapDevice dev in devices)
                {
                    /* Description */
                    ListViewItem item = new ListViewItem();
                    item.Text = dev.PcapDescription;
                    list_interfaces.Items.Add(item);
                    i++;
                }

                list_interfaces.EndUpdate();
                devices.Clear();
            }
            catch (Exception error)
            {
                MessageBox.Show("Exception: " + error.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitPacketPluginsList()
        {
            DirectoryInfo di = new DirectoryInfo(".//Packets");
            FileInfo[] rgFiles = di.GetFiles("*.xp");
            foreach (FileInfo fi in rgFiles)
            {
                IniFile asd = new IniFile(fi.FullName);

                try
                {
                    TextPlugins addNew = new TextPlugins()
                    {
                        PacketName = asd.IniReadValue("Packet Data", "PacketName"),
                        PacketID = Convert.ToInt16(asd.IniReadValue("Packet Data", "PacketID")),
                        Filter = true
                    };

                    Plugins.Add(addNew);
                    ListViewItem item1 = new ListViewItem(addNew.PacketName, 0);
                    item1.SubItems.Add(addNew.PacketID.ToString());
                    item1.SubItems.Add(addNew.Filter.ToString());
                    list_filter.Items.Add(item1);
                }
                catch
                {
                    return;
                }

            }
            string pluginLog = string.Format("{0} Packet Plugins loaded.", Plugins.Count);
            AddLog(pluginLog);
        }

        delegate void LogDel(string text);
        delegate void PacketDel(ListViewItem item);
        delegate void PacketClear();

        private void PacketListClear()
        {
            if (this.list_packets.InvokeRequired)
            {
                this.list_packets.Invoke(new PacketClear(PacketListClear), new object[] { });
            }
            else
            {
                this.list_packets.Items.Clear();
            }
        }

        private void AddPacketListItem(ListViewItem item)
        {
            if (this.list_packets.InvokeRequired)
            {
                this.list_packets.Invoke(new PacketDel(AddPacketListItem), new object[] { item });
            }
            else
            {
                list_packets.Items.Add(item);
            }
        }

        private void AddLog(string text)
        {
            if (this.list_log.InvokeRequired)
            {
                this.list_log.Invoke(new LogDel(AddLog), new object[] { text });
            }
            else
            {
                list_log.BeginUpdate();
                DateTime tid = DateTime.Now;
                string logtid = tid.ToString("[dd-MM-yy] [HH:mm:ss]");
                ListViewItem item1 = new ListViewItem(logtid, 0);
                item1.SubItems.Add(text);
                list_log.Items.Add(item1);
                list_log.EndUpdate();
                list_log.EnsureVisible(list_log.Items.Count - 1);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void attachToProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process[] getProcs = Process.GetProcessesByName("XiahGXClient");
            if (getProcs.Count() >= 1)
            {
                IntPtr handle = getProcs[0].Handle;
                key = Memory.ReadByte(handle, 0x006633B8);
                AddLog("Key acquired from memory: " + key.ToString("X2"));
            }
            else
            {
                MessageBox.Show("No XiahGXClient.exe running", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("IExplore.exe", "http://www.xiahdev.org");
        }

        private void port_dropbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (port_dropbox.SelectedIndex == 0)
                port = "tcp port 8500";
            if (port_dropbox.SelectedIndex == 1)
                port = "tcp port 9000";
        }

        private void list_interfaces_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (!isRunning)
            {
                if (port != null)
                {

                    DialogResult res = MessageBox.Show("Start Logging on selected interface?", "Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (res == DialogResult.OK)
                    {
                        this.mainTrd = new Thread(new ThreadStart(Start));
                        this.mainTrd.IsBackground = true;
                        this.mainTrd.Start();
                        stop_Button.Enabled = true;
                        isRunning = true;
                        LoggerName = list_interfaces.FocusedItem.Text;
                        list_interfaces.Enabled = false;
                    }
                }
                else
                    MessageBox.Show("Select server from dropdownlist to log");
            }
        }

        private void Start()
        {
            TextLog.TextLog.Start();
            TextLog.TextLog.LogText();
            PacketListClear();

            string tofind = LoggerName;
            TextLog.TextLog.Log(true, "Starting logger on device " + tofind);
            AddLog("Starting logger on device " + tofind);

            PcapDeviceList devices = SharpPcap.GetAllDevices();

            int i = 0;
            bool found = false;
            foreach (PcapDevice dev in devices)
            {
                if (dev.PcapDescription.Contains(tofind))
                {
                    found = true;
                    break;
                }
                i++;
            }
            if (!found)
            {
                //this.SetText("Error Finding Device (?).");
                return;
            }

            device = devices[i];

            //Register our handler function to the 'packet arrival' event
            device.PcapOnPacketArrival += new SharpPcap.PacketArrivalEvent(device_PcapOnPacketArrival);

            //Open the device for capturing
            //true -- means promiscuous mode
            //1000 -- means a read wait of 1000ms
            device.PcapOpen(true, 1000);

            AddLog("Capturing packets.");

            //Associate the filter with this capture
            device.PcapSetFilter(port);
            devices.Clear();

            //Start capture 'INFINTE' number of packets
            device.PcapCapture(SharpPcap.INFINITE);
        }

        private void device_PcapOnPacketArrival(object sender, Packet packet)
        {
            string log = "";
            try
            {
                if (packet is TCPPacket)
                {
                    TCPPacket tcp = (TCPPacket)packet;
                    if (tcp.Data.Length <= 0) { return; }
                    if (tcp.Data[0] == 0x00 && tcp.Data[2] == 0x01)
                    {
                        if (tcp.Data[0] == 0x00 && tcp.Data[2] == 0x01)
                        {
                            key = tcp.Data[4];
                            AddLog("Key acquired: " + tcp.Data[4].ToString("X"));
                        }
                    }
                    else
                    {
                        XiahPacket p = new XiahPacket(tcp.Data);
                        p.Length = tcp.Data.Length;
                        if (p.ReadInt() == 0)
                            return;

                        List<XiahPacket> packets = GetStackedPackets(p);
                        foreach (XiahPacket xp in packets)
                        {
                            packetsCaptured++;
                            short PacketID = xp.ReadShort();

                            TextPlugins newPacket = ContainsPlugin(PacketID);
                            if (newPacket != null)
                            {
                                if (!newPacket.Filter)
                                {
                                    TextLog.TextLog.Log(true, "[RAW DATA] Got packet from port: " + tcp.SourcePort + " to port: " + tcp.DestinationPort);
                                    log = TextLog.TextLog.LogHex(xp.GetBuffer(), xp.Length);

                                    ListViewItem item1 = new ListViewItem(packetsCaptured.ToString());
                                    item1.SubItems.Add(newPacket.PacketName);
                                    item1.SubItems.Add(newPacket.PacketID.ToString());
                                    item1.SubItems.Add(xp.Length.ToString());
                                    if (tcp.SourcePort != 9000)
                                        item1.SubItems.Add("Send");
                                    else
                                        item1.SubItems.Add("Recv");
                                    item1.Name = log;
                                    AddPacketListItem(item1);
                                }
                                // make some bool for enabling to show these packets
                                // then show the plugin name etc on packet list :)
                            }
                            else
                            {
                                // Log packet
                                TextLog.TextLog.Log(true, "[RAW DATA] Got packet from port: " + tcp.SourcePort + " to port: " + tcp.DestinationPort);
                                log = TextLog.TextLog.LogHex(xp.GetBuffer(), xp.Length);


                                ListViewItem item1 = new ListViewItem(packetsCaptured.ToString());
                                item1.SubItems.Add(tcp.SourceAddress + ":" + tcp.SourcePort);
                                item1.SubItems.Add(tcp.DestinationAddress + ":" + tcp.DestinationPort);
                                item1.SubItems.Add(xp.Length.ToString());
                                if (tcp.SourcePort != 9000)
                                    item1.SubItems.Add("Send");
                                else
                                    item1.SubItems.Add("Recv");
                                item1.Name = log;
                                AddPacketListItem(item1);
                            }
                        }
                    }
                }
            }
            catch (Exception error)
            {
                //TextLog.TextLog.Log(true, "Capture error : " + error.Message);
                //AddLog("Capture error : " + error.Message);
            }
        }

        private List<XiahPacket> GetStackedPackets(XiahPacket buffer)
        {
            List<XiahPacket> returnPackets = new List<XiahPacket>();
            int curByte = 0;
            int maxByte = buffer.Length;

            while (curByte < maxByte)
            {
                int parsedLength = buffer.ReadShort((curByte + 2)) + 4;
                if (parsedLength >= 1000)
                    break;

                byte[] parsed = buffer.ReadBytesFrom(curByte, parsedLength);
                curByte += parsedLength;
                if (parsed == null)
                    break; ;

                XiahPacket Parsed = new XiahPacket(parsed);
                Parsed.Length = parsedLength;

                returnPackets.Add(Parsed);
            }

            return returnPackets;
        }

        private TextPlugins ContainsPlugin(short PacketID)
        {
            try
            {
                TextPlugins returnPlugin = Plugins.Where(x => x.PacketID == PacketID).Single();
                return returnPlugin;
            }
            catch
            {
                return null;
            }
        }

        private TextPlugins ContainsPlugin(string PacketName)
        {
            try
            {
                TextPlugins returnPlugin = Plugins.Where(x => x.PacketName == PacketName).Single();
                return returnPlugin;
            }
            catch
            {
                return null;
            }
        }

        private void list_packets_SelectedIndexChanged(object sender, EventArgs e)
        {
            packet_hexBox.Text = list_packets.FocusedItem.Name.ToString();
        }

        private void stop_Button_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                if (device != null)
                {
                    device.PcapClose();
                }
                if (this.mainTrd != null)
                {
                    this.mainTrd.Abort();
                }
                stop_Button.Enabled = false;
                isRunning = false;
                list_interfaces.Enabled = true;
                AddLog("Stopped packet capturing.");
                AddLog("Total packets captured this session = " + packetsCaptured);
                TextLog.TextLog.Log(true, "Stopped packet capturing.");
                TextLog.TextLog.Log(true, "Total packets captured this session = " + packetsCaptured);
                TextLog.TextLog.Shutdown();
            }
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This allows you to use the same instance of packetlogger to log packets", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            key = 0;
            MessageBox.Show("Key is resetted");
        }

        bool disable = true;

        private void disableallfilter_button_Click(object sender, EventArgs e)
        {
            if (disable)
            {
                list_filter.Items.Clear();
                foreach (TextPlugins p in Plugins)
                {
                    p.Filter = false;
                    ListViewItem item1 = new ListViewItem(p.PacketName, 0);
                    item1.SubItems.Add(p.PacketID.ToString());
                    item1.SubItems.Add(p.Filter.ToString());
                    list_filter.Items.Add(item1);
                }
                disableallfilter_button.Text = "Enable all";
                disable = !disable;
            }
            else
            {
                list_filter.Items.Clear();
                foreach (TextPlugins p in Plugins)
                {
                    p.Filter = true;
                    ListViewItem item1 = new ListViewItem(p.PacketName, 0);
                    item1.SubItems.Add(p.PacketID.ToString());
                    item1.SubItems.Add(p.Filter.ToString());
                    list_filter.Items.Add(item1);
                }
                disableallfilter_button.Text = "Disable all";
                disable = !disable;
            }
        }

        private void disablefilter_button_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in list_filter.SelectedItems)
            {
                TextPlugins iten = ContainsPlugin(item.Text);
                iten.Filter = false;
                foreach (ListViewItem.ListViewSubItem sub in item.SubItems)
                {
                    if (sub.Text == "True")
                        sub.Text = "False";
                    else if (sub.Text == "False")
                        sub.Text = "True";
                }
            }
        }

        private void list_filter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void addfilter_button_Click(object sender, EventArgs e)
        {
            NewFilterForm newFilterForm = new NewFilterForm();

            DialogResult result = newFilterForm.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
            {
                TextPlugins conflict = null;
                conflict = ContainsPlugin(newFilterForm.PacketID);
                if (conflict != null)
                    MessageBox.Show("Plugin exists");
                else
                {
                    IniFile ini = new IniFile(@"Packets\"+ newFilterForm.PacketName + ".xp");
                    ini.IniWriteValue("Packet Data", "PacketName", newFilterForm.PacketName);
                    ini.IniWriteValue("Packet Data", "PacketID", newFilterForm.PacketID.ToString());
                    ReloadPacketList();
                }
                //here you go like newFilterForm.PacketName and newFilterform.PacketID
            }
        }

        private void ReloadPacketList()
        {
            Plugins.Clear();
            list_filter.Items.Clear();
            InitPacketPluginsList();
        }

        private void clearlog_button_Click(object sender, EventArgs e)
        {
            PacketListClear();
        }

        private void list_interfaces_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
