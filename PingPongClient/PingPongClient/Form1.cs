using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;

namespace PingPongClient
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            btnSend.Enabled = false;
            btnSend.Text = "Ждём ответ от сервера";

            try
            {
                // Берем URL из текст бокса
                string url = txtUrl.Text;

                // 2. Отправляем GET запрос
                HttpResponseMessage response = await client.GetAsync(url);

                // 3. Проверяем, успешен ли ответ (код 200)
                if (response.IsSuccessStatusCode)
                {
                    // Читаем текст ответа
                    string responseBody = await response.Content.ReadAsStringAsync();

                    // Выводим результат
                    lblResult.Text = $"Ответ: {responseBody}";
                    lblResult.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    // Если ошибка (404, 500 и т.д.)
                    lblResult.Text = $"Ошибка сервера: {(int)response.StatusCode}";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                // Если не удалось соединиться (например, сервер не запущен)
                lblResult.Text = $"Ошибка подключения:\n{ex.Message}";
                lblResult.ForeColor = System.Drawing.Color.Red;
                
            }
            finally
            {
                // Возвращаем кнопку в исходное состояние
                btnSend.Enabled = true;
                btnSend.Text = "Отправить Ping";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
