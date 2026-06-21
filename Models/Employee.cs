using System;
using System.Collections.Generic;
using System.Text;
using Mini_ORM_styleFakeDatabaseMapper.Attributes;

namespace Mini_ORM_styleFakeDatabaseMapper.Models
{
    [Table("employees")]
    public class Employee
    {
        [PrimaryKey]
        [Column("emp_id")]
        public int Id { get; set; }

        [Column("first_Name")]
        public string FirstName { get; set; } = string.Empty;

        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;
    }
}
