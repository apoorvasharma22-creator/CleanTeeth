using CleanTeeth.Domain.Exceptions;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Domain.ValueObjects
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        public void Constructor_WhenEmailIsEmpty_ThrowsBusinessRuleException()
        {
            Assert.Throws<BusinessRuleException>(() => new Email(null!));
        }
        [TestMethod]
        public void Constructor_EmailWithoutAt_Throws()
        {
            Assert.Throws<BusinessRuleException>(() => new Email("apoorva.com"));
        }
        [TestMethod]
        public void Constructor_ValidEmail_NoExceptions()
        {
            new Email("apoorva@example.com");
        }
    }
}
