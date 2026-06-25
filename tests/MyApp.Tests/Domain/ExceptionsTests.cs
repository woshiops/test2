using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Domain
{
    public class ExceptionsTests
    {
        [Fact]
        public void RepositoryException_MessageOnly()
        {
            var ex = new RepositoryException("test error");

            Assert.Equal("test error", ex.Message);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public void RepositoryException_WithInnerException()
        {
            var inner = new InvalidOperationException("inner error");
            var ex = new RepositoryException("outer error", inner);

            Assert.Equal("outer error", ex.Message);
            Assert.Equal(inner, ex.InnerException);
        }

        [Fact]
        public void DuplicateEmailException_MessageOnly()
        {
            var ex = new DuplicateEmailException("duplicate email");

            Assert.Equal("duplicate email", ex.Message);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public void DuplicateEmailException_WithInnerException()
        {
            var inner = new Exception("db error");
            var ex = new DuplicateEmailException("email exists", inner);

            Assert.Equal("email exists", ex.Message);
            Assert.Equal(inner, ex.InnerException);
        }

        [Fact]
        public void EntityNotFoundException_MessageOnly()
        {
            var ex = new EntityNotFoundException("not found");

            Assert.Equal("not found", ex.Message);
        }
    }
}
