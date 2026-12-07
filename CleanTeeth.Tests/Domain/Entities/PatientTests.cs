using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.Exceptions;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class PatientTests
    {
        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            Assert.Throws<BusinessRuleException>(() => new Patient(null!, new Email("apoorva@example.com")));
        }
        [TestMethod]
        public void Constructor_NullEmail_Throws()
        {
            Assert.Throws<BusinessRuleException>(() => new Patient("Apoorva", new Email(null!)));
        }
        [TestMethod]
        public void Constructor_CorrectPatient_NoExceptions()
        {
            new Patient("Apoorva", new Email("apoorva@example.com"));
        }
    }
}
