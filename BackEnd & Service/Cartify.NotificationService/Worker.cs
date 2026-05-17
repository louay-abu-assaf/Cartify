using Microsoft.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    // ضع نص الاتصال بقاعدة البيانات الخاص بك هنا

    private readonly string _connectionString = "Server=.;Database=OnlineStoee;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;";

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

            // 1. جلب المهمات التي لم تُرسل بعد (Status = 0) وإرسالها
            await ProcessNotificationsAsync();

            // 2. الانتظار لمدة 10 ثوانٍ قبل الفحص مرة أخرى
            await Task.Delay(10000, stoppingToken);
        }
    }

    private async Task ProcessNotificationsAsync()
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var sql = "SELECT TOP 5 * FROM NotificationQueue WHERE Status = 0 ORDER BY CreatedAt ASC";

        using var cmd = new SqlCommand(sql, conn);
        using var reader = await cmd.ExecuteReaderAsync();

        // سنخزن البيانات في قائمة مؤقتة لتجنب إبقاء الـ Reader مفتوحاً أثناء الإرسال
        var tasks = new List<NotificationTask>();
        while (await reader.ReadAsync())
        {
            tasks.Add(new NotificationTask
            {
                Id = (int)reader["QueueID"],
                Email = reader["RecipientEmail"].ToString(),
                Subject = reader["Subject"].ToString(),
                Body = reader["Body"].ToString()
            });
        }
        reader.Close(); // نغلقه يدوياً قبل البدء بالإرسال

        foreach (var task in tasks)
        {
            _logger.LogInformation("Attempting to send email to {email}", task.Email);
            bool success = await SendActualEmailAsync(task.Email, task.Subject, task.Body);

            // تحديث حالة السجل في قاعدة البيانات
            await UpdateNotificationStatusAsync(task.Id, success);
        }
    }

    private async Task<bool> SendActualEmailAsync(string recipient, string subject, string body)
    {
        try
        {
            // جلب الإيميل والباسورد من متغيرات النظام
            string smtpEmail = Environment.GetEnvironmentVariable("SMTP_EMAIL");
            string smtpPass = Environment.GetEnvironmentVariable("SMTP_PASSWORD");

            if (string.IsNullOrEmpty(smtpEmail) || string.IsNullOrEmpty(smtpPass))
            {
                _logger.LogError("SMTP credentials are not set in environment variables.");
                return false; 
            }

            using var message = new MailMessage();
            message.To.Add(new MailAddress(recipient));
            message.Subject = subject;
            message.Body = body;
            message.From = new MailAddress(smtpEmail, "My Store Support");

            using var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(smtpEmail, smtpPass),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to send email: {error}", ex.Message);
            return false;
        }
    }

    private async Task UpdateNotificationStatusAsync(int queueId, bool isSent, string errorMessage = null)
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            string sql = @"UPDATE NotificationQueue 
                           SET Status = @Status, 
                               ProcessedAt = GETDATE(), 
                               ErrorMessage = @Error 
                           WHERE QueueID = @ID";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Status", isSent ? 1 : -1);
            cmd.Parameters.AddWithValue("@Error", (object)errorMessage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ID", queueId);

            await cmd.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating database for QueueID {id}: {error}", queueId, ex.Message);
        }
    }

    // كلاس بسيط للمساعدة
    public class NotificationTask
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}