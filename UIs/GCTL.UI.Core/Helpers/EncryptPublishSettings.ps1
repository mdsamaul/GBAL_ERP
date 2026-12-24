param(
    [string]$publishDir = "",
    [string]$publishUrl = "",
    [string]$filePath = ""
)

try {
    $appSettingsPath = ""
    if (![string]::IsNullOrWhiteSpace($filePath) -and (Test-Path $filePath)) {
        $appSettingsPath = (Resolve-Path $filePath).Path
    } else {
        $publishDir = if ($publishDir) { $publishDir.Trim('"', ' ').TrimEnd('\') } else { "" }
        $publishUrl = if ($publishUrl) { $publishUrl.Trim('"', ' ').TrimEnd('\') } else { "" }

        $targetDir = ""
        if (![string]::IsNullOrWhiteSpace($publishDir) -and (Test-Path $publishDir)) {
            $targetDir = $publishDir
        } elseif (![string]::IsNullOrWhiteSpace($publishUrl) -and (Test-Path $publishUrl)) {
            $targetDir = $publishUrl
        }

        if ([string]::IsNullOrWhiteSpace($targetDir)) {
            Write-Host "[Publish Encryption] No publish directory specified or found."
            exit 0
        }

        $appSettingsPath = Join-Path $targetDir "appsettings.json"
        if (!(Test-Path $appSettingsPath)) {
            Write-Host "[Publish Encryption] appsettings.json not found in $targetDir"
            exit 0
        }
    }

    $content = [System.IO.File]::ReadAllText($appSettingsPath, [System.Text.Encoding]::UTF8)

    $envKey = $env:GCTL_ENC_KEY
    $secretKey = if (![string]::IsNullOrWhiteSpace($envKey) -and $envKey.Length -eq 32) { $envKey } else { "GCTL#Enterprise#SecretKey#2026!!" }
    $key = [System.Text.Encoding]::UTF8.GetBytes($secretKey)
    $iv = [byte[]]@(15, 28, 73, 44, 95, 61, 82, 13, 94, 55, 66, 77, 88, 19, 30, 41)

    function Protect-PlainText([string]$plain) {
        $aes = [System.Security.Cryptography.Aes]::Create()
        $aes.Key = $key
        $aes.IV = $iv

        $ms = New-Object System.IO.MemoryStream
        $cs = New-Object System.Security.Cryptography.CryptoStream($ms, $aes.CreateEncryptor(), [System.Security.Cryptography.CryptoStreamMode]::Write)
        $sw = New-Object System.IO.StreamWriter($cs, [System.Text.Encoding]::UTF8)
        $sw.Write($plain)
        $sw.Close()

        $cipher = [Convert]::ToBase64String($ms.ToArray())
        return "ENC($cipher)"
    }

    $updated = $false

    # 1. Encrypt SQL Connection String Password=...
    $sqlRegex = [regex]'Password=([^;"]+)'
    foreach ($m in $sqlRegex.Matches($content)) {
        $plain = $m.Groups[1].Value.Trim()
        if ([string]::IsNullOrEmpty($plain) -or $plain.StartsWith("ENC(", [System.StringComparison]::OrdinalIgnoreCase)) {
            continue
        }
        $encPassword = Protect-PlainText $plain
        $content = $content.Replace($m.Value, "Password=$encPassword")
        $updated = $true
    }

    # 2. Encrypt Email SMTP "password": "..."
    $emailRegex = [regex]'("password"\s*:\s*")([^"]+)(")'
    foreach ($m in $emailRegex.Matches($content)) {
        $plain = $m.Groups[2].Value.Trim()
        if ([string]::IsNullOrEmpty($plain) -or $plain.StartsWith("ENC(", [System.StringComparison]::OrdinalIgnoreCase)) {
            continue
        }
        $encEmailPass = Protect-PlainText $plain
        $content = $content.Replace($m.Value, "$($m.Groups[1].Value)$encEmailPass$($m.Groups[3].Value)")
        $updated = $true
    }

    if ($updated) {
        [System.IO.File]::WriteAllText($appSettingsPath, $content, [System.Text.Encoding]::UTF8)
        Write-Host "[Publish Encryption] SUCCESS: Database & Email passwords in published appsettings.json were encrypted."
    } else {
        Write-Host "[Publish Encryption] Passwords were already encrypted or nothing to update."
    }
}
catch {
    Write-Warning "[Publish Encryption] Error: $($_.Exception.Message)"
}
