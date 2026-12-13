$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7080/api'
. (Join-Path $PSScriptRoot 'Autenticacao-Testes.ps1')
$solicitante = (Novo-AcessoTeste 'Solicitante').Cabecalho
$fornecedor = (Novo-AcessoTeste 'Fornecedor').Cabecalho
$outro = (Novo-AcessoTeste 'Solicitante').Cabecalho
$outroFornecedor = (Novo-AcessoTeste 'Fornecedor').Cabecalho
$tipo = 'application/json'
$sufixo = [Guid]::NewGuid().ToString().Substring(0, 8)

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

$manual = Invoke-RestMethod "$base/fornecedores" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{nome="Loja A $sufixo"} | ConvertTo-Json)
$direto = Invoke-RestMethod "$base/fornecedores/proprio" -Method Post -Headers $fornecedor -ContentType $tipo -Body (@{nome="Loja B $sufixo"} | ConvertTo-Json)
$cotacao = Invoke-RestMethod "$base/cotacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{descricao="Aquisicao de notebook $sufixo"} | ConvertTo-Json)
Confirmar-Resultado ([bool]($manual.id -and $direto.id -and $cotacao.id)) 'Cadastros iniciais'

$catalogo = Invoke-RestMethod "$base/fornecedores" -Headers $solicitante
$catalogo = @($catalogo)
Confirmar-Resultado ([bool]($catalogo.id -contains $manual.id -and $catalogo.id -contains $direto.id)) 'Consulta de fornecedores'
$minhas = Invoke-RestMethod "$base/cotacoes" -Headers $solicitante
$minhas = @($minhas)
Confirmar-Resultado ($minhas.id -contains $cotacao.id) 'Consulta de cotacoes proprias'

$vinculoA = @{cotacaoId=$cotacao.id; fornecedorId=$manual.id} | ConvertTo-Json
$vinculoB = @{cotacaoId=$cotacao.id; fornecedorId=$direto.id} | ConvertTo-Json
$null = Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body $vinculoA
$null = Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body $vinculoB
$recebidas = Invoke-RestMethod "$base/cotacoes/recebidas" -Headers $fornecedor
$recebidas = @($recebidas)
Confirmar-Resultado ($recebidas.id -contains $cotacao.id) 'Fornecedor consulta cotacao vinculada'

$dadosA = @{cotacaoId=$cotacao.id; fornecedorId=$manual.id; preco=3500; prazoEntregaDias=10; garantiaMeses=6}
$dadosB = @{cotacaoId=$cotacao.id; fornecedorId=$direto.id; preco=3800; prazoEntregaDias=3; garantiaMeses=12}
$orcamentoA = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body ($dadosA | ConvertTo-Json)
$orcamentoB = Invoke-RestMethod "$base/orcamentos/envio" -Method Post -Headers $fornecedor -ContentType $tipo -Body ($dadosB | ConvertTo-Json)
Confirmar-Resultado ([bool]($orcamentoA.id -and $orcamentoB.id)) 'Cadastro manual e envio direto'

$todos = Invoke-RestMethod "$base/orcamentos/cotacao/$($cotacao.id)" -Headers $solicitante
$todos = @($todos)
$proprios = Invoke-RestMethod "$base/orcamentos/cotacao/$($cotacao.id)/proprios" -Headers $fornecedor
$proprios = @($proprios)
Confirmar-Resultado ($todos.Count -eq 2) 'Solicitante consulta dois orcamentos'
Confirmar-Resultado ($proprios.Count -eq 1 -and $proprios[0].id -eq $orcamentoB.id) 'Fornecedor consulta somente o proprio orcamento'
Write-Host "`nOrcamentos cadastrados:"
$todos | Format-Table id, preco, prazoEntregaDias, garantiaMeses -AutoSize

Write-Host "`nValidacoes negativas:"
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" } 401
Confirmar-Status { Invoke-RestMethod "$base/cotacoes" -Headers $fornecedor } 403
Confirmar-Status { Invoke-RestMethod "$base/orcamentos/cotacao/$($cotacao.id)" -Headers $outro } 404
Confirmar-Status { Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body $vinculoA } 409
Confirmar-Status { Invoke-RestMethod "$base/orcamentos/envio" -Method Post -Headers $outroFornecedor -ContentType $tipo -Body ($dadosB | ConvertTo-Json) } 404
$dadosA.preco = -1
Confirmar-Status { Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body ($dadosA | ConvertTo-Json) } 400
$dadosA.preco = 3500
$dadosA.fornecedorId = [Guid]::NewGuid().ToString()
Confirmar-Status { Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body ($dadosA | ConvertTo-Json) } 404
$apos = Invoke-RestMethod "$base/orcamentos/cotacao/$($cotacao.id)" -Headers $solicitante
$apos = @($apos)
Confirmar-Resultado ($apos.Count -eq 2) 'Nenhum cadastro invalido foi persistido'
Write-Host "`nETAPA 07: todos os cenarios HTTP foram aprovados." -ForegroundColor Green
Write-Host "Cotacao de teste: $($cotacao.id)"
