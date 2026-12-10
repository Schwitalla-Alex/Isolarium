using System.IO;
using System.Text.RegularExpressions;
using Isolarium.Core.Support;

namespace Isolarium.Tests.Support;

/// <summary>Spendenwege aus donation.json (wie in StudyScope): nur gültige Angaben erscheinen.</summary>
public class DonationOptionsTests
{
    private const string Valid = """
        {
          "paypalUrl": "https://www.paypal.com/ncp/payment/TEST",
          "kofiUrl": "https://ko-fi.com/test",
          "bankTransfer": { "accountHolder": " Testperson ", "iban": "DE89 3704 0044 0532 0130 00", "reference": " Spende Isolarium " },
          "cardUrl": "https://buy.stripe.com/test"
        }
        """;

    [Fact]
    public void Embedded_HasAllFourMethods_InFixedOrder()
    {
        var options = DonationOptions.Current;
        Assert.Equal([DonationMethod.PayPal, DonationMethod.KoFi, DonationMethod.BankTransfer, DonationMethod.Card], options.Methods);
        Assert.True(options.HasAny);
    }

    [Fact]
    public void Embedded_BankTransfer_UsesIsolariumReference_AndAValidIban()
    {
        var bank = DonationOptions.Current.BankTransfer;
        Assert.NotNull(bank);
        Assert.Equal("Spende Isolarium", bank.Reference);
        Assert.True(Iban.IsValid(bank.Iban));
    }

    [Fact]
    public void Parse_TrimsValues_AndFormatsIban()
    {
        var bank = DonationOptions.Parse(Valid).BankTransfer!;
        Assert.Equal("Testperson", bank.AccountHolder);
        Assert.Equal("Spende Isolarium", bank.Reference);
        Assert.Equal("DE89 3704 0044 0532 0130 00", bank.IbanFormatted);
        Assert.Equal("DE89370400440532013000", bank.IbanCompact);
    }

    [Theory]
    [InlineData("http://www.paypal.com/x")]
    [InlineData("javascript:alert(1)")]
    [InlineData("https://user:pw@example.org/")]
    [InlineData("")]
    public void Parse_HidesLinksThatAreNotPlainHttps(string url)
    {
        var options = DonationOptions.Parse(Valid.Replace("https://www.paypal.com/ncp/payment/TEST", url));
        Assert.DoesNotContain(DonationMethod.PayPal, options.Methods);
        Assert.Equal("", options.UrlFor(DonationMethod.PayPal));
    }

    [Fact]
    public void Parse_HidesBankTransfer_WithInvalidIban()
    {
        var options = DonationOptions.Parse(Valid.Replace("DE89 3704", "DE88 3704"));
        Assert.Null(options.BankTransfer);
        Assert.DoesNotContain(DonationMethod.BankTransfer, options.Methods);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{ kaputt")]
    [InlineData("[]")]
    public void Parse_BrokenJson_GivesNoMethods(string? json)
    {
        Assert.False(DonationOptions.Parse(json).HasAny);
    }

    [Fact]
    public void Iban_EveryTypoAndSwapOfTheEmbeddedIban_IsDetected()
    {
        var iban = Iban.Compact(DonationOptions.Current.BankTransfer!.Iban);
        for (var i = 2; i < iban.Length; i++)
        {
            for (var d = '0'; d <= '9'; d++)
            {
                if (d == iban[i]) continue;
                var typo = iban[..i] + d + iban[(i + 1)..];
                Assert.False(Iban.IsValid(typo), typo);
            }
            if (i + 1 < iban.Length && iban[i] != iban[i + 1])
            {
                var swapped = iban[..i] + iban[i + 1] + iban[i] + iban[(i + 2)..];
                Assert.False(Iban.IsValid(swapped), swapped);
            }
        }
    }

    [Theory]
    [InlineData("https://example.org/a", true, true)]
    [InlineData("http://example.org/a", false, true)]
    [InlineData("http://example.org/a", true, false)]
    [InlineData("file:///C:/Windows", false, false)]
    [InlineData("mailto:test@example.org", false, false)]
    [InlineData("relativ/pfad", false, false)]
    public void ExternalUrl_AllowsOnlyHttpAndHttps(string url, bool httpsOnly, bool expected)
    {
        Assert.Equal(expected, ExternalUrl.TryParse(url, out _, httpsOnly));
    }

    /// <summary>FUNDING.yml nennt dieselben Adressen wie donation.json, und „ko_fi“ steht nur einmal darin.</summary>
    [Fact]
    public void FundingYml_MatchesDonationJson()
    {
        var yml = File.ReadAllText(Path.Combine(RepositoryRoot.Path, ".github", "FUNDING.yml"));
        var options = DonationOptions.Current;
        Assert.Contains($"custom: [\"{options.PayPalUrl}\"]", yml);
        var kofi = Regex.Matches(yml, @"^ko_fi:\s*(\S+)", RegexOptions.Multiline);
        Assert.Single(kofi);
        Assert.Equal(options.KoFiUrl, "https://ko-fi.com/" + kofi[0].Groups[1].Value);
    }

    [Fact]
    public void Readme_LinksTheSameDonationPages()
    {
        var readme = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "README.md"));
        Assert.Contains(DonationOptions.Current.PayPalUrl, readme);
        Assert.Contains(DonationOptions.Current.KoFiUrl, readme);
    }
}
