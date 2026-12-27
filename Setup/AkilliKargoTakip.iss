[Setup]
AppId={{8D6E1B42-4B79-4E83-A1C9-6F5B3C2D9A10}
AppName=Akıllı Kargo ve Teslimat Takip Otomasyonu
AppVersion=1.0.0
AppPublisher=Efe Kaan Durmaz
AppPublisherURL=https://github.com/Efekaandurmaz/AkilliKargoTakip
DefaultDirName={localappdata}\Programs\AkilliKargoTakip
DefaultGroupName=Akıllı Kargo Takip
OutputDir=..\publish\setup
OutputBaseFilename=AkilliKargoTakip_Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
Source: "..\publish\app\*"; Excludes: "appsettings.json,*.db,*.db-shm,*.db-wal"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\AkilliKargoTakip\appsettings.example.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "appsettings.setup.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\Akıllı Kargo Takip Otomasyonu"; Filename: "{app}\AkilliKargoTakip.exe"
Name: "{group}\Uygulamayı Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Akıllı Kargo Takip Otomasyonu"; Filename: "{app}\AkilliKargoTakip.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\AkilliKargoTakip.exe"; Description: "Akıllı Kargo Takip Otomasyonunu şimdi başlat"; Flags: nowait postinstall skipifsilent
