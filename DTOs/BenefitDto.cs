using mapper_lab.Models;

namespace mapper_lab.DTOs;

public static class BenefitMappingExtensions
{
    public static BenefitDto ToDto(this Benefit benefit)
    {
        return new BenefitDto(
            Id: benefit.Id,
            NameAndDescription: $"{benefit.Name} - {benefit.Description}",
            ShortDescription: benefit.Description.Length > 10 ? benefit.Description.Substring(0, 10) + "..." : benefit.Description
        );
    }

}