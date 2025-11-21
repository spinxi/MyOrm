namespace MyOrmLibrary.Attributes;

public class TableAttribute : Attribute
{
    public string Name { get; }
    public TableAttribute(string tableName)
    {
        Name = tableName;
    }
}