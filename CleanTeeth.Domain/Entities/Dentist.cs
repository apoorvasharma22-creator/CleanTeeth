using CleanTeeth.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Domain.Entities
{
    public class Dentist
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Email { get; private set; } = null!;

        public Dentist(string name, string email)
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"The {nameof(name)} is required.");
            }
            if (String.IsNullOrWhiteSpace(email))
            {
                throw new BusinessRuleException($"The {nameof(email)} is required.");
            }
            if(!email.Contains("@"))
            {
                throw new BusinessRuleException($"The email {nameof(email)} is not valid");
            }
            Name = name;
            Email = email;
            Id = Guid.NewGuid();
        }

    }
}
