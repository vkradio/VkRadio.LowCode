namespace VkRadio.LowCode.AppGen.ArtefactGenerators.Sql.Core;

/// <summary>
/// Primary Key, consisting of one field
/// </summary>
public abstract class PKSingle : PrimaryKey, ITableField
{
    /// <summary>
    /// Table field name
    /// </summary>
    public string Name { get; protected set; }

    /// <summary>
    /// Are NULL values allowed (obviously never allowed for PKs)
    /// </summary>
    public bool Nullable => false;

    /// <summary>
    /// SQL type (string literal)
    /// </summary>
    public abstract string SqlType { get; }

    /// <summary>
    /// Quotation symbol (used to wrap string values in SQL code)
    /// </summary>
    public abstract string ObjectNameOpeningQuoteSymbol { get; }

    public abstract string ObjectNameClosingQuoteSymbol { get; }

    public PropertyCorrespondence? EntityPropertyCorrespondence => null;

    public bool Unique => true;

    public PKSingle(Table table)
        : base(table)
    {
        Name = "id";
    }

    public virtual string[] GenerateText()
    {
        return [string.Format("{0}{1}{2} {3} not null primary key", ObjectNameOpeningQuoteSymbol, Name, ObjectNameClosingQuoteSymbol, SqlType)];
    }
}
