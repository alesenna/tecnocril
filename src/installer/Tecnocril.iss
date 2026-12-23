; =============================================================================
; Tecnocril - Industria e Comercio de Tintas | Script de Instalacao (Inno Setup 6)
; Gera: src\installer\output\SetupTecnocril-v1.0.0.exe
;
; Importante:
;   - NAO embute App.config / senhas reais do desenvolvedor.
;   - Solicita Host, Porta, Banco, Usuario e Senha na instalacao inicial.
;   - Preserva o Tecnocril.WinForms.exe.config existente em atualizacoes
;     (a menos que o usuario marque a opcao de alterar a conexao).
;   - Exige .NET Framework 4.8.
; =============================================================================

#define MyAppName "Tecnocril - Indústria e Comércio de Tintas"
#define MyAppShortName "Tecnocril"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Tecnocril Indústria e Comércio de Tintas"
#define MyAppExeName "Tecnocril.WinForms.exe"
#define ReleaseDir "..\Tecnocril.WinForms\bin\Release\net48"

[Setup]
AppId={{7E4C9A1D-3B52-4F88-A610-9D2F5E1C8B47}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Tecnocril ERP
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=output
OutputBaseFilename=SetupTecnocril-v{#MyAppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=Instalador do {#MyAppName}
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "reconfigdb"; Description: "Alterar configuração de conexão MySQL existente"; GroupDescription: "Banco de Dados:"; Flags: unchecked; Check: ConfigJaExiste

[Files]
; Executavel e bibliotecas gerenciadas (sem .pdb e sem .exe.config do desenvolvedor)
Source: "{#ReleaseDir}\Tecnocril.WinForms.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#ReleaseDir}\*.dll"; DestDir: "{app}"; Flags: ignoreversion
; Localizacao em Portugues (ReportViewer / .NET)
Source: "{#ReleaseDir}\pt\*"; DestDir: "{app}\pt"; Flags: ignoreversion recursesubdirs createallsubdirs
; Modelo de configuracao de referencia
Source: "..\Tecnocril.WinForms\App.config.example"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
var
  DbPage: TInputQueryWizardPage;

function DotNet48Instalado(): Boolean;
var
  ReleaseKey: Cardinal;
begin
  Result := RegQueryDWordValue(
    HKLM,
    'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full',
    'Release',
    ReleaseKey
  ) and (ReleaseKey >= 528040);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not DotNet48Instalado() then
  begin
    if MsgBox(
      'O Microsoft .NET Framework 4.8 não foi detectado neste computador.' + #13#10 +
      'O sistema precisa do .NET Framework 4.8 para funcionar.' + #13#10#13#10 +
      'Deseja continuar a instalação mesmo assim?',
      mbConfirmation,
      MB_YESNO
    ) = IDNO then
    begin
      Result := False;
    end;
  end;
end;

function ConfigPath(): string;
begin
  Result := ExpandConstant('{app}\Tecnocril.WinForms.exe.config');
end;

function ConfigJaExiste(): Boolean;
begin
  Result := FileExists(ConfigPath());
end;

function DeveGravarConfig(): Boolean;
begin
  Result := (not ConfigJaExiste()) or WizardIsTaskSelected('reconfigdb');
end;

procedure InitializeWizard();
begin
  DbPage := CreateInputQueryPage(
    wpSelectTasks,
    'Conexão com o Banco de Dados MySQL',
    'Informe os dados de acesso ao servidor MySQL utilizado pelo sistema.',
    'Esses dados serão gravados em Tecnocril.WinForms.exe.config na pasta de instalação. ' +
    'Dica: se o provedor tiver problema com IPv6, informe o IPv4 direto do servidor.'
  );

  DbPage.Add('Host / IP do Servidor:', False);
  DbPage.Add('Porta:', False);
  DbPage.Add('Nome do Banco de Dados:', False);
  DbPage.Add('Usuário:', False);
  DbPage.Add('Senha:', True);

  DbPage.Values[0] := 'localhost';
  DbPage.Values[1] := '3306';
  DbPage.Values[2] := 'tecnocril';
  DbPage.Values[3] := 'root';
  DbPage.Values[4] := '';
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := False;
  if (DbPage <> nil) and (PageID = DbPage.ID) then
  begin
    Result := not DeveGravarConfig();
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  PortaNum: Integer;
begin
  Result := True;
  if (DbPage <> nil) and (CurPageID = DbPage.ID) and DeveGravarConfig() then
  begin
    if Trim(DbPage.Values[0]) = '' then
    begin
      MsgBox('Informe o Host ou IP do servidor MySQL.', mbError, MB_OK);
      Result := False;
      Exit;
    end;
    PortaNum := StrToIntDef(Trim(DbPage.Values[1]), 0);
    if (PortaNum < 1) or (PortaNum > 65535) then
    begin
      MsgBox('Informe uma porta TCP válida (ex.: 3306).', mbError, MB_OK);
      Result := False;
      Exit;
    end;
    if Trim(DbPage.Values[2]) = '' then
    begin
      MsgBox('Informe o nome do banco de dados.', mbError, MB_OK);
      Result := False;
      Exit;
    end;
    if Trim(DbPage.Values[3]) = '' then
    begin
      MsgBox('Informe o usuário do banco de dados.', mbError, MB_OK);
      Result := False;
      Exit;
    end;
  end;
end;

function EscapeXml(const S: string): string;
begin
  Result := S;
  StringChangeEx(Result, '&', '&amp;', True);
  StringChangeEx(Result, '<', '&lt;', True);
  StringChangeEx(Result, '>', '&gt;', True);
  StringChangeEx(Result, '"', '&quot;', True);
  StringChangeEx(Result, '''', '&apos;', True);
end;

function EscapeConnValue(const S: string): string;
var
  Temp: string;
begin
  if (Pos(';', S) > 0) or (Pos('=', S) > 0) or (Pos('"', S) > 0) or (Pos('''', S) > 0) then
  begin
    Temp := S;
    StringChangeEx(Temp, '''', '''''', True);
    Result := '''' + Temp + '''';
  end
  else
  begin
    Result := S;
  end;
end;

procedure GravarAppConfig();
var
  Host, Porta, Banco, Usuario, Senha, ConnStr, Xml: string;
begin
  Host := Trim(DbPage.Values[0]);
  Porta := Trim(DbPage.Values[1]);
  Banco := Trim(DbPage.Values[2]);
  Usuario := Trim(DbPage.Values[3]);
  Senha := DbPage.Values[4];

  ConnStr :=
    'Server=' + EscapeConnValue(Host) + ';' +
    'Port=' + EscapeConnValue(Porta) + ';' +
    'Database=' + EscapeConnValue(Banco) + ';' +
    'Uid=' + EscapeConnValue(Usuario) + ';' +
    'Pwd=' + EscapeConnValue(Senha) + ';' +
    'CharSet=utf8mb4;SslMode=Preferred;ConnectionTimeout=30;';

  Xml :=
    '<?xml version="1.0" encoding="utf-8"?>' + #13#10 +
    '<configuration>' + #13#10 +
    '  <connectionStrings>' + #13#10 +
    '    <add name="TecnocrilMySql" connectionString="' + EscapeXml(ConnStr) + '" providerName="MySqlConnector" />' + #13#10 +
    '  </connectionStrings>' + #13#10 +
    '  <startup>' + #13#10 +
    '    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />' + #13#10 +
    '  </startup>' + #13#10 +
    '  <runtime>' + #13#10 +
    '    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">' + #13#10 +
    '      <dependentAssembly>' + #13#10 +
    '        <assemblyIdentity name="System.Runtime.CompilerServices.Unsafe" publicKeyToken="b03f5f7f11d50a3a" culture="neutral" />' + #13#10 +
    '        <bindingRedirect oldVersion="0.0.0.0-6.0.3.0" newVersion="6.0.3.0" />' + #13#10 +
    '      </dependentAssembly>' + #13#10 +
    '    </assemblyBinding>' + #13#10 +
    '    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">' + #13#10 +
    '      <dependentAssembly>' + #13#10 +
    '        <assemblyIdentity name="System.Threading.Tasks.Extensions" publicKeyToken="cc7b13ffcd2ddd51" culture="neutral" />' + #13#10 +
    '        <bindingRedirect oldVersion="0.0.0.0-4.2.4.0" newVersion="4.2.4.0" />' + #13#10 +
    '      </dependentAssembly>' + #13#10 +
    '    </assemblyBinding>' + #13#10 +
    '  </runtime>' + #13#10 +
    '</configuration>' + #13#10;

  if not SaveStringToFile(ConfigPath(), Xml, False) then
  begin
    MsgBox(
      'Não foi possível gravar o arquivo de configuração:' + #13#10 +
      ConfigPath() + #13#10#13#10 +
      'Você pode copiar App.config.example para Tecnocril.WinForms.exe.config manualmente.',
      mbError,
      MB_OK
    );
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and DeveGravarConfig() then
  begin
    GravarAppConfig();
  end;
end;
