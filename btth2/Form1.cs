using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppB
{
    public partial class Form1 : Form
    {
        TcpListener server;
        StreamWriter writer; // Dùng để gửi phản hồi

        public Form1()
        {
            InitializeComponent();
            // Tắt kiểm tra luồng để đơn giản hóa bài thực hành
            Control.CheckForIllegalCrossThreadCalls = false;
            StartServer();
        }

        private async void StartServer()
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                while (true)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    var stream = client.GetStream();
                    var reader = new StreamReader(stream);
                    writer = new StreamWriter(stream) { AutoFlush = true };

                    // Đọc dữ liệu từ AppA
                    string data = await reader.ReadLineAsync();
                    if (!string.IsNullOrEmpty(data))
                    {
                        lblInfo.Text = "Nhận được: " + data; // Hiển thị dữ liệu
                        btnSendBack.Enabled = true;         // MỞ KHÓA NÚT GỬI
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnSendBack_Click(object sender, EventArgs e)
        {
            if (writer != null)
            {
                await writer.WriteLineAsync(txtFeedback.Text);
                MessageBox.Show("Đã gửi phản hồi!");
                btnSendBack.Enabled = false; // Gửi xong lại khóa lại
            }
        }
    }
}