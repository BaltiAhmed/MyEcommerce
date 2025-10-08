using Core.Enums;

namespace Core.DTOs
{
    public record ProductDto(
        string Code,
        string Name,
        string Description,
        string Image,
        string Category,
        decimal Price,
        int Quantity,
        string InternalReference,
        int ShellId,
        InventoryStatus InventoryStatus,
        double Rating
    );
}
