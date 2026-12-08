using GYM.DataAccessLayer.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GYM.DataAccessLayer.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Description { get; set; } = default!;
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;
        public string Photo { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
    public class Address
    {
        public int Building { get; set; }
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
    }
}
