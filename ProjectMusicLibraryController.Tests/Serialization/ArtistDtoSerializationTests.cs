using ProjectMusicLibraryController.DTOs;
using Newtonsoft.Json;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.Tests.Serialization;

public class ArtistDtoSerializationTests
{
    [Fact]
    public void Deserialize_EmptyJson_AllFieldsAreNotSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = "{}";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        
        Assert.NotNull(result);
        Assert.False(result.Name.IsSpecified);
        Assert.False(result.Country.IsSpecified);
    }

    [Fact]
    public void Deserialize_NullCountry_CountryIsSpecifiedAndValueIsNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"country": null}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Name.IsSpecified);
        Assert.True(result.Country.IsSpecified);
        Assert.Null(result.Country.Value);
    }

    [Fact]
    public void Deserialize_CountryOnly_CountryIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"country": "poland"}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Country.IsSpecified);
        Assert.Equal("poland", result.Country.Value);
        Assert.False(result.Name.IsSpecified);
    }

    [Fact]
    public void Deserialize_FullJson_AllFieldsAreSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"name": "Deftones", "country": "usa"}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Name.IsSpecified);
        Assert.Equal("Deftones", result.Name.Value);
        Assert.True(result.Country.IsSpecified);
        Assert.Equal("usa", result.Country.Value);
    }

    [Fact]
    public void Deserialize_EmptyCountry_CountryIsSpecifiedAndValueIsEmpty()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"country": ""}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Name.IsSpecified);
        Assert.Equal("", result.Country.Value);
        Assert.True(result.Country.IsSpecified);
    }
    [Fact]
    public void Deserialize_WhitespaceCountry_CountryIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());

        var json = """{"country": "   "}""";

        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);

        Assert.NotNull(result);
        Assert.True(result.Country.IsSpecified);
        Assert.Equal("   ", result.Country.Value);
    }
    [Fact]
    public void Deserialize_NullName_NameIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"name": null }""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Name.IsSpecified);
        Assert.Null(result.Name.Value);
    }

    [Fact]
    public void Deserialize_EmptyName_NameIsSpecifiedAndEmpty()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"name": "" }""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Name.IsSpecified);
        Assert.Empty(result.Name.Value);
    }

    [Fact]
    public void Deserialize_WhitespaceName_NameIsSpecifiedAndWhitespace()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"name": " "}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Name.IsSpecified);
        Assert.True(string.IsNullOrWhiteSpace(result.Name.Value));
    }

    [Fact]
    public void Deserialize_OnlyName_OnlyNameIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"name": "radiohead"}""";
        var result =
            JsonConvert.DeserializeObject<ArtistDto.UpdateArtistRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Name.IsSpecified);
        Assert.Equal("radiohead", result.Name.Value);
        Assert.False(result.Country.IsSpecified);
    }

}
// Тест	Что проверяет	Приоритет
// Deserialize_WhitespaceName_NameIsSpecifiedAndWhitespace	Пробелы сохраняются	Низкий
// Deserialize_OnlyName_OnlyNameIsSpecified	Частичный PATCH с Name	Средний