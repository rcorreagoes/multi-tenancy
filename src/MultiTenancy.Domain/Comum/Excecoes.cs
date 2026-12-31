namespace MultiTenancy.Domain.Comum;

/// <summary>Uma regra de negócio foi violada.</summary>
public class DomainException(string mensagem) : Exception(mensagem);

public class NaoEncontradoException(string mensagem) : DomainException(mensagem);

public class ConflitoException(string mensagem) : DomainException(mensagem);
