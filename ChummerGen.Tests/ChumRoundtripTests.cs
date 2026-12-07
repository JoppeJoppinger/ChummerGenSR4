using System.Xml.Linq;
using ChummerGen.Domain.Character;
using ChummerGen.Domain.Chum;

namespace ChummerGen.Tests;

public sealed class ChumRoundtripTests
{
    [Fact]
    public void ReferenceFile_RoundtripsWithoutLosingXml()
    {
        var original = ChumSerializer.LoadFile(LegacySaveFixtures.StreetSamurai);
        var serialized = ChumSerializer.Serialize(original);
        var restored = ChumSerializer.Parse(serialized);

        Assert.Equal("Street Samurai", original.Name);
        Assert.Equal("Human", original.Metatype);
        Assert.Equal(0, original.Karma);
        Assert.Equal(0, original.Nuyen);
        Assert.Equal(400, original.BuildPoints);
        Assert.True(XNode.DeepEquals(original.Xml.Root, restored.Xml.Root));
    }

    [Theory]
    [InlineData("Bounty Hunter")]
    [InlineData("Combat Mage")]
    [InlineData("Covert Ops Specialist")]
    [InlineData("Drone Rigger")]
    [InlineData("Enforcer")]
    [InlineData("Face")]
    [InlineData("Gunslinger Adept")]
    [InlineData("Hacker")]
    [InlineData("Occult Investigator")]
    [InlineData("Radical Eco-Shaman")]
    [InlineData("Smuggler")]
    [InlineData("Sprawl Ganger")]
    [InlineData("Street Samurai")]
    [InlineData("Street Shaman")]
    [InlineData("Technomancer")]
    [InlineData("Weapon Specialist")]
    public void LegacyExample_RoundtripPreservesEveryOtherFieldAfterAliasEdit(string example)
    {
        var document = ChumSerializer.LoadFile(LegacySaveFixtures.Example(example));
        var expected = new XDocument(document.Xml);
        AssertAliasEditRoundtrips(document, expected);
    }

    [Fact]
    public void LegacyCritter_RoundtripPreservesEveryOtherFieldAfterAliasEdit()
    {
        var document = ChumSerializer.LoadFile(LegacySaveFixtures.WarformCheetahs);
        var expected = new XDocument(document.Xml);
        AssertAliasEditRoundtrips(document, expected);
    }

    private static void AssertAliasEditRoundtrips(ChumDocument document, XDocument expected)
    {
        const string alias = "Regression <&> SR4";
        expected.Root!.SetElementValue("alias", alias);
        var session = new CharacterSession(document);
        session.Model.Alias = alias;

        var restored = ChumSerializer.Parse(session.Serialize());

        Assert.Equal(alias, restored.Alias);
        Assert.True(XNode.DeepEquals(expected, restored.Xml), "The roundtrip changed XML outside the alias.");
    }

    [Fact]
    public void MinimalCharacter_ExposesTypedFieldsAndPreservesUnknownElements()
    {
        const string xml = "<character><appversion>467</appversion><name>Test</name><alias>Fips</alias><metatype>Dwarf</metatype><karma>12</karma><nuyen>3400</nuyen><bp>25</bp><unknown flag=\"keep\"><nested>value</nested></unknown></character>";
        var character = ChumSerializer.Parse(xml);

        Assert.Equal("467", character.Version);
        Assert.Equal("Test", character.Name);
        Assert.Equal("Fips", character.Alias);
        Assert.Equal("Dwarf", character.Metatype);
        Assert.Equal(12, character.Karma);
        Assert.Equal(3400, character.Nuyen);
        Assert.Equal(25, character.BuildPoints);
        character.Karma = 13;

        var restored = ChumSerializer.Parse(ChumSerializer.Serialize(character));
        Assert.Equal(13, restored.Karma);
        Assert.True(XNode.DeepEquals(character.Xml.Root, restored.Xml.Root));
        Assert.Equal("value", (string?)restored.Xml.Root?.Element("unknown")?.Element("nested"));
    }

    [Fact]
    public void Parse_RejectsMalformedXmlWithGermanError()
    {
        var exception = Assert.Throws<ChumFormatException>(() => ChumSerializer.Parse("<character><name>"));

        Assert.Contains("ungültiges XML", exception.Message);
    }

    [Fact]
    public void Parse_RejectsDtd()
    {
        const string xml = "<!DOCTYPE character [<!ENTITY xxe SYSTEM 'file:///C:/Windows/win.ini'>]><character><name>&xxe;</name></character>";

        var exception = Assert.Throws<ChumFormatException>(() => ChumSerializer.Parse(xml));

        Assert.Contains("verbotene DTD", exception.Message);
    }

    [Fact]
    public void Parse_EnforcesCharacterLimit()
    {
        var exception = Assert.Throws<ChumFormatException>(() => ChumSerializer.Parse("<character />", maxCharacters: 5));

        Assert.Contains("Größenlimit", exception.Message);
    }
}
