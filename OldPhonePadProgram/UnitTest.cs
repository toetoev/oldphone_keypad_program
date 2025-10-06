using Xunit;

public class UnitTest
{
    [Theory]
    [InlineData("33#", "E")]
    [InlineData("227*#", "B")]
    [InlineData("4433555 555666#", "HELLO")]
    [InlineData("8 88777444666*664#", "TURING")]
    public void OldPhonePad_ReturnsExpectedOutput(string input, string expectedResult)
    {
        string output = Phone.OldPhonePad(input);

        Assert.Equal(expectedResult, output);
    }

    [Fact]
    public void OldPhonePad_ReturnsUnexpectedOutput()
    {
        string output = Phone.OldPhonePad("33#");

        Assert.NotEqual("S", output);
    }

    [Fact]
    public void OldPhonePad_ReturnsNull()
    {
        string result = Phone.OldPhonePad("");

        Assert.Equal(string.Empty, result);
    }
}