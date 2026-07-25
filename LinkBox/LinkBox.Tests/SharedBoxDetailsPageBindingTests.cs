using System.Reflection;
using LinkBox.BusinessObjects.DTOs.SharedBox;
using LinkBoxRazorPagesClient.Pages.SharedBoxes;
using Microsoft.AspNetCore.Mvc;

namespace LinkBox.Tests;

public class SharedBoxDetailsPageBindingTests
{
    [Fact]
    public void FormInputs_AreBoundOnlyByTheirMatchingHandlers()
    {
        var modelType = typeof(DetailsModel);
        var propertyNames = new[]
        {
            nameof(DetailsModel.UpdateInput),
            nameof(DetailsModel.InviteInput),
            nameof(DetailsModel.AddLinkInput)
        };

        foreach (var propertyName in propertyNames)
        {
            var property = modelType.GetProperty(propertyName);

            Assert.NotNull(property);
            Assert.Null(property!.GetCustomAttribute<BindPropertyAttribute>());
        }

        AssertHandlerFormPrefix(
            nameof(DetailsModel.OnPostUpdateAsync),
            typeof(SharedBoxUpdateDto),
            nameof(DetailsModel.UpdateInput));
        AssertHandlerFormPrefix(
            nameof(DetailsModel.OnPostInviteAsync),
            typeof(SharedBoxInviteDto),
            nameof(DetailsModel.InviteInput));
        AssertHandlerFormPrefix(
            nameof(DetailsModel.OnPostAddLinkAsync),
            typeof(SharedBoxAddLinkDto),
            nameof(DetailsModel.AddLinkInput));
    }

    private static void AssertHandlerFormPrefix(
        string methodName,
        Type inputType,
        string expectedPrefix)
    {
        var method = typeof(DetailsModel).GetMethod(methodName);
        Assert.NotNull(method);

        var inputParameter = method!.GetParameters()
            .Single(parameter => parameter.ParameterType == inputType);
        var bind = inputParameter.GetCustomAttribute<BindAttribute>();

        Assert.NotNull(bind);
        Assert.Equal(expectedPrefix, bind!.Prefix);
    }
}
