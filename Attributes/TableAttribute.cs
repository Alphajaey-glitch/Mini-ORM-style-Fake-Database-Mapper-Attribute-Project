using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_ORM_styleFakeDatabaseMapper.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class TableAttribute : Attribute
    {
        public string Name { get; set; } = string.Empty;

        public TableAttribute(string name) => Name = name;
    }
}
