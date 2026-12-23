# Teste local — Reaproveita+
.NET 8 SDK, MySQL 8 e Node compatível com Angular (consulte package.json).
1. Execute o SQL original somente em banco descartável (DROP DATABASE apaga dados). Execute 02_complementos.sql uma vez e 03_dados_teste.sql uma vez.
2. No PowerShell, na pasta do csproj:
```powershell
$key = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($key)
dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($key))
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=127.0.0.1;Port=3306;Database=bd_reaproveita;User=root;Password=SUA_SENHA;'
dotnet build
dotnet run --launch-profile http
```
3. Abra http://localhost:5053/api/health/database. No frontend: npm ci; npm start. Abra http://localhost:4200/login.
4. Login gestor@reaproveita.com ou funcionario@reaproveita.com, senha ReaproveitaTeste2026! (somente banco local descartável).
5. Gestor: crie categoria, alimento, produção, venda, sobra, descarte; confira dashboard e persistência. Funcionário: leitura e criação operacional, edição deve retornar 403. Sem token deve retornar 401. Teste organização diferente e ID alheio.
Limites: não compilado neste ambiente; não há .NET/MySQL e npm offline falhou. Convites são registros locais, sem envio/aceite. Funcionário precisa cadastrar conta antes do vínculo; nome/e-mail não são editados pelo gestor. Cadastro de organizações, administração geral, doações, recuperação e confirmação de e-mail ainda não integrados. Sem controle de saldo por lote (frontend não envia idproducao). Sessão em memória, recarregar exige login. Não publicar em produção. Cadastro não exige confirmação de e-mail nesta versão local.
