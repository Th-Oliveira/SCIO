param([switch]$SemIa)
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7080/api'
. (Join-Path $PSScriptRoot 'Autenticacao-Testes.ps1')
$solicitante = (Novo-AcessoTeste 'Solicitante').Cabecalho
$outro = (Novo-AcessoTeste 'Solicitante').Cabecalho
$fornecedor = (Novo-AcessoTeste 'Fornecedor').Cabecalho
$tipo = 'application/json'
$sufixo = [Guid]::NewGuid().ToString('N').Substring(0,8)
function Confirmar-Resultado([bool]$condicao,[string]$mensagem) {
    if (-not $condicao) { throw "FALHOU: $mensagem" }
    Write-Host "OK: $mensagem" -ForegroundColor Green
}
function Confirmar-Status([scriptblock]$operacao,[int]$esperado) {
    $status = 0
    try { $null = & $operacao }
    catch { if ($null -eq $_.Exception.Response) { throw }; $status = [int]$_.Exception.Response.StatusCode }
    Confirmar-Resultado ($status -eq $esperado) "HTTP $esperado (recebido: $status)"
}
$a = Invoke-RestMethod "$base/fornecedores" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{nome="Loja A $sufixo"} | ConvertTo-Json)
$b = Invoke-RestMethod "$base/fornecedores" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{nome="Loja B $sufixo"} | ConvertTo-Json)
$cotacao = Invoke-RestMethod "$base/cotacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{descricao='Notebook ficticio para recomendacao'} | ConvertTo-Json)
foreach ($loja in @($a,$b)) {
    $null = Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$loja.id} | ConvertTo-Json)
}
$oa = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$a.id; preco=3500; prazoEntregaDias=10; garantiaMeses=6} | ConvertTo-Json)
$ob = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{cotacaoId=$cotacao.id; fornecedorId=$b.id; preco=3800; prazoEntregaDias=3; garantiaMeses=12} | ConvertTo-Json)
foreach ($perfil in @('equilibrado','economia')) {
    $corpo = @{cotacaoId=$cotacao.id; perfil=$perfil} | ConvertTo-Json
    $comparacao = Invoke-RestMethod "$base/comparacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body $corpo
    $resposta = Invoke-RestMethod "$base/recomendacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body $corpo -TimeoutSec 180
    $original = $comparacao.classificacao | ConvertTo-Json -Depth 10 -Compress
    $comIa = $resposta.comparacao.classificacao | ConvertTo-Json -Depth 10 -Compress
    Confirmar-Resultado ($original -ceq $comIa) "Classificacao original preservada: $perfil"
    $vencedor = if ($perfil -eq 'economia') { $oa.id } else { $ob.id }
    Confirmar-Resultado ($resposta.comparacao.classificacao[0].orcamento.id -eq $vencedor) "Vencedor correto: $perfil"
    Confirmar-Resultado ([bool]($resposta.analise.disponivel -eq (-not $SemIa) -and $resposta.analise.texto.Trim().Length -gt 0)) "Situacao da analise esperada: $perfil"
    if (-not $SemIa) {
        $texto = $resposta.analise.texto
        $resumo = if ($perfil -eq 'economia') { 'A opção 1 lidera com 100,00 pontos; a opção 2 tem 92,11 pontos.' } else { 'A opção 1 lidera com 96,05 pontos; a opção 2 tem 69,00 pontos.' }
        Confirmar-Resultado ($texto.Contains($resumo) -and $texto -notmatch 'Empate') "Pontuacoes e ausencia de empate confirmadas no texto: $perfil"
        $preco = if ($perfil -eq 'economia') { 'Preço: opção 1 R$ 3.500,00 e opção 2 R$ 3.800,00' } else { 'Preço: opção 1 R$ 3.800,00 e opção 2 R$ 3.500,00' }
        $prazo = if ($perfil -eq 'economia') { 'Prazo: opção 1 10 dias e opção 2 3 dias' } else { 'Prazo: opção 1 3 dias e opção 2 10 dias' }
        $garantia = if ($perfil -eq 'economia') { 'Garantia: opção 1 6 meses e opção 2 12 meses' } else { 'Garantia: opção 1 12 meses e opção 2 6 meses' }
        $focoValido = if ($perfil -eq 'economia') { $texto.Contains('Critério destacado pela IA: Preço:') } else { $texto -match 'Critério destacado pela IA: (Preço|Prazo|Garantia):' }
        Confirmar-Resultado ($texto.Contains($preco) -and $texto.Contains($prazo) -and $texto.Contains($garantia) -and $focoValido) "Dados reais e foco permitido confirmados no texto: $perfil"
    }
    Write-Host "`nPerfil: $perfil"
    $resposta.comparacao.classificacao | Format-Table posicao, @{Label='preco';Expression={$_.orcamento.preco}}, @{Label='prazo';Expression={$_.orcamento.prazoEntregaDias}}, @{Label='garantia';Expression={$_.orcamento.garantiaMeses}}, pontuacao -AutoSize
    Write-Host "Analise: $($resposta.analise.texto)`n"
}
Confirmar-Status { Invoke-RestMethod "$base/recomendacoes" -Method Post -Headers $outro -ContentType $tipo -Body $corpo } 404
Confirmar-Status { Invoke-RestMethod "$base/recomendacoes" -Method Post -Headers $fornecedor -ContentType $tipo -Body $corpo } 403
Confirmar-Status { Invoke-RestMethod "$base/recomendacoes" -Method Post -ContentType $tipo -Body $corpo } 401
Write-Host "`nETAPA 11: todos os cenarios HTTP foram aprovados (SemIa=$SemIa)." -ForegroundColor Green
