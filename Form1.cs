using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastDzReceiverr
{
    public partial class Form1 : Form
    {
        UdpClient receiver;
        IPEndPoint remoteEp;

        public Form1()
        {
            InitializeComponent();

            string multicastIpStr = "229.0.0.222";
            IPAddress multicastIp = IPAddress.Parse(multicastIpStr);
            int port = 9050;

            receiver = new UdpClient(port);
            receiver.JoinMulticastGroup(multicastIp);

            remoteEp = new IPEndPoint(IPAddress.Any, 0);

            Task.Run(() =>
            {
                while (true)
                {
                    byte[] buffer = receiver.Receive(ref remoteEp);

                    string message = Encoding.UTF8.GetString(buffer);

                    Invoke(() =>
                    {
                        textBox1.Text = message;
                    });
                }
            });
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}