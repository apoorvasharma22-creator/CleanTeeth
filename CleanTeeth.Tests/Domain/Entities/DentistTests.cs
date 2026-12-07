using CleanTeeth.Domain.Exceptions;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanTeeth.Domain.ValueObjects;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class DentistTests
    {
        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            Email email = new Email("apoorva@example.com");
            Assert.Throws<BusinessRuleException>(() => new Dentist(null!, email));
        }
        [TestMethod]
        public void Constructor_NullEmail_Throws()
        {
            Assert.Throws<BusinessRuleException>(() => new Dentist("Apoorva Sharma", new Email(null!)));
        }
        [TestMethod]
        public void Constructor_ValidDentist_Passes()
        {
            new Dentist("Apoorva Sharma", new Email("apoorva@example.com"));
        }
    }
}
