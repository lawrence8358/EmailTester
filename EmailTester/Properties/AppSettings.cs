using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EmailTester.Properties;

/// <summary>
/// 應用程式設定，以 JSON 檔案持久化儲存。
/// 密碼欄位（MailPassword）使用 Windows DPAPI（CurrentUser）加密後以 Base64 儲存。
/// </summary>
public sealed class AppSettings
{
    // ---------------------------------------------------------------
    // 儲存路徑
    // ---------------------------------------------------------------
    private static readonly string StorePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "EmailTester",
        "settings.json");

    // ---------------------------------------------------------------
    // Singleton
    // ---------------------------------------------------------------
    private static AppSettings? _instance;
    public static AppSettings Default => _instance ??= Load();

    // ---------------------------------------------------------------
    // 設定欄位（明碼，僅在記憶體中）
    // ---------------------------------------------------------------
    public string MailFrom      { get; set; } = string.Empty;
    public string MailFromName  { get; set; } = string.Empty;
    public string MailServer    { get; set; } = string.Empty;
    public string MailPort      { get; set; } = "25";
    public string MailAccount   { get; set; } = string.Empty;
    public string MailTo        { get; set; } = string.Empty;
    public string SendBody      { get; set; } = "TestEmail";

    // ---------------------------------------------------------------
    // 密碼：記憶體中以明碼保存，JSON 中以 DPAPI 加密的 Base64 保存
    // ---------------------------------------------------------------
    [JsonIgnore]
    public string MailPassword { get; set; } = string.Empty;

    /// <summary>僅供 JSON 序列化使用：DPAPI 加密後的 Base64 字串</summary>
    public string MailPasswordEncrypted { get; set; } = string.Empty;

    // ---------------------------------------------------------------
    // 靜態載入
    // ---------------------------------------------------------------
    public static AppSettings Load()
    {
        if (File.Exists(StorePath))
        {
            try
            {
                var json     = File.ReadAllText(StorePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                if (settings is not null)
                {
                    // 解密密碼至記憶體明碼欄位
                    settings.MailPassword = DecryptPassword(settings.MailPasswordEncrypted);
                    return settings;
                }
            }
            catch
            {
                // 設定檔損毀時，返回預設值
            }
        }
        return new AppSettings();
    }

    // ---------------------------------------------------------------
    // 儲存
    // ---------------------------------------------------------------
    public void Save()
    {
        // 在序列化前，將明碼加密至 EncryptedPassword
        MailPasswordEncrypted = EncryptPassword(MailPassword);

        Directory.CreateDirectory(Path.GetDirectoryName(StorePath)!);
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(StorePath, json);
    }

    // ---------------------------------------------------------------
    // DPAPI 加/解密 helper（Windows Only，CurrentUser scope）
    // ---------------------------------------------------------------
    private static string EncryptPassword(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var plainBytes     = Encoding.UTF8.GetBytes(plainText);
        var encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(encryptedBytes);
    }

    private static string DecryptPassword(string encryptedBase64)
    {
        if (string.IsNullOrEmpty(encryptedBase64))
            return string.Empty;

        try
        {
            var encryptedBytes = Convert.FromBase64String(encryptedBase64);
            var plainBytes     = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            return string.Empty;
        }
    }
}
