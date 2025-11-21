using MyOrmLibrary.Attributes;

namespace MyOrmConsole;

[Table("Users")]
public class User
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}