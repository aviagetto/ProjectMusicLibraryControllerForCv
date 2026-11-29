using ProjectMusicLibraryController.DTOs;
using Newtonsoft.Json;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.Tests.Serialization;

public class TrackDtoSerializationTests
{
    [Fact]
    public void Deserialize_EmptyJson_AllFieldsAreNotSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = "{}";
        var result = 
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Title.IsSpecified);
        Assert.False(result.AlbumId.IsSpecified);
        Assert.False(result.TrackNumber.IsSpecified);
        Assert.False(result.Duration.IsSpecified);
    }
    [Fact]
    public void Deserialize_FullJson_AllFieldsAreSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": "fort wayne", "duration": "00:03:40", "trackNumber": 5, "albumId": 5}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Equal("fort wayne", result.Title.Value);
        Assert.True(result.TrackNumber.IsSpecified);
        Assert.Equal(5, result.TrackNumber.Value);
        Assert.True(result.AlbumId.IsSpecified);
        Assert.Equal(5, result.AlbumId.Value);
        Assert.True(result.Duration.IsSpecified);
        Assert.Equal(new TimeSpan(0, 3, 40), result.Duration.Value);
    }
    [Fact]
    public void Deserialize_EmptyDuration_ThrowsJsonSerializationException()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"duration": ""}""";
        Assert.Throws<JsonSerializationException>(() =>
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings));
    }
    [Fact]
    public void Deserialize_InvalidDuration_ThrowsJsonSerializationException()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"duration": "not-a-duration"}""";
        Assert.Throws<JsonSerializationException>(() =>
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings));
    }

    [Fact]
    public void Deserialize_NullDuration_DurationIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"duration": null}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.False(result.Title.IsSpecified);
        Assert.True(result.Duration.IsSpecified);
        Assert.Null(result.Duration.Value);
    }

    [Fact]
    public void Deserialize_NullTitle_TitleIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": null}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Null(result.Title.Value);
    }

    [Fact]
    public void Deserialize_OnlyTrackNumber_OnlyTrackNumberIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"trackNumber": 5}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.TrackNumber.IsSpecified);
        Assert.False(result.AlbumId.IsSpecified);
        Assert.False(result.Duration.IsSpecified);
        Assert.Equal(5, result.TrackNumber.Value);
    }

    [Fact]
    public void Deserialize_EmptyTitle_TitleIsSpecifiedAndEmpty()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": ""}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Empty(result.Title.Value);
    }
    [Fact]
    public void Deserialize_WhiteSpaceTitle_TitleIsSpecifiedAndWhiteSpace()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": "  "}""";
        var result = 
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.True(string.IsNullOrWhiteSpace(result.Title.Value));
    }

    [Fact]
    public void Deserialize_NullAlbumId_AlbumIdIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"albumId": null}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.AlbumId.IsSpecified);
        Assert.Null(result.AlbumId.Value);
    }
    [Fact]
    public void Deserialize_NullTrackNumber_TrackNumberIsSpecifiedAndNull()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"trackNumber": null}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.TrackNumber.IsSpecified);
        Assert.Null(result.TrackNumber.Value);
    }

    [Fact]
    public void Deserialize_OnlyTitle_OnlyTitleIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"title": "kid a"}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Title.IsSpecified);
        Assert.Equal("kid a", result.Title.Value);
        Assert.False(result.AlbumId.IsSpecified);
        Assert.False(result.Duration.IsSpecified);
        Assert.False(result.TrackNumber.IsSpecified);
    }
    [Fact]
    public void Deserialize_OnlyDuration_OnlyDurationIsSpecified()
    {
        var settings = new JsonSerializerSettings();
        settings.Converters.Add(new OptionalJsonConverter());
        var json = """{"duration": "00:03:45"}""";
        var result =
            JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings);
        Assert.NotNull(result);
        Assert.True(result.Duration.IsSpecified);
        Assert.Equal(new TimeSpan(0, 3, 45), result.Duration.Value);
        Assert.False(result.AlbumId.IsSpecified);
        Assert.False(result.TrackNumber.IsSpecified);
        Assert.False(result.Title.IsSpecified);
    }
}

// [Fact]
// public void Deserialize_ZeroDuration_ThrowsJsonSerializationException()
// {
//     var settings = new JsonSerializerSettings();
//     settings.Converters.Add(new OptionalJsonConverter());
//     var json = """{"duration": 0}""";
//     Assert.Throws<JsonSerializationException>(() =>
//         JsonConvert.DeserializeObject<TrackDto.UpdateTrackRequestDto>(json, settings));
// }