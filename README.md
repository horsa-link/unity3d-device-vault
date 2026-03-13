# Unity3D Device Vault
Unity package to encrypt plain or Base64 strings via platform specific vault systems

## Dependencies

<table>
    <tbody>
        <tr>
            <th>Platform</th>
            <th>Implementation</th>
            <th>Dependencies</th>
        </tr>
        <tr>
            <td><code>Windows</code></td>
            <td>
                <a href="https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.protecteddata?view=windowsdesktop-9.0">
                    ProtectedData
                </a>
            </td>
            <td>
                <ul style="list-style-type: none; padding: 0; margin: 0;">
                    <li>
                        <a href="https://github.com/GlitchEnzo/NuGetForUnity">
                            <img src="https://img.shields.io/badge/-NuGetForUniy-grey?labelColor=black&logo=github" alt="NuGetForUnity">
                        </a>
                    </li>
                    <li>
                        <a href="https://www.nuget.org/packages/System.Security.Cryptography.ProtectedData/10.0.3">
                            <img src="https://img.shields.io/badge/-
        System.Security.Cryptography.ProtectedData-grey?labelColor=darkviolet&logo=nuget" alt="NuGet (
        System.Security.Cryptography.ProtectedData)">
                        </a>
                    </li>
                </ul>
            </td>
        </tr>
        <tr>
            <td><code>Android</code></td>
            <td>
                <a href="https://developer.android.com/privacy-and-security/keystore">
                    AndroidKeystore
                </a>
            </td>
            <td></td>
        </tr>
    </tbody>
</table>

## Usage

```csharp
// encrypting from plain string
string plainString = "Plain string to encrypt";
string encryptedPlainString = DeviceVault.Encrypting.Current.EncryptFromPlainString(content);

...

// decrypting into plain string
string encryptedPlainString = "...";
string plainString = DeviceVault.Encrypting.Current.DecryptIntoPlainString(encryptedPlainString);
```

## How to modify the Android Library plugin
Follow this process to modify the Android Library plugin:

> 1. Open the **Build Profiles** (menu: **File > Build Profiles**) window.
> 2. From the list of platforms in the **Platforms** panel, select **Android**.
> 3. Under **Platform Settings**, enable **Export Project** and **Symlink Sources**.
> 4. Select **Export**.
> 5. Select the destination folder and click **Select Folder** to start the export process.
> 6. After Unity exports the Gradle project, import the Gradle project into Android Studio.
> 
> You can develop your Android Library plug-in from Android Studio. As the Unity project directly references the plug-in, any modifications to the Android Library plug-in automatically reflect in the Unity project.

For more information see "**Develop Android Library plug-ins**" paragraph in [Create an Android Library plug-in](https://docs.unity3d.com/6000.3/Documentation/Manual/android-library-plugin-create.html)