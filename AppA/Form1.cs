using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSendToB_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string price = txtPrice.Text;
            string message = $"{name}|{price}";

            try
            {
                using (var client = new TcpClient("127.0.0.1", 5000)) // chạy trên cùng máy
                using (var writer = new StreamWriter(client.GetStream()))
                using (var reader = new StreamReader(client.GetStream()))
                {
                    await writer.WriteLineAsync(message);
                    await writer.FlushAsync();

                    lblResponse.Text = "Đã gửi sang AppB, chờ phản hồi...";

                    string response = await reader.ReadLineAsync();
                    lblResponse.Text = "Phản hồi từ AppB: " + response;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được tới AppB: " + ex.Message);
            }
        }
    }
}