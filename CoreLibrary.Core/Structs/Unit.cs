namespace Zeng.CoreLibrary.Core.Structs;

/// <summary>
/// 空类型占位
/// </summary>
public record Unit
{
    public static Unit Default { get; } = new();

    public virtual bool Equals(Unit? other) => other != null;
    public override string ToString() => string.Empty;
    public override int GetHashCode() => 0;
};