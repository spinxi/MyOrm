using System.Reflection;
using MyOrmLibrary.Attributes;

namespace MyOrmLibrary;

public static class SqlBuilder
{
    private static string GetTableName(Type type)
    {
        var tableAttribute = type.GetCustomAttribute<TableAttribute>();
        return tableAttribute != null ? tableAttribute.Name : type.Name;
    }

    private static string GetSqlValue(PropertyInfo p, object item)
    {
        var value = p.GetValue(item);

        return p.PropertyType == typeof(string) ? $"'{value}'" : $"{value}"; 
    }
    
    
    public static string GetInsertSql<T>(T item)
    {
        
        var type = typeof(T);
        var properties = type.GetProperties().Where(p=>p.GetCustomAttribute<KeyAttribute>() == null);
        
        // var nameOfTable = type.Name;
        
        var tableAttribute = type.GetCustomAttribute<TableAttribute>();

        string nameOfTable = GetTableName(type);

        string getDBColumns = string.Join(", ", properties.Select(p => p.Name));
        string getDBValues = string.Join(", ", properties.Select(p => GetSqlValue(p, item)));

        string fullSqlQuery = $"INSERT INTO {nameOfTable} ({getDBColumns}) VALUES ({getDBValues})";

        return fullSqlQuery;
    }

    public static string getUpdateSql<T>(T item)
    {
        var type = typeof(T);

        var tableAttribute = type.GetCustomAttribute<TableAttribute>();

        string nameOfTable = GetTableName(type);

        var keyProperty = type.GetProperties()
            .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);

        if (keyProperty == null)
            throw new Exception("Update requires a [Key] property");
        

        var nonKeyProperties = type.GetProperties()
            .Where(p => p.GetCustomAttribute<KeyAttribute>() == null);

        var updateList = nonKeyProperties.Select(p => GetSqlValue(p, item));

        string setClause = string.Join(", ", updateList);

        string whereClause = $"{keyProperty.Name} = {GetSqlValue(keyProperty, item)}";
        
        string fullSqlQuery = $"UPDATE {nameOfTable} SET {setClause} WHERE {whereClause}";
        
        return fullSqlQuery;
    }
}