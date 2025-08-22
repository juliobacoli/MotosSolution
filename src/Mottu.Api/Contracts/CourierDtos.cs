namespace Mottu.Api.Contracts;

public record CourierCreateRequest(
    string Identifier,
    string Name,
    string Cnpj,
    DateTime BirthDate,
    string CnhNumber,
    string CnhType 
);