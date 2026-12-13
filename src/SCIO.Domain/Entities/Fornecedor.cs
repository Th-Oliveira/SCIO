namespace SCIO.Domain.Entities;

public class Fornecedor
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string? UsuarioId { get; private set; }

    private Fornecedor()
    {
    }

    public Fornecedor(string nome, string? usuarioId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        UsuarioId = usuarioId;
    }
}