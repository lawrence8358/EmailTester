# 📧 SMTP 郵件發送測試工具

**版本：v1.0.0**

一個輕量的 Windows 桌面小工具，用於快速測試 SMTP 伺服器設定是否正確。

![demo](demo.png)

## 功能特色

- 填入 SMTP 設定後一鍵發送測試郵件
- 支援 Port 25 / 465 / 587，自動選擇 SSL/TLS 加密方式
- 密碼以 Windows DPAPI 加密儲存，磁碟上不留明碼
- 設定自動記憶，下次開啟免重填
- 錯誤訊息可一鍵複製，方便排查問題

## 系統需求

- Windows 10 / 11
- [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)

## 從原始碼建置

```bash
cd EmailTester
dotnet build
```

## 授權

MIT
