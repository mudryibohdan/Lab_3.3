namespace Lab_3_3_BLL.Models;

public sealed class MechanicModel
{
    public string FullName { get; set; } = string.Empty;
    public string Workshop { get; set; } = string.Empty;
    public string FavoriteSkill { get; set; } = string.Empty;

    public override string ToString() => $"{FullName} ({Workshop}) — любить {FavoriteSkill}";
}

