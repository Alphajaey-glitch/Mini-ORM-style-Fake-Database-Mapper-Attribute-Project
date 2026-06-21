using System;
using System.Collections.Generic;
using Mini_ORM_styleFakeDatabaseMapper.Attributes;
using System.Reflection;
using System.Text;
using System.Reflection.Metadata;

namespace Mini_ORM_styleFakeDatabaseMapper
{
    public class FakeRepository<T>
    {
        public static string GenerateInsert(T item)
        {
            Type type = typeof(T);

            var tableAttributeName = type.GetCustomAttribute<TableAttribute>()?.Name;

            var properties = type.GetProperties();

            var columnNames = new List<string>();
            var values = new List<string>();

            foreach (var property in properties)
            {
                var name = "";
                
                if(property.GetCustomAttribute<ColumnAttribute>() != null)
                {
                    name = property.GetCustomAttribute<ColumnAttribute>()?.Name;
                    object? value = property.GetValue(item);

                    string formattedValue = property.PropertyType == typeof(string) ? $"'{value}'" : value.ToString();
                    columnNames.Add(name);
                    values.Add(formattedValue);
                }
                
            }
            string columnsJoined = string.Join(',', columnNames);
            string valuesJoined = string.Join(',', values);

            return $"INSERT INTO {tableAttributeName} ({columnsJoined}) VALUES ({valuesJoined});";
        }
    }
}
