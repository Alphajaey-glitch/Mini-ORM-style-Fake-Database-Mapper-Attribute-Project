using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_ORM_styleFakeDatabaseMapper.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class PrimaryKeyAttribute : Attribute
    {

    }
}
