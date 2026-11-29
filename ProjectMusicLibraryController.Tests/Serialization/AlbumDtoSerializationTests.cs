using ProjectMusicLibraryController.DTOs;
using Newtonsoft.Json;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.Tests.Serialization;

public class AlbumDtoSerializationTests
{
    [Fact]
    public void Deserialize_EmptyJson_AllFieldsAreNotSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = "{}";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Title.IsSpecified);
        Assert.False(result.ReleaseDate.IsSpecified);
        Assert.False(result.ArtistId.IsSpecified);
    }

    [Fact]
    public void Deserialize_NullReleaseDate_ReleaseDateIsSpecifiedAndValueIsNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"releaseDate": null }""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Title.IsSpecified);
        Assert.True(result.ReleaseDate.IsSpecified);
        Assert.Null(result.ReleaseDate.Value);
    }

    [Fact]
    public void Deserialize_ReleaseDateOnly_ReleaseDateIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"releaseDate": "2026-05-29T00:00:00"}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.ReleaseDate.IsSpecified);
        Assert.Equal(new DateTime(2026, 5, 29), result.ReleaseDate.Value);
    }

    [Fact]
    public void Deserialize_FullJson_AllFieldsAreSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": "kid a", "releaseDate": "2026-05-29T00:00:00", "artistId": 29}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Equal("kid a", result.Title.Value);
        Assert.True(result.ReleaseDate.IsSpecified);
        Assert.Equal(new DateTime(2026, 5, 29), result.ReleaseDate.Value);
        Assert.True(result.ArtistId.IsSpecified);
        Assert.Equal(29, result.ArtistId.Value);
    }

    [Fact]
    public void Deserialize_EmptyReleaseDate_ThrowsJsonSerializationException()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());

        var json = """{"releaseDate": ""}""";

        Assert.Throws<JsonSerializationException>(() =>
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings));
    }

    [Fact]
    public void Deserialize_InvalidReleaseDate_ThrowsJsonReaderException()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());

        var json = """{"releaseDate": "not-a-date"}""";

        Assert.Throws<JsonReaderException>(() =>
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings));
    }

    [Fact]
    public void Deserialize_NullTitle_TitleIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": null}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Null(result.Title.Value);
    }
    [Fact]
    public void Deserialize_NullArtistId_ArtistIdIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"artistId": null}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.ArtistId.IsSpecified);
        Assert.Null(result.ArtistId.Value);
    }


    [Fact]
    public void Deserialize_EmptyTitle_TitleIsSpecifiedAndEmpty()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": ""}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Empty(result.Title.Value);
    }

    [Fact]
    public void Deserialize_WhitespaceTitle_TitleIsSpecifiedAndWhitespace()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": "  "}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.True(string.IsNullOrWhiteSpace(result.Title.Value));
    }
    [Fact]
    public void Deserialize_OnlyTitle_OnlyTitleIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": ""}""";
        var result =
            JsonConvert.DeserializeObject<AlbumDto.UpdateAlbumRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.False(result.ReleaseDate.IsSpecified);
        Assert.False(result.ArtistId.IsSpecified);
    }
    
}