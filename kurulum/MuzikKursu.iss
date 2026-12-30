; Inno Setup betiği. Önce programı yayınlayın:
;   dotnet publish src\MuzikKursu.WinForms -c Release -r win-x64 --self-contained -o yayin
; Sonra bu dosyayı Inno Setup ile derleyin. Çıktı: kurulum\cikti\MuzikKursu-Kurulum.exe

[Setup]
AppId={{7B0C1F6E-52B4-4B0E-9C41-2F1D7A9E2190}
AppName=Müzik Kursu Otomasyonu
AppVersion=1.0.0
AppPublisher=İbrahim Yıldırım
DefaultDirName={autopf}\MuzikKursu
DefaultGroupName=Müzik Kursu Otomasyonu
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=cikti
OutputBaseFilename=MuzikKursu-Kurulum
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol ekle"

[Files]
Source: "..\yayin\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\Müzik Kursu Otomasyonu"; Filename: "{app}\MuzikKursu.exe"
Name: "{autodesktop}\Müzik Kursu Otomasyonu"; Filename: "{app}\MuzikKursu.exe"; Tasks: masaustu

[Run]
Filename: "{app}\MuzikKursu.exe"; Description: "Programı başlat"; Flags: nowait postinstall skipifsilent
