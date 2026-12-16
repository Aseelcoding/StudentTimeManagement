using System;
using StudentTimeManagement.Infrastructure.Storage;
using Xunit;

namespace StudentTimeManagement.Tests.Infrastructure
{
    public class Pbkdf2PasswordHasherTests
    {
        private const int ExpectedIterations = 600000;
        private const int ExpectedSaltLength = 16;
        private const int ExpectedHashLength = 32;

        [Fact]
        public void Hash_UsesConfiguredIterationsAndExpectedOutputLengths()
        {
            Pbkdf2PasswordHasher hasher = new Pbkdf2PasswordHasher();

            var result = hasher.Hash("Correct horse battery staple");

            Assert.Equal(ExpectedIterations, result.Iterations);
            Assert.Equal(ExpectedSaltLength, Convert.FromBase64String(result.Salt).Length);
            Assert.Equal(ExpectedHashLength, Convert.FromBase64String(result.Hash).Length);
        }

        [Fact]
        public void Hash_UsesDifferentSaltAndHashForEachCall()
        {
            Pbkdf2PasswordHasher hasher = new Pbkdf2PasswordHasher();

            var first = hasher.Hash("same password");
            var second = hasher.Hash("same password");

            Assert.NotEqual(first.Salt, second.Salt);
            Assert.NotEqual(first.Hash, second.Hash);
        }
    }
}