using Microting.eFormApi.BasePn.Infrastructure.Helpers;
using NUnit.Framework;

namespace Microting.eFormApi.BasePn.Test;

[TestFixture]
public class PhoneOnlyLoginTests
{
    [TestCase("20 00 00 01", "+4520000001")]
    [TestCase("004520000001", "+4520000001")]
    [TestCase("+45 20-00-00-01", "+4520000001")]
    [TestCase("+4520000001", "+4520000001")]
    [TestCase("02000000", null)]
    [TestCase("jane.doe@example.org", null)]
    [TestCase("", null)]
    [TestCase("   ", null)]
    [TestCase(null, null)]
    [TestCase("+0123456789", null)]
    [TestCase("+123456", null)]
    [TestCase("+12345678901234567", null)]
    public void ToE164_NormalisesOrReturnsNull(string input, string expected)
    {
        Assert.That(PhoneOnlyLogin.ToE164(input), Is.EqualTo(expected));
    }

    [Test]
    public void SyntheticEmail_DropsPlusAndAddsDomain()
    {
        Assert.That(PhoneOnlyLogin.SyntheticEmail("+4520000001"), Is.EqualTo("4520000001@phone.invalid"));
    }

    [Test]
    public void IsSynthetic_MatchesDomainCaseInsensitively()
    {
        Assert.That(PhoneOnlyLogin.IsSynthetic("4520000001@PHONE.INVALID"), Is.True);
        Assert.That(PhoneOnlyLogin.IsSynthetic("jane.doe@example.org"), Is.False);
        Assert.That(PhoneOnlyLogin.IsSynthetic(null), Is.False);
    }
}
