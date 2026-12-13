param([switch]$AcompanharNoNavegador)
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:7080/api'
. (Join-Path $PSScriptRoot 'Autenticacao-Testes.ps1')
$solicitante = (Novo-AcessoTeste 'Solicitante').Cabecalho
$outro = (Novo-AcessoTeste 'Solicitante').Cabecalho
$fornecedor = (Novo-AcessoTeste 'Fornecedor').Cabecalho
$tipo = 'application/json'
$sufixo = [Guid]::NewGuid().ToString('N').Substring(0,8)

function Confirmar-Resultado([bool]$condicao, [string]$mensagem) {
    if (-not $condicao) { throw "FALHOU: $mensagem" }
    Write-Host "OK: $mensagem" -ForegroundColor Green
}

function Buscar-Mensagens([string]$topico) {
    $resposta = Invoke-WebRequest `
        -UseBasicParsing `
        -TimeoutSec 15 `
        -Headers @{ "Cache-Control" = "no-cache" } `
        -Uri "https://ntfy.sh/$topico/json?poll=1&since=all"

    $conteudo = [System.Text.Encoding]::UTF8.GetString(
        $resposta.RawContentStream.ToArray()
    )

    $conteudo -split "`n" |
        Where-Object { $_.Trim() } |
        ForEach-Object { $_ | ConvertFrom-Json } |
        Where-Object { $_.event -eq 'message' }
}

$canal = Invoke-RestMethod "$base/notificacoes/canal" -Method Post -Headers $solicitante
$canalOutro = Invoke-RestMethod "$base/notificacoes/canal" -Method Post -Headers $outro
Confirmar-Resultado ([bool]($canal.topico -and $canalOutro.topico -and $canal.topico -ne $canalOutro.topico)) 'Canais de teste individuais'
try {
    if ($AcompanharNoNavegador) {
        Write-Host 'Abra o canal ficticio no navegador e inscreva-se antes de continuar:'
        Write-Host "https://ntfy.sh/$($canal.topico)"
        $null = Read-Host 'Pressione Enter quando estiver pronto'
    }
    $loja = Invoke-RestMethod "$base/fornecedores/proprio" -Method Post -Headers $fornecedor -ContentType $tipo -Body (@{nome="Loja ficticia $sufixo"} | ConvertTo-Json)
    $cotacao = Invoke-RestMethod "$base/cotacoes" -Method Post -Headers $solicitante -ContentType $tipo -Body (@{descricao='Cotacao ficticia para notificacao'} | ConvertTo-Json)
    $vinculo = @{cotacaoId=$cotacao.id; fornecedorId=$loja.id}
    $null = Invoke-RestMethod "$base/cotacoes/vinculos" -Method Post -Headers $solicitante -ContentType $tipo -Body ($vinculo | ConvertTo-Json)
    $dados = @{cotacaoId=$cotacao.id; fornecedorId=$loja.id; preco=3500; prazoEntregaDias=3; garantiaMeses=12}
    $null = Invoke-RestMethod "$base/orcamentos/manual" -Method Post -Headers $solicitante -ContentType $tipo -Body ($dados | ConvertTo-Json)
    Confirmar-Resultado (@(Buscar-Mensagens $canal.topico).Count -eq 0) 'Cadastro manual nao dispara Push'
    $dados.preco = -1
    $status = 0
    try { $null = Invoke-RestMethod "$base/orcamentos/envio" -Method Post -Headers $fornecedor -ContentType $tipo -Body ($dados | ConvertTo-Json) }
    catch { if ($null -eq $_.Exception.Response) { throw }; $status = [int]$_.Exception.Response.StatusCode }
    Confirmar-Resultado ($status -eq 400) 'Orcamento invalido rejeitado'
    Confirmar-Resultado (@(Buscar-Mensagens $canal.topico).Count -eq 0) 'Orcamento invalido nao dispara Push'
    $dados.preco = 3800
    $orcamento = Invoke-RestMethod "$base/orcamentos/envio" -Method Post -Headers $fornecedor -ContentType $tipo -Body ($dados | ConvertTo-Json)
    Confirmar-Resultado ([bool]$orcamento.id) 'Orcamento enviado pelo fornecedor'
    $mensagens = @()

    for ($tentativa = 1; $tentativa -le 5; $tentativa++) {
        $mensagens = @(Buscar-Mensagens $canal.topico)

        if ($mensagens.Count -gt 0) {
            break
        }

        Start-Sleep -Seconds 2
    }

    Write-Host "Notificacoes encontradas: $($mensagens.Count)"
    Confirmar-Resultado ($mensagens.Count -eq 1) 'Uma notificacao recebida pela API externa ntfy'
    Confirmar-Resultado ($mensagens[0].message -eq 'Novo orcamento recebido. Consulte o SCIO.') 'Mensagem generica sem dados pessoais'
    Confirmar-Resultado (@(Buscar-Mensagens $canalOutro.topico).Count -eq 0) 'Outro solicitante nao recebeu notificacao'
    $respostaOrcamentos = Invoke-RestMethod `
        -Uri "$base/orcamentos/cotacao/$($cotacao.id)" `
        -Method Get `
        -Headers $solicitante

    $orcamentos = @($respostaOrcamentos | Where-Object { $null -ne $_ })

    Write-Host "Orcamentos encontrados: $($orcamentos.Count)"

    $orcamentos | Format-Table id, preco, prazoEntregaDias, garantiaMeses -AutoSize

    $identificadores = @($orcamentos | ForEach-Object { $_.id })

    Confirmar-Resultado `
        ($orcamentos.Count -eq 2 -and $identificadores -contains $orcamento.id) `
        'Orcamento persistido corretamente'
    Write-Host "`nETAPA 10: todos os cenarios HTTP foram aprovados." -ForegroundColor Green
}
finally {
    $null = Invoke-RestMethod "$base/notificacoes/canal" -Method Delete -Headers $solicitante
    $null = Invoke-RestMethod "$base/notificacoes/canal" -Method Delete -Headers $outro
}
