namespace Mottu.Api.Contracts;

public record RentalCreateRequest(
    Guid CourierId,
    Guid MotorcycleId,
    int Plan 
);