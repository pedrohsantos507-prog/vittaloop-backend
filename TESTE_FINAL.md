# Teste local
Execute os três SQL em ordem (01 original, 02 complementos, 03 dados de teste). O primeiro apaga a base: faça backup.
PowerShell na pasta do csproj:
$key = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($key)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($key))
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=bd_reaproveita;User=root;Password=SUA_SENHA;"
dotnet restore
dotnet build
dotnet run --launch-profile http
Swagger: http://localhost:5053/swagger
Angular: npm ci; npm start (localhost:4200).
Contas: gestor, funcionario, admin, representante @reaproveita.com; senha ReaproveitaTeste2026! (somente teste).
SMTP opcional: configure Smtp:Host, Smtp:Port, Smtp:User, Smtp:Password, Smtp:From em User Secrets. Sem SMTP, códigos aparecem no terminal apenas em Development. Não publique em Development.
Teste aprovação de organização, confirmação de e-mail, convite, lote, venda acima do saldo, sobra, oferta, aceite, retirada, conclusão, recuperação de senha e acesso cruzado. Não homologado: sem execução .NET/MySQL/Angular neste ambiente.
