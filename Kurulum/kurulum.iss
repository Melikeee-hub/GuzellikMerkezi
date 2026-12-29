; Işıltı Güzellik Merkezi kurulum dosyası (Inno Setup).
; Önce Visual Studio'da proje derlenmiş olmalı (F5), sonra bu dosya Inno Setup'ta açılıp Compile denir.
; Sonuç bu klasörde oluşur: IsiltiKurulum.exe

#define Derleme "..\GuzellikMerkezi\bin\Debug\net10.0-windows"

[Setup]
AppId={{7C1B5E0A-52D3-4B0E-9A53-6F1D2E8C4A71}
AppName=Işıltı Güzellik Merkezi
AppVersion=1.0
AppPublisher=Işıltı Güzellik Merkezi
; Yönetici izni istemez. Uygulama veritabanını kendi klasörüne yazdığı için Program Files kullanılmaz.
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\IsiltiGuzellikMerkezi
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableWelcomePage=no
OutputDir=.
OutputBaseFilename=IsiltiKurulum
SetupIconFile=isilti.ico
UninstallDisplayIcon={app}\isilti.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol koy"

[Files]
; Geliştirme sırasında girilen kayıtlar (.db) pakete konmaz, uygulama ilk açılışta örnek kayıtlarla yenisini oluşturur.
Source: "{#Derleme}\*"; DestDir: "{app}"; Excludes: "*.db,*.db-shm,*.db-wal,*.pdb,*.dev.json"; Flags: recursesubdirs createallsubdirs ignoreversion
Source: "isilti.ico"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Işıltı Güzellik Merkezi"; Filename: "{app}\GuzellikMerkezi.exe"; IconFilename: "{app}\isilti.ico"
Name: "{autodesktop}\Işıltı Güzellik Merkezi"; Filename: "{app}\GuzellikMerkezi.exe"; IconFilename: "{app}\isilti.ico"; Tasks: masaustu

[Run]
Filename: "{app}\GuzellikMerkezi.exe"; Description: "Uygulamayı başlat"; Flags: nowait postinstall skipifsilent

[Code]
// Uygulama .NET 10 Masaüstü Çalışma Zamanı ister; yoksa kullanıcı baştan uyarılır.
function InitializeSetup(): Boolean;
var
  Bulunan: TFindRec;
begin
  Result := True;
  if IsWin64 then
  begin
    if FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), Bulunan) then
      FindClose(Bulunan)
    else
      MsgBox('Bu bilgisayarda .NET 10 Masaüstü Çalışma Zamanı bulunamadı.' + #13#10 +
        'Kurulum devam edecek, ama uygulamayı açmadan önce dotnet.microsoft.com adresinden .NET 10 Desktop Runtime kurun.',
        mbInformation, MB_OK);
  end;
end;
