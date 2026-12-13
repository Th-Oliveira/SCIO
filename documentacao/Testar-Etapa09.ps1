$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7080/api'
. (Join-Path $PSScriptRoot 'Autenticacao-Testes.ps1')

function Confirmar-Resultado([bool]$condicao, [string]$mensagem) {
    if (-not $condicao) { throw "FALHOU: $mensagem" }
    Write-Host "OK: $mensagem" -ForegroundColor Green
}

function Confirmar-Status([scriptblock]$operacao, [int]$esperado) {
    $status = 0
    try { $null = & $operacao }
    catch {
        if ($null -eq $_.Exception.Response) { throw }
        $status = [int]$_.Exception.Response.StatusCode
    }
    Confirmar-Resultado ($status -eq $esperado) "HTTP $esperado (recebido: $status)"
}

$solicitante = Novo-AcessoTeste 'Solicitante'
$fornecedor = Novo-AcessoTeste 'Fornecedor'
Confirmar-Resultado ($solicitante.Conta.perfis -contains 'Solicitante') 'Registro e login do solicitante'
Confirmar-Resultado ($fornecedor.Conta.perfis -contains 'Fornecedor') 'Registro e login do fornecedor'
$eu = Invoke-RestMethod "$base/autenticacao/eu" -Headers $solicitante.Cabecalho
Confirmar-Resultado ($eu.id -eq $solicitante.Conta.id) 'JWT identifica a conta correta'
$null = Invoke-RestMethod "$base/cotacoes" -Headers $solicitante.Cabecalho
Confirmar-Resultado $true 'Endpoint protegido aceita JWT valido'

Write-Host 'Validacoes negativas:'
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" } 401
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" -Headers @{'X-Usuario-Demo'='solicitante-demo'} } 401
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" -Headers @{Authorization='Bearer invalido'} } 401
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" -Headers $fornecedor.Cabecalho } 403
Confirmar-Status { Invoke-RestMethod "$base/autenticacao/login" -Method Post -ContentType 'application/json' -Body (@{email=$solicitante.Email;senha='incorreta'} | ConvertTo-Json) } 401
Confirmar-Status { Invoke-RestMethod "$base/autenticacao/registro" -Method Post -ContentType 'application/json' -Body (@{email=$solicitante.Email;senha=$solicitante.Senha;perfil='Solicitante'} | ConvertTo-Json) } 409
Confirmar-Status { Invoke-RestMethod "$base/autenticacao/registro" -Method Post -ContentType 'application/json' -Body (@{email='invalido@example.test';senha='Aa!234567';perfil='Administrador'} | ConvertTo-Json) } 400
Confirmar-Status { Invoke-RestMethod "$base/autenticacao/google/concluir" } 401
Write-Host 'ETAPA 09: todos os cenarios locais foram aprovados.' -ForegroundColor Green
