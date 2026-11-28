namespace mapper_lab.Models;

public class Benefit
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

}

public record BenefitDto(int Id, string NameAndDescription, string ShortDescription);