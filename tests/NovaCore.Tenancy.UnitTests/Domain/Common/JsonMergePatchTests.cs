using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.UnitTests.Domain.Common;

public sealed class JsonMergePatchTests
{
    [Fact]
    public void Apply_MergesObjectsKeyByKey()
    {
        var target = JsonNode.Parse("{\"a\":{\"x\":1,\"y\":2},\"b\":1}")!.AsObject();
        var patch = JsonNode.Parse("{\"a\":{\"y\":3}}")!.AsObject();

        JsonMergePatch.Apply(
            target,
            patch,
            NullPatchMode.Keep);

        target.ToJsonString().ShouldBe("{\"a\":{\"x\":1,\"y\":3},\"b\":1}");
    }

    [Fact]
    public void Apply_ReplacesArraysWholly()
    {
        var target = JsonNode.Parse("{\"list\":[1,2,3]}")!.AsObject();
        var patch = JsonNode.Parse("{\"list\":[9]}")!.AsObject();

        JsonMergePatch.Apply(
            target,
            patch,
            NullPatchMode.Keep);

        target.ToJsonString().ShouldBe("{\"list\":[9]}");
    }

    [Fact]
    public void Apply_KeepMode_IgnoresNull()
    {
        var target = JsonNode.Parse("{\"a\":1}")!.AsObject();
        var patch = JsonNode.Parse("{\"a\":null}")!.AsObject();

        JsonMergePatch.Apply(
            target,
            patch,
            NullPatchMode.Keep);

        target["a"]!.GetValue<int>().ShouldBe(1);
    }

    [Fact]
    public void Apply_RemoveMode_DeletesKeyOfNull()
    {
        var target = JsonNode.Parse("{\"a\":1,\"b\":2}")!.AsObject();
        var patch = JsonNode.Parse("{\"a\":null}")!.AsObject();

        JsonMergePatch.Apply(
            target,
            patch,
            NullPatchMode.Remove);

        target.ToJsonString().ShouldBe("{\"b\":2}");
    }

    [Fact]
    public void Apply_RemoveMode_DropsNullsInsideNewObjects()
    {
        var target = JsonNode.Parse("{}")!.AsObject();
        var patch = JsonNode.Parse("{\"a\":{\"x\":1,\"y\":null}}")!.AsObject();

        JsonMergePatch.Apply(
            target,
            patch,
            NullPatchMode.Remove);

        target.ToJsonString().ShouldBe("{\"a\":{\"x\":1}}");
    }
}
