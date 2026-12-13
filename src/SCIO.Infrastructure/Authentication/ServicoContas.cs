using Microsoft.AspNetCore.Identity;
using SCIO.Application.Authentication;
using SCIO.Domain.Exceptions;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure.Authentication;

public sealed class ServicoContas(
    UserManager<IdentityUser> usuarios, ContextoBancoDados contexto) : IServicoContas
{
    public async Task<ContaAutenticada> RegistrarAsync(DadosRegistro dados)
    {
        var perfil = PerfisUsuario.Validar(dados.Perfil);
        var usuario = CriarUsuario(dados.Email);
        await using var transacao = await contexto.Database.BeginTransactionAsync();
        Validar(await usuarios.CreateAsync(usuario, dados.Senha));
        Validar(await usuarios.AddToRoleAsync(usuario, perfil));
        await transacao.CommitAsync();
        return await ConverterAsync(usuario);
    }

    public async Task<ContaAutenticada?> AutenticarAsync(DadosLogin dados)
    {
        var usuario = await usuarios.FindByEmailAsync(dados.Email.Trim());
        if (usuario is null || await usuarios.IsLockedOutAsync(usuario))
            return null;

        if (!await usuarios.CheckPasswordAsync(usuario, dados.Senha))
            return await RegistrarFalhaAsync(usuario);

        Validar(await usuarios.ResetAccessFailedCountAsync(usuario));
        return await ConverterAsync(usuario);
    }

    public async Task<ContaAutenticada> AutenticarGoogleAsync(IdentidadeGoogle identidade)
    {
        var existente = await usuarios.FindByLoginAsync("Google", identidade.Identificador);
        if (existente is not null)
            return await ConverterAsync(existente);

        return await RegistrarGoogleAsync(identidade);
    }

    public async Task<ContaAutenticada?> BuscarAsync(string usuarioId)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId);
        return usuario is null ? null : await ConverterAsync(usuario);
    }

    private async Task<ContaAutenticada> RegistrarGoogleAsync(IdentidadeGoogle identidade)
    {
        var existente = await usuarios.FindByEmailAsync(identidade.Email);
        if (existente is not null)
            throw new ConflitoDeNegocioException("Já existe uma conta com este e-mail. Utilize o método de acesso original.");

        var usuario = CriarUsuario(identidade.Email);
        usuario.EmailConfirmed = true;
        await using var transacao = await contexto.Database.BeginTransactionAsync();
        Validar(await usuarios.CreateAsync(usuario));
        Validar(await usuarios.AddLoginAsync(usuario, new UserLoginInfo("Google", identidade.Identificador, "Google")));
        Validar(await usuarios.AddToRoleAsync(usuario, PerfisUsuario.Solicitante));
        await transacao.CommitAsync();
        return await ConverterAsync(usuario);
    }

    private async Task<ContaAutenticada?> RegistrarFalhaAsync(IdentityUser usuario)
    {
        Validar(await usuarios.AccessFailedAsync(usuario));
        return null;
    }

    private async Task<ContaAutenticada> ConverterAsync(IdentityUser usuario)
    {
        return new ContaAutenticada
        {
            Id = usuario.Id,
            Email = usuario.Email!,
            Perfis = (await usuarios.GetRolesAsync(usuario)).ToArray()
        };
    }

    private static IdentityUser CriarUsuario(string email)
    {
        return new IdentityUser { UserName = email.Trim(), Email = email.Trim(), LockoutEnabled = true };
    }

    private static void Validar(IdentityResult resultado)
    {
        if (resultado.Succeeded)
            return;

        if (resultado.Errors.Any(erro => erro.Code is "DuplicateEmail" or "DuplicateUserName"))
            throw new ConflitoDeNegocioException("Já existe uma conta com este e-mail.");

        throw new ArgumentException(string.Join("; ", resultado.Errors.Select(erro => erro.Description)));
    }
}
