using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XiahPacketLogger
{
    public partial class NewFilterForm : Form
    {
        public NewFilterForm()
        {
            InitializeComponent();
        }

        public string PacketName { get { return nameBox.Text; } }
        public short PacketID { get { return short.Parse(idBox.Text); } }
    }
}
