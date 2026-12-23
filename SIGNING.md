# Code signing for releases

Without a valid Authenticode certificate, Windows may show SmartScreen for an unknown publisher. This repository deliberately contains neither certificates nor private keys.

## One-time setup on GitHub

1. Get a real code signing certificate as a PFX file (for example from DigiCert, Sectigo or GlobalSign).
2. Convert the PFX file to Base64 locally:

   ```powershell
   [Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\Path\TILageMonitor.pfx")) |
     Set-Clipboard
   ```

3. Create these secrets under **Repository → Settings → Secrets and variables → Actions**:

   - `WINDOWS_CERTIFICATE_BASE64`: the Base64 content of the PFX
   - `WINDOWS_CERTIFICATE_PASSWORD`: the PFX password

The release workflow then signs the installer, checks the signature with `signtool verify /pa` and only afterwards creates the SHA-256 checksum.

## Without a certificate

The workflow still works and still produces an installer with a checksum, but publishes it unsigned. The update function accepts only the signed checksum of the release file. A real publisher identity and SmartScreen reputation require the certificate described above.

## Update check

Every update is verified with its SHA-256 checksum. If the installer is signed with Authenticode, the app also checks that the certificate is readable and within its validity period. Unsigned installers remain allowed for compatibility; the checksum is then the primary integrity protection.
