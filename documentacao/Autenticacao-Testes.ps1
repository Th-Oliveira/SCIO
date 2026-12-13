function Novo-AcessoTeste([string]$perfil) {
    $email = "teste-$([Guid]::NewGuid().ToString('N'))@example.test"
    $senha = "Aa!9-$([Guid]::NewGuid().ToString('N'))"
    $dados = @{email=$email; senha=$senha; perfil=$perfil}
    $conta = Invoke-RestMethod "$base/autenticacao/registro" -Method Post -ContentType 'application/json' -Body ($dados | ConvertTo-Json)
    $login = Invoke-RestMethod "$base/autenticacao/login" -Method Post -ContentType 'application/json' -Body (@{email=$email;senha=$senha} | ConvertTo-Json)
    if (-not $login.token -or $login.usuario.id -ne $conta.id) { throw 'Falha na autenticacao de teste.' }
    return @{Email=$email; Senha=$senha; Conta=$conta; Cabecalho=@{Authorization="Bearer $($login.token)"}}
}
