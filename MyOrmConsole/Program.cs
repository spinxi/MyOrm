using MyOrmConsole;
using MyOrmLibrary;

string connectionString = "Data Source=test.db";

var db = new MyDatabase(connectionString);


string createTableSql = @"
    CREATE TABLE IF NOT EXISTS Users (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT,
        Age INTEGER
    );";

db.ExecuteSql(createTableSql);

var user = new User { Name = "Giorgi", Age = 25 };

Console.WriteLine("Inserting user...");
db.Insert(user);

Console.WriteLine("User inserted successfully!");