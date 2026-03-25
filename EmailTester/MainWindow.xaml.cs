using EmailTester.Properties;
using EmailTester.Services;
using System.Windows;
using System.Windows.Controls;

namespace EmailTester;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
    }

    // ------------------------------------------------------------------
    // 載入設定（含密碼解密後填入 PasswordBox）
    // ------------------------------------------------------------------
    private void LoadSettings()
    {
        var s = AppSettings.Default;
        TxtMailFrom.Text     = s.MailFrom;
        TxtMailFromName.Text = s.MailFromName;
        TxtMailServer.Text   = s.MailServer;
        TxtMailPort.Text     = s.MailPort;
        TxtMailAccount.Text  = s.MailAccount;
        TxtMailTo.Text       = s.MailTo;
        TxtSendBody.Text     = s.SendBody;

        // PasswordBox 不支援 Binding，直接賦值（已從 DPAPI 解密的明碼）
        PbMailPassword.Password = s.MailPassword;
    }

    // ------------------------------------------------------------------
    // 儲存設定（密碼由 AppSettings.Save() 在儲存前加密）
    // ------------------------------------------------------------------
    private void SaveSettings()
    {
        var s = AppSettings.Default;
        s.MailFrom     = TxtMailFrom.Text.Trim();
        s.MailFromName = TxtMailFromName.Text.Trim();
        s.MailServer   = TxtMailServer.Text.Trim();
        s.MailPort     = TxtMailPort.Text.Trim();
        s.MailAccount  = TxtMailAccount.Text.Trim();
        s.MailPassword = PbMailPassword.Password;     // ← 明碼僅在記憶體
        s.MailTo       = TxtMailTo.Text.Trim();
        s.SendBody     = TxtSendBody.Text;
        s.Save();   // ← Save() 內部使用 DPAPI 加密後才寫入磁碟
    }

    // ------------------------------------------------------------------
    // 送出按鈕
    // ------------------------------------------------------------------
    private async void BtnSend_Click(object sender, RoutedEventArgs e)
    {
        // 基本驗證
        if (string.IsNullOrWhiteSpace(TxtMailFrom.Text) ||
            string.IsNullOrWhiteSpace(TxtMailServer.Text) ||
            string.IsNullOrWhiteSpace(TxtMailTo.Text))
        {
            ShowError("請填寫寄件者 Email、SMTP 伺服器及收件者 Email。");
            return;
        }

        if (!int.TryParse(TxtMailPort.Text, out int port) || port <= 0 || port > 65535)
        {
            ShowError("Port 號碼格式不正確（應為 1–65535）。");
            return;
        }

        // 儲存設定（密碼加密後寫入磁碟）
        SaveSettings();

        // 禁用按鈕，避免重複按
        BtnSend.IsEnabled = false;
        BtnSend.Content   = "傳送中...";
        HideStatus();

        try
        {
            await EmailSender.SendAsync(
                mailFrom    : TxtMailFrom.Text.Trim(),
                mailFromName: TxtMailFromName.Text.Trim(),
                mailServer  : TxtMailServer.Text.Trim(),
                mailPort    : port,
                mailAccount : TxtMailAccount.Text.Trim(),
                mailPassword: PbMailPassword.Password,  // ← 僅在發送時使用明碼，不寫入磁碟
                mailTo      : TxtMailTo.Text.Trim(),
                body        : TxtSendBody.Text
            );

            ShowSuccess($"郵件已成功發送至 {TxtMailTo.Text.Trim()}");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            BtnSend.IsEnabled = true;
            BtnSend.Content   = "傳送測試郵件";
        }
    }

    // ------------------------------------------------------------------
    // 狀態顯示 helper
    // ------------------------------------------------------------------
    private void ShowSuccess(string message)
    {
        BorderSuccess.Visibility = Visibility.Visible;
        BorderError.Visibility   = Visibility.Collapsed;
        TxtStatusSuccess.Text    = $"✔ {message}";
    }

    private void ShowError(string message)
    {
        BorderError.Visibility   = Visibility.Visible;
        BorderSuccess.Visibility = Visibility.Collapsed;
        TxtStatusError.Text      = $"✘ 發送失敗：{message}";
    }

    private void HideStatus()
    {
        BorderSuccess.Visibility = Visibility.Collapsed;
        BorderError.Visibility   = Visibility.Collapsed;
    }

    // ------------------------------------------------------------------
    // 複製訊息按鈕（成功 / 失敗訊息區共用）
    // ------------------------------------------------------------------
    private async void CopyToClipboard(Button btn, string text)
    {
        Clipboard.SetText(text);
        string original  = btn.Content?.ToString() ?? "📋";
        btn.Content      = "✔";
        btn.IsEnabled    = false;
        await Task.Delay(1500);
        btn.Content      = original;
        btn.IsEnabled    = true;
    }

    private void BtnCopySuccess_Click(object sender, RoutedEventArgs e)
        => CopyToClipboard(BtnCopySuccess, TxtStatusSuccess.Text);

    private void BtnCopyError_Click(object sender, RoutedEventArgs e)
        => CopyToClipboard(BtnCopyError, TxtStatusError.Text);
}
