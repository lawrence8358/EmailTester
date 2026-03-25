using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailTester.Services;

/// <summary>
/// 使用 MailKit.Net.Smtp 發送測試電子郵件。
/// </summary>
public static class EmailSender
{
    /// <summary>
    /// 非同步發送電子郵件。
    /// </summary>
    /// <param name="mailFrom">寄件者 Email 地址</param>
    /// <param name="mailFromName">寄件者顯示名稱</param>
    /// <param name="mailServer">SMTP 伺服器主機名稱或 IP</param>
    /// <param name="mailPort">SMTP Port（25 / 465 / 587 等）</param>
    /// <param name="mailAccount">SMTP 登入帳號（可為空）</param>
    /// <param name="mailPassword">SMTP 登入密碼明文（已從 DPAPI 解密）</param>
    /// <param name="mailTo">收件者 Email 地址</param>
    /// <param name="body">郵件內文</param>
    /// <param name="cancellationToken">取消 Token</param>
    public static async Task SendAsync(
        string mailFrom,
        string mailFromName,
        string mailServer,
        int    mailPort,
        string mailAccount,
        string mailPassword,
        string mailTo,
        string body,
        CancellationToken cancellationToken = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(mailFromName, mailFrom));
        message.To.Add(MailboxAddress.Parse(mailTo));
        message.Subject = "Test Email";
        message.Body    = new TextPart("plain") { Text = body };

        // 根據 Port 自動選擇加密方式
        SecureSocketOptions socketOptions = mailPort switch
        {
            465  => SecureSocketOptions.SslOnConnect,
            587  => SecureSocketOptions.StartTls,
            25   => SecureSocketOptions.StartTlsWhenAvailable,
            _    => SecureSocketOptions.Auto
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(mailServer, mailPort, socketOptions, cancellationToken);

        // 僅當提供帳號密碼時才認證
        if (!string.IsNullOrWhiteSpace(mailAccount))
        {
            await client.AuthenticateAsync(mailAccount, mailPassword, cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
