using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_ORM_styleFakeDatabaseMapper.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ColumnAttribute : Attribute
    {
        public string Name { get; } = string.Empty;

        public ColumnAttribute(string name) => Name = name;
    }
}
