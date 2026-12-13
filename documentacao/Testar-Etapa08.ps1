$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7080/api'
. (Join-Path $PSScriptRoot 'Autenticacao-Testes.ps1')
$solicitante = (Novo-AcessoTeste 'Solicitante').Cabecalho
$outro = (Novo-AcessoTeste 'Solicitante').Cabecalho
$fornecedor = (Novo-AcessoTeste 'Fornecedor').Cabecalho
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

function Comparar-Perfil([string]$perfil, [hashtable]$cabecalho) {
    Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $cabecalho -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; perfil=$perfil} | ConvertTo-Json)
}

$a = Invoke-RestMethod "$base/fornecedores" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{nome="Loja A $sufixo"} | ConvertTo-Json)
$b = Invoke-RestMethod "$base/fornecedores" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{nome="Loja B $sufixo"} | ConvertTo-Json)
$cotacao = Invoke-RestMethod "$base/cotacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{descricao="Comparacao notebook $sufixo"} | ConvertTo-Json)
foreach ($loja in @($a, $b)) {
    $null = Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$loja.id} | ConvertTo-Json)
}
$orcamentoA = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$a.id; preco=3500; prazoEntregaDias=10; garantiaMeses=6} | ConvertTo-Json)
$orcamentoB = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$b.id; preco=3800; prazoEntregaDias=3; garantiaMeses=12} | ConvertTo-Json)

$equilibrado = Comparar-Perfil 'equilibrado' $solicitante
Confirmar-Resultado ($equilibrado.classificacao.Count -eq 2 -and $equilibrado.classificacao[0].orcamento.id -eq $orcamentoB.id -and [decimal]$equilibrado.classificacao[0].pontuacao -eq 96.05 -and [decimal]$equilibrado.classificacao[1].pontuacao -eq 69) 'Perfil equilibrado: pontuacoes corretas'
$economia = Comparar-Perfil 'economia' $solicitante
Confirmar-Resultado ($economia.classificacao[0].orcamento.id -eq $orcamentoA.id) 'Perfil economia: menor preco vence'
$rapidez = Comparar-Perfil 'rapidez' $solicitante
Confirmar-Resultado ($rapidez.classificacao[0].orcamento.id -eq $orcamentoB.id) 'Perfil rapidez: menor prazo vence'
$garantia = Comparar-Perfil 'garantia' $solicitante
Confirmar-Resultado ($garantia.classificacao[0].orcamento.id -eq $orcamentoB.id) 'Perfil garantia: maior garantia vence'
$personalizado = @{cotacaoId=$cotacao.id; perfil='personalizado'; criterios=@(@{criterio='preco'; peso=5},@{criterio='prazo'; peso=3},@{criterio='garantia'; peso=2})}
$resposta = Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body ($personalizado | ConvertTo-Json -Depth 5)
Confirmar-Resultado ([decimal]$resposta.classificacao[0].pontuacao -eq 96.05) 'Perfil personalizado: pesos relativos normalizados'

Write-Host "`nClassificacao equilibrada:"
$equilibrado.classificacao | Format-Table posicao, @{Label='preco';Expression={$_.orcamento.preco}}, @{Label='prazo';Expression={$_.orcamento.prazoEntregaDias}}, @{Label='garantia';Expression={$_.orcamento.garantiaMeses}}, pontuacao -AutoSize
Write-Host 'Classificacao economia:'
$economia.classificacao | Format-Table posicao, @{Label='preco';Expression={$_.orcamento.preco}}, pontuacao -AutoSize

Write-Host 'Validacoes negativas:'
Confirmar-Status { Comparar-Perfil 'equilibrado' $outro } 404
Confirmar-Status { Comparar-Perfil 'equilibrado' $fornecedor } 403
Confirmar-Status { Comparar-Perfil 'inexistente' $solicitante } 400
$personalizado.criterios = @(@{criterio='preco';peso=0})
Confirmar-Status { Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body ($personalizado | ConvertTo-Json -Depth 5) } 400
$personalizado.criterios = @(@{criterio='inexistente';peso=100})
Confirmar-Status { Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body ($personalizado | ConvertTo-Json -Depth 5) } 400
$vazia = Invoke-RestMethod "$base/cotacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{descricao="Cotacao vazia $sufixo"} | ConvertTo-Json)
Confirmar-Status { Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$vazia.id;perfil='equilibrado'} | ConvertTo-Json) } 409
Write-Host "`nETAPA 08: todos os cenarios HTTP foram aprovados." -ForegroundColor Green
Write-Host "Cotacao de teste: $($cotacao.id)"
